using ControlMaterialMedico.Frontend.Auth;
using ControlMaterialMedico.Frontend.Main;


namespace ControlMaterialMedico
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {            
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
            //Application.Run(new FrmMenuPrincipal());
        }
    }
}