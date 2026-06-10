using System;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        SendKeys.SendWait("^(#v)"); // Simuleert Ctrl+Win+V
    }
}
