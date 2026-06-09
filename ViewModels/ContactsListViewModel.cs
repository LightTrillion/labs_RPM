using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using laba_9_MVVM.Models;
using laba_9_MVVM.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace laba_9_MVVM.ViewModels;

public class ContactsListViewModel : BaseViewModel
{
    private readonly IDbContextFactory<PhoneBookContext> _contextFactory;
    private ObservableCollection<Contact> _contacts;
    private Contact _selectedContact;

    public ObservableCollection<Contact> Contacts
    {
        get => _contacts;
        set { _contacts = value; OnPropertyChanged(nameof(Contacts)); }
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

    private void AddNewContact()
    {
        var newContact = new Contact { Id = 0, Name = "Новый контакт", Phone = "" };
        Contacts.Add(newContact);
        SelectedContact = newContact;
    }

    private void SaveAllChanges()
    {
        try
        {
            using var context = _contextFactory.CreateDbContext();
            foreach (var contact in Contacts)
            {
                if (contact.Id == 0)
                {
                    context.Contacts.Add(contact);
                }
                else
                {
                    var existing = context.Contacts.Find(contact.Id);
                    if (existing != null)
                    {
                        existing.Name = contact.Name;
                        existing.Phone = contact.Phone;
                    }
                    else
                    {
                        context.Contacts.Add(contact);
                    }
                }
            }
            context.SaveChanges();
            MessageBox.Show("Все изменения сохранены!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            LoadContacts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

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
                context.Contacts.Attach(contact);
                context.Contacts.Remove(contact);
                context.SaveChanges();
            }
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