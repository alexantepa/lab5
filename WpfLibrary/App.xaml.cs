using Book.BusinessLogic;
using DataAccessLayer;
using Ninject;
using Shared;
using System.Windows;
using ViewModel;

namespace WpfLibrary
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ViewModelManager? viewModelManager;
        private ViewManager? viewManager;
        private AppDbContext? dbContext;
        private StandardKernel? kernel;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            kernel = new StandardKernel(new SimpleConfigModule());
            
            IModel model = kernel.Get<IModel>();

            viewManager = new ViewManager();
            viewModelManager = new ViewModelManager(model);
            viewModelManager.ViewModelReady += viewManager.Show;
            viewModelManager.Start();
            
        }

        protected override void OnExit(ExitEventArgs e)
        {
            kernel?.Dispose();
            base.OnExit(e);
        }
    }
}
