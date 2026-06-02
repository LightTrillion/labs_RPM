using System;
using System.Windows.Input;
using laba_9_MVVM.Models;
using laba_9_MVVM.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace laba_9_MVVM.ViewModels
{
    public class ContactEditViewModel : BaseViewModel
    {
        private readonly IDbContextFactory<PhoneBookContext> _contextFactory;
        private readonly Contact _contactToEdit;
        private readonly Action<Contact> _onSavedCallback;  // оповещение об успешном сохранении

        private string _nameInput;
        public string NameInput
        {
            get => _nameInput;
            set
            {
                _nameInput = value;
                OnPropertyChanged(nameof(NameInput));
            }
        }

        private string _phoneInput;
        public string PhoneInput
        {
            get => _phoneInput;
            set
            {
                _phoneInput = value;
                OnPropertyChanged(nameof(PhoneInput));
            }
        }

        public ICommand SaveCommand { get; }

        /// <param name="contextFactory">Фабрика контекстов БД</param>
        /// <param name="contactToEdit">Если null — режим создания нового контакта</param>
        /// <param name="onSaved">Опциональный колбэк, вызываемый после успешного сохранения</param>
        public ContactEditViewModel(IDbContextFactory<PhoneBookContext> contextFactory,
                                    Contact contactToEdit = null,
                                    Action<Contact> onSaved = null)
        {
            _contextFactory = contextFactory;
            _contactToEdit = contactToEdit;
            _onSavedCallback = onSaved;

            if (_contactToEdit != null)
            {
                NameInput = _contactToEdit.Name;
                PhoneInput = _contactToEdit.Phone;
            }

            SaveCommand = new RelayCommand(_ => SaveContact(), CanSave);
        }

        private bool CanSave(object parameter)
        {
            return !string.IsNullOrWhiteSpace(NameInput) &&
                   !string.IsNullOrWhiteSpace(PhoneInput);
        }

        private void SaveContact()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();

                if (_contactToEdit == null)
                {
                    // === CREATE (добавление нового контакта) ===
                    var newContact = new Contact
                    {
                        Name = NameInput.Trim(),
                        Phone = PhoneInput.Trim()
                    };
                    context.Contacts.Add(newContact);
                    context.SaveChanges();

                    // Оповещаем об успешном создании
                    _onSavedCallback?.Invoke(newContact);

                    MessageBox.Show("Контакт успешно добавлен!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // === UPDATE (редактирование существующего) ===
                    // Загружаем свежую версию из БД, чтобы избежать конфликта отслеживания
                    var existingContact = context.Contacts.Find(_contactToEdit.Id);
                    if (existingContact == null)
                    {
                        MessageBox.Show("Контакт не найден в базе данных.", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    existingContact.Name = NameInput.Trim();
                    existingContact.Phone = PhoneInput.Trim();
                    context.SaveChanges();

                    _onSavedCallback?.Invoke(existingContact);

                    MessageBox.Show("Контакт успешно обновлён!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Очищаем поля, если форма остаётся открытой (например, для последовательного добавления)
                if (_contactToEdit == null)
                {
                    NameInput = string.Empty;
                    PhoneInput = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}