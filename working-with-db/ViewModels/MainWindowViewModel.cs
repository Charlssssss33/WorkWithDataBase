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

        private List<Products> _allProducts = new();
        public ObservableCollection<Products> Products { get; set; } = new();
        public ObservableCollection<Category> Categories { get; set; } = new();

        [ObservableProperty]
        private string _searchText;

        [ObservableProperty]
        private Category _selectedCategory;

        public MainWindowViewModel()
        {
            LoadData();
        }

        private async void LoadData()
        {
            Products.Clear();
            Categories.Clear();

            Categories.Add(new Category() { Id = -1, Name = "Все", Products = _allProducts });

            foreach (var product in await db.Products.ToListAsync())
            {
                Products.Add(product);
                _allProducts.Add(product);
            }

            foreach (var category in await db.Categories.ToListAsync())
            {
                Categories.Add(category);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedCategoryChanged(Category value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var query = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(p => p.Name.ToLower().Contains(SearchText));
            }

            if (SelectedCategory != null && SelectedCategory.Id != -1)
            {
                query = query.Where(p => p.Category.Id == SelectedCategory.Id);
            }

            Products.Clear();

            foreach (var item in query)
            {
                Products.Add(item);
            }
        }
    }
}
