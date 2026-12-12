using Library.Infrastructure;
using Library.Models;
using System; 
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Library.ViewModels
{
    //лоооогика экрана читателей
    public class ReadersViewModel : ViewModelBase                                                                                                   //наследуемся от базы, чтобы UI обновлялся
    {

        //коллекция читателей
        public ObservableCollection<Reader> Readers { get; set; }      //список читателей, привязанный к DataGrid

        private Reader _selectedReader;                                                                                                             //выбранный читатель в таблице
        public Reader SelectedReader                                                                                                                //свойство для получения выбранной строки
        {
            get => _selectedReader;                                    //возвращаем тек значение
            set { _selectedReader = value; OnPropertyChanged(); }
        }

        //текст поиска
        private string _searchText;                                                                                                                 //поле для хранения текста из TextBox
        public string SearchText      //свойство поиска
        {
            get => _searchText;                                                                                                                     //возвращаем текст
            set { _searchText = value; OnPropertyChanged(); LoadReaders(); }                                                                        //при вводе фильтруем
        }

        //событие для запроса открытия окна 
        public event Action<Reader> ShowFormRequested;

        //команды управления
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        //конструктор
        public ReadersViewModel()
        {
            Readers = new ObservableCollection<Reader>();                                                                                           //создаем пустую коллекцию
            AddCommand = new RelayCommand(Add);                                                                                     //привязываем метод Add к команде
            EditCommand = new RelayCommand(Edit, o => SelectedReader != null);                                                      //метод Edit сработает, только если выбран читатель
            DeleteCommand = new RelayCommand(Delete, o => SelectedReader != null);                                                                  //также Delit
            LoadReaders();                         
        }

        //метод загрузки читателей из бд
        public void LoadReaders()
        {
            using (var db = new LibraryContext())  //соединение с бд
            {
                var list = db.Readers.ToList();                                                                                                     //достаем всех читателей из таблицы
                //фильтрация по фио
                if (!string.IsNullOrEmpty(SearchText))                                      //если поле поиска не пустое
                    list = list.Where(r => r.FullName.Contains(SearchText)).ToList();                                                               //фильтруем список через LINQ

                Readers.Clear();
                foreach (var r in list) Readers.Add(r);
            }
        }

        //открытие окна добавления
        private void Add(object obj)
        {
            ShowFormRequested?.Invoke(null);                                                                                    //вызываем событие (null = добавление)
        }

        //открытие окна редактирования
        private void Edit(object obj)
        {
            ShowFormRequested?.Invoke(SelectedReader);                                                                          //вызываем событие и передаем выбранного читателя
        }

        //удаление читателя
        private void Delete(object obj)
        {
            if (MessageBox.Show("Удалить читателя?", "Вопрос", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new LibraryContext())      //подключаемся к бд
                {
                    db.Readers.Remove(db.Readers.Find(SelectedReader.Id));  //по ID и удаляем
                    db.SaveChanges();                                                                                                               //сохранить изменения навсегда
                }
                LoadReaders();
            }
        }
    }
}