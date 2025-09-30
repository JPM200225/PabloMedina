using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaControlador_Menu; // Asegúrate de que esta referencia exista

namespace CapaVista_Menu
{
    public partial class MenuGeneral : Form
    {
        // Conexión (puedes moverla a una clase separada como Conexiones.cs si ya existe)
        private string connectionString = "Dsn=bdasis22p2k25"; // Ajusta según tu configuración ODBC

        public MenuGeneral()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de cerrar sesión?", "Mensaje",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                this.Close(); // Cierra el formulario
        }

        private void consultaBitacoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Asumiendo que frmBitacora está en CapaVista_Seguridad (ajusta el namespace si es diferente)
            CapaVista_Seguridad.frmBitacora bitacora = new CapaVista_Seguridad.frmBitacora();
            bitacora.ShowDialog();
        }

        private void MenuGeneral_Load(object sender, EventArgs e)
        {
            // Inicialización adicional si es necesaria
        }

        private void label4_Click(object sender, EventArgs e)
        {
            // Método vacío, puedes eliminarlo si no lo usas
        }

        // Método para abrir el formulario de bodegas (agrega este bloque)
        private void mantenimiento1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBodegas bodegas = new frmBodegas();
            bodegas.ShowDialog();
        }
    }

    // Clase frmBodegas (agrega este bloque dentro de MenuGeneral.cs temporalmente, luego muévelo a un archivo separado)
    public partial class frmBodegas : Form
    {
        private CN_Bodegas cnBodegas = new CN_Bodegas();
        private int usuarioId = 1; // Reemplaza con el ID del usuario logueado

        // Controles (agrega estos manualmente o usa el diseñador)
        private Label lblCodigo = new Label { Text = "Codigo_Bodega:", Location = new Point(10, 10) };
        private TextBox txtCodigo = new TextBox { Location = new Point(120, 10), Width = 200 };
        private Label lblNombre = new Label { Text = "Nombre_Bodega:", Location = new Point(10, 40) };
        private TextBox txtNombre = new TextBox { Location = new Point(120, 40), Width = 200 };
        private Label lblEstatus = new Label { Text = "estatus:", Location = new Point(10, 70) };
        private TextBox txtEstatus = new TextBox { Location = new Point(120, 70), Width = 200 };
        private Button btnGuardar = new Button { Text = "Guardar", Location = new Point(10, 110), Width = 100 };
        private Button btnListaBodega = new Button { Text = "Lista De Bodega", Location = new Point(120, 110), Width = 150 };
        private Button btnAyuda = new Button { Text = "Ayuda", Location = new Point(10, 150), Width = 100 };
        private Button btnVerReporte = new Button { Text = "Ver Reporte", Location = new Point(120, 150), Width = 100 };
        private Button btnEliminar = new Button { Text = "Eliminar", Location = new Point(230, 150), Width = 100 };
        private DataGridView dgvBodegas = new DataGridView { Location = new Point(10, 190), Width = 500, Height = 200 };

        public frmBodegas()
        {
            this.Size = new Size(550, 450);
            this.Controls.Add(lblCodigo);
            this.Controls.Add(txtCodigo);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblEstatus);
            this.Controls.Add(txtEstatus);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnListaBodega);
            this.Controls.Add(btnAyuda);
            this.Controls.Add(btnVerReporte);
            this.Controls.Add(btnEliminar);
            this.Controls.Add(dgvBodegas);

            btnGuardar.Click += btnGuardar_Click;
            btnListaBodega.Click += btnListaBodega_Click;
            btnAyuda.Click += btnAyuda_Click;
            btnVerReporte.Click += btnVerReporte_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvBodegas.CellClick += dgvBodegas_CellClick;
        }

        private void CargarBodegas()
        {
            dgvBodegas.DataSource = cnBodegas.MostrarBodegas();
            dgvBodegas.Columns["Pk_Codigo_Bodega"].HeaderText = "Código";
            dgvBodegas.Columns["Cmp_Nombre_Bodega"].HeaderText = "Nombre";
            dgvBodegas.Columns["Cmp_Estatus_Bodega"].HeaderText = "Estatus";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigo.Text.Trim();
                string nombre = txtNombre.Text.Trim();
                string estatus = txtEstatus.Text.Trim();

                if (string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(estatus))
                {
                    MessageBox.Show("Todos los campos son requeridos.");
                    return;
                }

                DataTable dt = cnBodegas.MostrarBodegas();
                bool existe = dt.AsEnumerable().Any(row => row["Pk_Codigo_Bodega"].ToString() == codigo);

                if (existe)
                {
                    cnBodegas.EditarBodega(codigo, nombre, estatus, usuarioId);
                    MessageBox.Show("Bodega actualizada correctamente.");
                }
                else
                {
                    cnBodegas.InsertarBodega(codigo, nombre, estatus, usuarioId);
                    MessageBox.Show("Bodega insertada correctamente.");
                }

                CargarBodegas();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigo.Text.Trim();
                if (string.IsNullOrEmpty(codigo))
                {
                    MessageBox.Show("Ingrese el código para eliminar.");
                    return;
                }

                if (MessageBox.Show("¿Está seguro de eliminar esta bodega?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    cnBodegas.EliminarBodega(codigo, usuarioId);
                    MessageBox.Show("Bodega eliminada correctamente.");
                    CargarBodegas();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnListaBodega_Click(object sender, EventArgs e)
        {
            CargarBodegas();
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ayuda: \n- Código: VARCHAR(5), único.\n- Nombre: Hasta 60 caracteres.\n- Estatus: 'A' para activo, 'I' para inactivo.\nUse Guardar para insertar/actualizar, Eliminar para borrar, Lista para ver todas.");
        }

        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            DataTable dt = cnBodegas.MostrarBitacora();
            MessageBox.Show("Reporte generado. (Implementa visualización real aquí)");
            cnBodegas.RegistrarBitacora(usuarioId, "REPORT", "N/A", "Reporte de Bodegas visto");
        }

        private void dgvBodegas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBodegas.Rows[e.RowIndex];
                txtCodigo.Text = row.Cells["Pk_Codigo_Bodega"].Value.ToString();
                txtNombre.Text = row.Cells["Cmp_Nombre_Bodega"].Value.ToString();
                txtEstatus.Text = row.Cells["Cmp_Estatus_Bodega"].Value.ToString();
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtEstatus.Clear();
        }
    }
}

