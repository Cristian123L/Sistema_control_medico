using System;
using System.Collections.Generic;
using System.Text;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.Backend
{
    public static class SesionActual
    {
        public static Usuario? Usuario { get; private set; }

        public static void IniciarSesion(Usuario usuario)
        {
            Usuario = usuario;
        }

        public static void CerrarSesion()
        {
            Usuario = null;
        }

        public static bool HaySesionActiva => Usuario != null;

        public static bool EsAdmin() =>
            Usuario != null && Usuario.Rol == "ADMIN";

        public static bool PuedeModificarInventario() =>
            Usuario != null && (Usuario.Rol == "ADMIN" || Usuario.Rol == "OPERADOR");

        public static bool EsSoloConsulta() =>
            Usuario != null && Usuario.Rol == "CONSULTA";
    }
}