using System;
using System.Windows.Forms;

namespace CyberClubV2
{
    internal static class Program
    {
        // Точка входа — здесь запускается приложение
        [STAThread]
        static void Main()
        {
            // Стандартная инициализация Windows Forms
            ApplicationConfiguration.Initialize();

            // Запускаем приложение с формы входа
            Application.Run(new LoginForm());
        }
    }
}
