using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using workingwithdb.data;
using workingwithdb.Models;
using System.Linq;

using System.Collections.ObjectModel;


namespace working_with_db.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly ShopContext db = new();

        private List<Products> _allProducts;
        public ObservableCollection<Products> Products { get; } = new();

        [ObservableProperty]
        private string _searchText;

        [ObservableProperty]
        private string _selectedCategory;

        [ObservableProperty]
        private string _selectedSort;


        public List<string> Categories { get; } = new()
        {
            "Все",
            "Смартфоны",
            "Ноутбуки",
            "Планшеты",
            "Умные часы",
            "Наушники",
            "Мыши",
            "Клавиатуры",
            "Жесткие диски",
            "Мониторы",
            "Цифро камеры",
            "Тевелизоры",
            "Консоли",
            "Маршрутизаторы",
            "Портативные колонки",
            "Флешки"

        };

        public List<string> SortOptions { get; } = new()
        {
            "Reset",
            "Name ↑",
            "Name ↓",
            "Price ↑",
            "Price ↓"
        };

        private void LoadProducts()
        {
            _allProducts = new List<Products>
            {
                new Products { Name = "Apple iPhone 13", Category = "Смартфоны", Price = 79999 },
                new Products { Name = "Dell XPS 13", Category = "Ноутбуки", Price = 99999 },
                new Products { Name = "Samsung Galaxy Tab S8", Category = "Планшеты", Price = 69999 },
                new Products { Name = "Apple Watch Series 7", Category = "Умные часы", Price = 39999 },
                new Products { Name = "Sony WH-1000XM4", Category = "Мониторы", Price = 34999 },
                new Products { Name = "Logitech MX Master 3", Category = "Мыши ", Price = 9099 }
            };
        }

         public MainWindowViewModel()
         {
            LoadProducts();
            SelectedCategory = "All";
            SelectedSort = "Reset";
            ApplyFilters();
         }

         partial void OnSelectedCategoryChanged(string value)
         {
            ApplyFilters();
         }

         partial void OnSelectedSortChanged(string value)
         {
            ApplyFilters();
         }

         partial void OnSearchTextChanged(string value)
         {
            ApplyFilters();
         }

         private void ApplyFilters()
         {
            var query = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(p => p.Name.ToLower().Contains(SearchText.ToLower()));
            }

            if (SelectedCategory != "All")
            {
                query = query.Where(p => p.Category == SelectedCategory);
            }


            query = SelectedSort switch
            {
                "Name ↑" => query.OrderBy(p => p.Name),
                "Name ↓" => query.OrderByDescending(p => p.Name),
                "Price ↑" => query.OrderBy(p => p.Price),
                "Price ↓" => query.OrderByDescending(p => p.Price),
                _ => query
            };

            Debug.WriteLine(query.ToString());

            Products.Clear();

            foreach (var item in query)
            {
                Products.Add(item);
            }
         }
    } 
}
