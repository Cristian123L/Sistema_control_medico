using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ControlMaterialMedico.Backend
{
    public static class SeguridadService
    {
        public static string EncriptarSHA256(string textoPlano)
        {
            using SHA256 sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(textoPlano);
            byte[] hashBytes = sha256.ComputeHash(bytes);

            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashBytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
