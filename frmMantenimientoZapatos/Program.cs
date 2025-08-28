using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMantenimientoZapatos
{
    internal static class Program
    {
        /// <summary>
        /// 20220163
        /// fabiola margarita rivera garcia
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMantenimientoZapatos());
        }
    }
}
