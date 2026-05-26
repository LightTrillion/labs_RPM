using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using laba_9_MVVM.Models;
using laba_9_MVVM.Data;
using Microsoft.EntityFrameworkCore;

namespace laba_9_MVVM.ViewModels
{
    public class ContactsListViewModel : BaseViewModel, IDisposable
    {
        private readonly PhoneBookContext _context;
        private ObservableCollection<Contact> _contacts;

        public ObservableCollection<Contact> Contacts
        {
            get => _contacts;
            set => Set(ref _contacts, value);
        }

        public ICommand AddContactCommand { get; }
        public ICommand RemoveContactCommand { get; }
        public ICommand SaveChangesCommand { get; }

        public ContactsListViewModel(PhoneBookContext context)
        {
            _context = context;
            LoadContacts();

            AddContactCommand = new RelayCommand(_ => AddContact());
            RemoveContactCommand = new RelayCommand(parameter => RemoveContact(parameter as Contact));
            SaveChangesCommand = new RelayCommand(_ => SaveChanges());
        }

        private void LoadContacts()
        {
            // Загружаем контакты из БД в коллекцию
            var contactsList = _context.Contacts.OrderBy(c => c.Name).ToList();
            Contacts = new ObservableCollection<Contact>(contactsList);

            // Подписываемся на изменения коллекции, чтобы автоматически помечать сущности как изменённые
            Contacts.CollectionChanged += (s, e) =>
            {
                // При добавлении/удалении элементы автоматически добавляются/удаляются из контекста
                // (см. методы AddContact/RemoveContact)
            };
        }

        private void AddContact()
        {
            var newContact = new Contact { Name = "Новый контакт", Phone = "000000" };
            _context.Contacts.Add(newContact);
            _context.SaveChanges(); // сразу сохраняем, чтобы получить Id
            Contacts.Add(newContact);
        }

        private void RemoveContact(Contact contact)
        {
            if (contact == null) return;
            _context.Contacts.Remove(contact);
            _context.SaveChanges();
            Contacts.Remove(contact);
        }

        private void SaveChanges()
        {
            // Сохраняем изменения, сделанные прямо в DataGrid (редактирование строк)
            _context.SaveChanges();
            // Можно показать уведомление, но для простоты просто обновляем
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}