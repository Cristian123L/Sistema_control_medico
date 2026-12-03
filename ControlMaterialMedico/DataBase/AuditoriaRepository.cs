using System;
using System.Collections.Generic;
using MySqlConnector;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.DataBase
{
    public class AuditoriaRepository
    {
        public List<Auditoria> ObtenerRegistros(string filtroTabla = "TODAS", string filtroOperacion = "TODAS")
        {
            var lista = new List<Auditoria>();

            using var conn = ConexionDB.ObtenerConexion();
            conn.Open();

            string query = @"SELECT id_auditoria, tabla_afectada, operacion, fecha_hora, usuario_bd, datos_anteriores, datos_nuevos
                             FROM auditoria
                             WHERE (@tabla = 'TODAS' OR tabla_afectada = @tabla)
                               AND (@operacion = 'TODAS' OR operacion = @operacion)
                             ORDER BY id_auditoria DESC;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@tabla", filtroTabla);
            cmd.Parameters.AddWithValue("@operacion", filtroOperacion);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Auditoria
                {
                    IdAuditoria = Convert.ToInt32(reader["id_auditoria"]),
                    TablaAfectada = reader["tabla_afectada"].ToString() ?? string.Empty,
                    Operacion = reader["operacion"].ToString() ?? string.Empty,
                    FechaHora = Convert.ToDateTime(reader["fecha_hora"]),
                    UsuarioBd = reader["usuario_bd"].ToString() ?? string.Empty,
                    DatosAnteriores = reader["datos_anteriores"] == DBNull.Value ? "-" : reader["datos_anteriores"].ToString(),
                    DatosNuevos = reader["datos_nuevos"] == DBNull.Value ? "-" : reader["datos_nuevos"].ToString()
                });
            }

            return lista;
        }
    }
}