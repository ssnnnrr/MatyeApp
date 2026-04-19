using Avalonia.Controls;
using MatyeApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace MatyeApp.View
{
    public partial class AddEditWindow : Window
    {
        private Service? _item;
        private List<string> _collections = new List<string> { "Аниме", "Новый год", "Хэллоуин", "Киберпанк", "Нуар" };

        public AddEditWindow(Service? item)
        {
            InitializeComponent();
            _item = item;

            CbMaster.ItemsSource = App.DbContext.Masters.Include(m => m.User).ToList();
            CbCollection.ItemsSource = _collections;

            if (_item != null)
            {
                TbName.Text = _item.Name;
                NumPrice.Value = (decimal)_item.Price;
                TbImg.Text = _item.Image;
                CbCollection.SelectedItem = _item.Collection;
                if (_item.Image != null && _item.Image.StartsWith("KL"))
                    RbTypeCosplay.IsChecked = true;
                else
                    RbTypeCustom.IsChecked = true;

                var link = App.DbContext.MasterServices.FirstOrDefault(ms => ms.ServiceId == _item.Id);
                if (link != null)
                    CbMaster.SelectedItem = App.DbContext.Masters.FirstOrDefault(m => m.Id == link.MasterId);
            }
        }

        private void Save_Click(object? s, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text)) return;

            if (_item == null)
            {
                _item = new Service();
                App.DbContext.Services.Add(_item);
            }

            _item.Name = TbName.Text;
            _item.Price = (decimal)(NumPrice.Value ?? 0);
            _item.Collection = CbCollection.SelectedItem as string;

            string fileName = TbImg.Text ?? "default.jpg";

            string[] prefixesToRemove = { "KL_", "Pr_", "KL", "Pr" };
            foreach (var p in prefixesToRemove)
            {
                if (fileName.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                {
                    fileName = fileName.Substring(p.Length);
                    if (fileName.StartsWith("_")) fileName = fileName.Substring(1);
                    break;
                }
            }

            if (RbTypeCosplay.IsChecked == true)
                _item.Image = "KL" + fileName;
            else
                _item.Image = "Pr" + fileName;

            _item.ChangeTime = DateTime.Now;

            if (CbMaster.SelectedItem is Master m)
            {
                var oldLinks = App.DbContext.MasterServices.Where(ms => ms.ServiceId == _item.Id);
                App.DbContext.MasterServices.RemoveRange(oldLinks);
                App.DbContext.MasterServices.Add(new MasterService { Service = _item, Master = m });
            }

            App.DbContext.SaveChanges();
            Close();
        }

        private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Close();
    }
}