using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Planeador_de_rotina
{
    internal static class Program
    {
       
        /// Ponto de entrada principal para o aplicativo.
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new splash()); 
        }
    }
}
