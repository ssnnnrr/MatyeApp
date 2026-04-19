using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MatyeApp.Data;
using MatyeApp.View;


namespace MatyeApp
{
    public partial class App : Application
    {
        public static AppDbContext DbContext = new AppDbContext();
        public static User? CurrentUser { get; set; }
        public override void Initialize()
        {

            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new AuthWindow();
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}