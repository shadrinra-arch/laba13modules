using laba9modules.Models;
using laba9modules.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace laba9modules.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogService;
        private readonly PhoneBookDbShadrin2307e1Context _context;

        // Список контактов для UI
        public ObservableCollection<ContactsLaba12> Contacts { get; set; }

        private string _newName;
        public string NewName
        {
            get => _newName;
            set { _newName = value; OnPropertyChanged(); }
        }

        private string _newPhone;
        public string NewPhone
        {
            get => _newPhone;
            set { _newPhone = value; OnPropertyChanged(); }
        }

        // Выбранный в списке контакт (для удаления/редактирования)
        private ContactsLaba12 _selectedContact;
        public ContactsLaba12 SelectedContact
        {
            get => _selectedContact;
            set { _selectedContact = value; OnPropertyChanged(); }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand SaveEditCommand { get; } // Новая команда сохранения изменений

        public MainViewModel(IDialogService dialogService, PhoneBookDbShadrin2307e1Context context)
        {
            _dialogService = dialogService;
            _context = context;

            // Загружаем данные напрямую из БД в коллекцию
            _context.ContactsLaba12s.Load();
            Contacts = _context.ContactsLaba12s.Local.ToObservableCollection();

            AddCommand = new RelayCommand(obj => AddContact(), obj => Validate());
            DeleteCommand = new RelayCommand(obj => DeleteContact(SelectedContact), obj => SelectedContact != null);
            SaveEditCommand = new RelayCommand(obj => SaveChanges(), obj => true);
        }

        // 1. Реализация добавления нового контакта через форму
        private void AddContact()
        {
            // Проверка на дубликаты в локальной коллекции и БД
            if (Contacts.Any(c => c.Phone == NewPhone))
            {
                _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                return;
            }

            // Создаем сущность, которую понимает контекст БД
            var newContact = new ContactsLaba12
            {
                Name = NewName,
                Phone = NewPhone
            };

            _context.ContactsLaba12s.Add(newContact); // Добавляем в контекст EF
            _context.SaveChanges(); // Сохраняем в физическую БД

            _dialogService.ShowInfo("Контакт успешно добавлен.");

            // Очистка полей ввода
            NewName = string.Empty;
            NewPhone = string.Empty;
        }

        // 2. Реализация сохранения изменений при редактировании контакта
        private void SaveChanges()
        {
            try
            {
                _context.SaveChanges(); // EF Core автоматически отслеживает изменения в полях сущностей
                _dialogService.ShowInfo("Изменения успешно сохранены в БД.");
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowWarning($"Ошибка при сохранении: {ex.Message}");
            }
        }

        // 3. Реализация удаления выбранного контакта из списка
        private void DeleteContact(ContactsLaba12 contact)
        {
            if (contact == null) return;

            if (_dialogService.ShowConfirmation($"Удалить контакт {contact.Name}?"))
            {
                _context.ContactsLaba12s.Remove(contact); // Удаляем из контекста
                _context.SaveChanges(); // Фиксируем в БД
                _dialogService.ShowInfo("Контакт удален.");
            }
        }

        // Валидация данных
        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(NewName)) return false;
            if (string.IsNullOrWhiteSpace(NewPhone)) return false;
            return Regex.IsMatch(NewPhone, @"^(\+7|8)?\d{10}$");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
