using Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;
using Book.BusinessLogic;
using DataAccessLayer;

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

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            dbContext = new AppDbContext();
            var repository = new EntityRepository<Book.model.Book>(dbContext);
            var logic = new Book.businessLogic.Logic(repository);
            IModel model = new BookModelFacade(logic);

            viewManager = new ViewManager();
            viewModelManager = new ViewModelManager(model);
            viewModelManager.ViewModelReady += viewManager.Show;
            viewModelManager.Start();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            dbContext?.Dispose();
            base.OnExit(e);
        }
    }
}
