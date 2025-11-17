using Lab3U20240573.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

//Nombre: Steveen Antonio Portillo Gomez
//Carnet: U20240573
//Autoevaluacion Lab 3: 10
namespace Lab3U20240573
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
