using Avalonia.Controls;
using Avalonia.Interactivity;
using MatyeApp.Pages;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace MatyeApp.View
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Content = new ServiceListPage();
        }

        private void Header_PointerPressed(object sender, Avalonia.Input.PointerPressedEventArgs e) => BeginMoveDrag(e);

        private void BtnMinimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private async void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Выход", "Закрыть приложение?", ButtonEnum.YesNo);
            var result = await box.ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }
    }
}