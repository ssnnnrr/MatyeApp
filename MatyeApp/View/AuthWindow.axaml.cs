using Avalonia.Controls;
using Avalonia.Interactivity;
using MatyeApp.Data;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Linq;

namespace MatyeApp.View
{
    public partial class AuthWindow : Window
    {
        public AuthWindow() => InitializeComponent();

        private async void Login_Click(object? sender, RoutedEventArgs e)
        {
            var user = App.DbContext.Users.FirstOrDefault(u => u.Email == TbLogin.Text && u.Password == TbPass.Text);

            if (user != null)
            {
                if (user.RoleId == 1) 
                {
                    App.CurrentUser = user;
                    new MainWindow().Show();
                    this.Close();
                }
                else
                {
                    await MessageBoxManager.GetMessageBoxStandard("Доступ", "Вход только для Администратора").ShowAsync();
                }
            }
            else
            {
                await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Неверный логин или пароль").ShowAsync();
            }
        }

        private void Exit_Click(object? sender, RoutedEventArgs e) => Environment.Exit(0);
    }
}