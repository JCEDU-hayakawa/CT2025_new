using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace SerialChk
{
    /// <summary>
    /// App.xaml の相互作用ロジック
    /// </summary>
    public partial class App : Application
    {
        public static string[] CommandLineArgs { get; private set; }
        public static int nResult;

        private static Mutex mutexObject;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            nResult = 0;

            if (e.Args.Length == 0)
            {
                CommandLineArgs = new string[] { };
                return;
            }
            CommandLineArgs = e.Args;
        }

        [STAThread]
        public static int Main()
        {
            try
            {
                mutexObject = new Mutex(false, @"Global\" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
            }
            catch
            {
                return nResult;
            }

            if (mutexObject.WaitOne(0, false))
            {
                App app = new App();
                app.InitializeComponent();
                app.Run();

                mutexObject.ReleaseMutex();
            }

            mutexObject.Close();

            return nResult;
        }

        public static void DoEvents()
        {
            DispatcherFrame frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(ExitFrame), frame);

            Dispatcher.PushFrame(frame);
        }

        public static object ExitFrame(object f)
        {
            ((DispatcherFrame)f).Continue = false;
            return null;
        }
    }
}
