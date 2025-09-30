using System;
using System.Data;
using System.Data.Odbc;

namespace CapaControlador_Menu
{
    public class CN_Bodegas
    {
        private string connectionString = "Dsn=bdasis22p2k25"; // Ajusta según tu configuración ODBC

        public DataTable MostrarBodegas()
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Pk_Codigo_Bodega, Cmp_Nombre_Bodega, Cmp_Estatus_Bodega FROM Tbl_Bodega";
                    OdbcDataAdapter da = new OdbcDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar bodegas: " + ex.Message);
            }
        }

        public DataTable MostrarBitacora()
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                   (SELECT Cmp_Nombre_Usuario FROM Tbl_Usuario WHERE Pk_Id_Usuario = Tbl_Bitacora.Fk_Id_Usuario) AS usuario,
                                   Cmp_Accion AS accion,
                                   Cmp_Fecha AS fecha_hora,
                                   Cmp_Ip AS detalles,
                                   Fk_Id_Usuario AS codigo_usuario
                                   FROM Tbl_Bitacora ORDER BY Cmp_Fecha DESC";
                    OdbcDataAdapter da = new OdbcDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar bitácora: " + ex.Message);
            }
        }

        private void RegistrarBitacora(int usuarioId, string accion, string codigoBodega, string detalles)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Tbl_Bitacora 
                               (Fk_Id_Usuario, Fk_Id_Aplicacion, Cmp_Fecha, Cmp_Accion, Cmp_Ip, Cmp_Nombre_Pc, Cmp_Login_Estado)
                               VALUES (?, NULL, NOW(), ?, '127.0.0.1', 'SERVER', b'1')";
                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                        cmd.Parameters.AddWithValue("@accion", accion + " - Bodega: " + codigoBodega + " - Detalles: " + detalles);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en bitácora: " + ex.Message);
            }
        }

        public void InsertarBodega(string codigo, string nombre, string estatus, int usuarioId)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Tbl_Bodega (Pk_Codigo_Bodega, Cmp_Nombre_Bodega, Cmp_Estatus_Bodega) VALUES (?, ?, ?)";
                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@estatus", estatus);
                        cmd.ExecuteNonQuery();
                        RegistrarBitacora(usuarioId, "INSERT", codigo, $"Nueva bodega: {nombre}, Estatus: {estatus}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar bodega: " + ex.Message);
            }
        }

        public void EditarBodega(string codigo, string nombre, string estatus, int usuarioId)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Tbl_Bodega SET Cmp_Nombre_Bodega = ?, Cmp_Estatus_Bodega = ? WHERE Pk_Codigo_Bodega = ?";
                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@estatus", estatus);
                        cmd.Parameters.AddWithValue("@codigo", codigo);
                        cmd.ExecuteNonQuery();
                        RegistrarBitacora(usuarioId, "UPDATE", codigo, $"Bodega actualizada: {nombre}, Estatus: {estatus}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar bodega: " + ex.Message);
            }
        }

        public void EliminarBodega(string codigo, int usuarioId)
        {
            try
            {
                string nombreBodega = "";
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string querySelect = "SELECT Cmp_Nombre_Bodega FROM Tbl_Bodega WHERE Pk_Codigo_Bodega = ?";
                    using (OdbcCommand cmd = new OdbcCommand(querySelect, conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);
                        var result = cmd.ExecuteScalar();
                        nombreBodega = result?.ToString() ?? "";
                    }
                    string queryDelete = "DELETE FROM Tbl_Bodega WHERE Pk_Codigo_Bodega = ?";
                    using (OdbcCommand cmd = new OdbcCommand(queryDelete, conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);
                        cmd.ExecuteNonQuery();
                        RegistrarBitacora(usuarioId, "DELETE", codigo, $"Bodega eliminada: {nombreBodega}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar bodega: " + ex.Message);
            }
        }
    }
}