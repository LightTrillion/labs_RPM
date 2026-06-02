using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using laba_9_MVVM.Models;
using laba_9_MVVM.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace laba_9_MVVM.ViewModels
{
    public class ContactsListViewModel : BaseViewModel
    {
        private readonly IDbContextFactory<PhoneBookContext> _contextFactory;
        private ObservableCollection<Contact> _contacts;
        private Contact _selectedContact;

        public ObservableCollection<Contact> Contacts
        {
            get => _contacts;
            set
            {
                _contacts = value;
                OnPropertyChanged(nameof(Contacts));
            }
        }

        public Contact SelectedContact
        {
            get => _selectedContact;
            set
            {
                _selectedContact = value;
                OnPropertyChanged(nameof(SelectedContact));
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        // Команды
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand SaveAllCommand { get; }

        public ContactsListViewModel(IDbContextFactory<PhoneBookContext> contextFactory)
        {
            _contextFactory = contextFactory;
            DeleteCommand = new RelayCommand(DeleteContact, CanDeleteContact);
            RefreshCommand = new RelayCommand(_ => LoadContacts());
            AddCommand = new RelayCommand(_ => AddNewContact());
            SaveAllCommand = new RelayCommand(_ => SaveAllChanges());

            LoadContacts();
        }

        private bool CanDeleteContact(object parameter) => SelectedContact != null;

        private void LoadContacts()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var contactsFromDb = context.Contacts.OrderBy(c => c.Name).ToList();
                Contacts = new ObservableCollection<Contact>(contactsFromDb);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Добавление нового пустого контакта
        private void AddNewContact()
        {
            var newContact = new Contact { Id = 0, Name = "Новый контакт", Phone = "" };
            Contacts.Add(newContact);
            SelectedContact = newContact; // выделяем новую строку для редактирования
        }

        // Сохранение всех изменений (добавления, изменения)
        private void SaveAllChanges()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                foreach (var contact in Contacts)
                {
                    if (contact.Id == 0)
                    {
                        // Новый контакт
                        context.Contacts.Add(contact);
                    }
                    else
                    {
                        // Существующий – обновляем
                        var existing = context.Contacts.Find(contact.Id);
                        if (existing != null)
                        {
                            existing.Name = contact.Name;
                            existing.Phone = contact.Phone;
                        }
                        else
                        {
                            // Конфликт – возможно, контакт удалён в БД
                            context.Contacts.Add(contact);
                        }
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Все изменения сохранены!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                LoadContacts(); // перезагружаем, чтобы получить ID новых контактов
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Удаление контакта (сразу из БД и коллекции)
        private void DeleteContact(object parameter)
        {
            var contact = parameter as Contact ?? SelectedContact;
            if (contact == null) return;

            if (MessageBox.Show($"Удалить контакт \"{contact.Name}\"?", "Подтверждение",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                if (contact.Id != 0)
                {
                    using var context = _contextFactory.CreateDbContext();
                    // Прикрепляем и удаляем
                    context.Contacts.Attach(contact);
                    context.Contacts.Remove(contact);
                    context.SaveChanges();
                }
                // Если Id == 0, то это ещё не сохранённый контакт – просто убираем из коллекции
                Contacts.Remove(contact);
                if (SelectedContact == contact) SelectedContact = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}