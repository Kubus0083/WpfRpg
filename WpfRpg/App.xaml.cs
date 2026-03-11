using System.Configuration;
using System.Data;
using System.Windows;

namespace WpfRpg
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            

            if (e.Args.Contains("--GUI"))
            {


                MainMenu mw = new MainMenu();
                mw.ShowDialog();
                
            }
            else
            {
                
                new Program().Start();
            }
            this.Shutdown();
        }
    }

}
