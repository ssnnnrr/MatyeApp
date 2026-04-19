using Avalonia.Controls;
using Avalonia.Interactivity;
using MatyeApp.Data;
using MatyeApp.View;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MatyeApp.Pages
{
    public partial class ServiceListPage : UserControl
    {
        private int _page = 0;
        private const int _size = 3;

        public ServiceListPage()
        {
            InitializeComponent();
            DataContext = this;

            CbCategory.ItemsSource = new List<string> { "Все", "Аниме", "Новый год", "Хэллоуин", "Киберпанк", "Нуар" };
            CbCategory.SelectedIndex = 0;
            CbSort.SelectedIndex = 0;

            RbCustom.IsCheckedChanged += (s, e) => { if (RbCustom.IsChecked == true) { _page = 0; UpdateList(); } };
            RbCosplay.IsCheckedChanged += (s, e) => { if (RbCosplay.IsChecked == true) { _page = 0; UpdateList(); } };

            TbSearch.KeyUp += (s, e) => { _page = 0; UpdateList(); };
            CbCategory.SelectionChanged += (s, e) => { _page = 0; UpdateList(); };
            CbSort.SelectionChanged += (s, e) => { _page = 0; UpdateList(); };

            UpdateList();
        }

        public void UpdateList()
        {
            var q = App.DbContext.Services
                .Include(s => s.MasterServices).ThenInclude(ms => ms.Master).ThenInclude(m => m.User)
                .AsQueryable();

            if (RbCosplay.IsChecked == true) q = q.Where(x => x.Image != null && x.Image.StartsWith("KL"));
            else q = q.Where(x => x.Image != null && x.Image.StartsWith("Pr"));

            if (!string.IsNullOrEmpty(TbSearch.Text))
                q = q.Where(x => x.Name.ToLower().Contains(TbSearch.Text.ToLower()));

            if (CbCategory.SelectedItem is string selectedCat && selectedCat != "Все")
                q = q.Where(x => x.Collection.ToLower().Contains(selectedCat.ToLower()));

            switch (CbSort.SelectedIndex)
            {
                case 1: q = q.OrderByDescending(x => x.Name); break;
                case 2: q = q.OrderBy(x => x.Price); break;
                case 3: q = q.OrderByDescending(x => x.Price); break;
                default: q = q.OrderBy(x => x.Name); break;
            }

            int total = q.Count();
            if (_page < 0) _page = 0;
            if (total > 0 && _page > (total - 1) / _size) _page = (total - 1) / _size;

            ListServices.ItemsSource = q.Skip(_page * _size).Take(_size).ToList();

            BtnPrev.IsEnabled = _page > 0;
            BtnNext.IsEnabled = (_page + 1) * _size < total;
            TxtPagination.Text = $"{(_page * _size) + 1}-{Math.Min((_page + 1) * _size, total)} из {total}";
        }

        public async void BtnDelete_Click(object? s, RoutedEventArgs e)
        {
            if ((s as Button)?.DataContext is Service item)
            {
                var result = await MessageBoxManager.GetMessageBoxStandard("Удаление",
                    $"Вы уверены, что хотите удалить '{item.Name}'?", ButtonEnum.YesNo).ShowAsync();

                if (result == ButtonResult.Yes)
                {
                    App.DbContext.Services.Remove(item);
                    App.DbContext.SaveChanges();
                    UpdateList();
                }
            }
        }

        public async void BtnLogOut_Click(object? s, RoutedEventArgs e)
        {
            new AuthWindow().Show(); ((Window)VisualRoot!).Close();
        }
        private async void BtnEdit_Click(object? s, RoutedEventArgs e)
        {
            if ((s as Button)?.DataContext is Service item)
            {
                await new AddEditWindow(item).ShowDialog((Window)VisualRoot!); UpdateList();
            }
        }
        private async void BtnAdd_Click(object? s, RoutedEventArgs e)
        {
            await new AddEditWindow(null).ShowDialog((Window)VisualRoot!); UpdateList();
        }
        private void PagePrev_Click(object? s, RoutedEventArgs e) { _page--; UpdateList(); }
        private void PageNext_Click(object? s, RoutedEventArgs e) { _page++; UpdateList(); }
    }
}