using System;
using System.Windows.Forms;

namespace Example
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetDefaultFont (new System.Drawing.Font ("Microsoft Sans Serif", 8.25f));
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
