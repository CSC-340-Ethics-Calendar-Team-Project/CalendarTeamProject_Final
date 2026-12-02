using System;
using System.Windows.Forms;

namespace Calendar_TeamProject
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new calendarForm());
        }
    }
}
