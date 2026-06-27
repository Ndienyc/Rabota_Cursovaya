using System;
using System.Windows.Forms;

namespace CyberClub
{
    internal static class Program
    {
        // Точка входа в приложение. 
        // STAThread нужен для Windows Forms — без него программа не запустится.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm()); // Начинаем с формы входа
        }
    }
}
