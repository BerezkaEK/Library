using Library.Infrastructure; 
using Library.Models; 
using System.Collections.ObjectModel; 
using System.Linq; 
using System.Windows; 
using System.Windows.Input; 

namespace Library.ViewModels 
{
    //лоооогика экрана читателей
    public class ReadersViewModel : ViewModelBase
    {
        //коллекция читателей
        public ObservableCollection<Reader> Readers { get; set; }


        private Reader _selectedReader;                                                                                                             //выбранный читатель в таблице
        public Reader SelectedReader
        {
            get => _selectedReader;
            set { _selectedReader = value; OnPropertyChanged(); }
        }

        //текст поиска
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); LoadReaders(); } // При вводе фильтруем
        }

        //команды управления
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        //конструктор
        public ReadersViewModel()
        {
            Readers = new ObservableCollection<Reader>();
            AddCommand = new RelayCommand(Add);
            EditCommand = new RelayCommand(Edit, o => SelectedReader != null);
            DeleteCommand = new RelayCommand(Delete, o => SelectedReader != null);
            LoadReaders(); //загружаем при старте
        }

        //метод загрузки читателей из БД
        private void LoadReaders()
        {
            using (var db = new LibraryContext())
            {
                var list = db.Readers.ToList();
                //фильтрация по фио
                if (!string.IsNullOrEmpty(SearchText))
                    list = list.Where(r => r.FullName.Contains(SearchText)).ToList();

                Readers.Clear();
                foreach (var r in list) Readers.Add(r);
            }
        }

        //открытие окна добавления
        private void Add(object obj)
        {
            var window = new Views.ReaderFormWindow(null);
            if (window.ShowDialog() == true) LoadReaders();
        }

        //открытие окна редактирования
        private void Edit(object obj)
        {
            var window = new Views.ReaderFormWindow(SelectedReader);
            if (window.ShowDialog() == true) LoadReaders();
        }

        //удаление читателя
        private void Delete(object obj)
        {
            if (MessageBox.Show("Удалить читателя?", "Вопрос", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new LibraryContext())
                {
                    db.Readers.Remove(db.Readers.Find(SelectedReader.Id));
                    db.SaveChanges();
                }
                LoadReaders();
            }
        }
    }
}