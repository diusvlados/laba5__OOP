
using System;
using System.Windows.Forms;
using laba5__OOP_me;

namespace laba5__OOP_me
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
