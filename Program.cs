using System;
using System.Windows.Forms;

namespace Quejas_Municipalidad
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // Aquí arranca tu formulario principal
        }
    }
}
