using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace practica2
{
    public partial class Form1 : Form
    {
        List<Tarea> listaTareas = new List<Tarea>();

        public Form1()
        {
            InitializeComponent();
        }

        public class Tarea
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public DateTime Fecha { get; set; }
            public string Lugar { get; set; }
            public string Estado { get; set; }
        }

        private void ActualizarGrid()
        {
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = listaTareas;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            Tarea nueva = new Tarea()
            {
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Fecha = dtpFecha.Value,
                Lugar = txtLugar.Text,
                Estado = cmbEstado.SelectedItem.ToString()
            };

            listaTareas.Add(nueva);
            ActualizarGrid();
            MessageBox.Show("Tarea agregada correctamente.");
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;

                listaTareas[index].Codigo = txtCodigo.Text;
                listaTareas[index].Nombre = txtNombre.Text;
                listaTareas[index].Descripcion = txtDescripcion.Text;
                listaTareas[index].Fecha = dtpFecha.Value;
                listaTareas[index].Lugar = txtLugar.Text;

                if (cmbEstado.SelectedItem != null)
                {
                    listaTareas[index].Estado = cmbEstado.SelectedItem.ToString();
                }

                ActualizarGrid();
                MessageBox.Show("Tarea editada correctamente.");
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Seleccione una tarea para editar.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas.RemoveAt(index);
                ActualizarGrid();
                MessageBox.Show("Tarea eliminada correctamente.");
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Seleccione una tarea para eliminar.");
            }
        }

        private void dgvTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvTareas.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dgvTareas.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDescripcion.Text = dgvTareas.Rows[e.RowIndex].Cells[2].Value.ToString();
                dtpFecha.Value = (DateTime)dgvTareas.Rows[e.RowIndex].Cells[3].Value;
                txtLugar.Text = dgvTareas.Rows[e.RowIndex].Cells[4].Value.ToString();

                // ✅ Asignar el estado al ComboBox de forma segura
                string estado = dgvTareas.Rows[e.RowIndex].Cells[5].Value.ToString();
                int index = cmbEstado.FindStringExact(estado);
                if (index >= 0)
                {
                    cmbEstado.SelectedIndex = index;
                }
                else
                {
                    cmbEstado.SelectedIndex = -1;
                }

                // ✅ Seleccionar automáticamente el texto
                txtCodigo.SelectAll();
                txtNombre.SelectAll();
                txtDescripcion.SelectAll();
                txtLugar.SelectAll();
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtLugar.Clear();
            cmbEstado.SelectedIndex = -1;
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            MessageBox.Show("La fecha seleccionada es: " + dtpFecha.Value.ToString("dd/MM/yyyy"));
        }

        // Buscar por código
        private void btnBuscarCodigo_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscarCodigo.Text.Trim();
            var resultado = listaTareas.Where(t => t.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)).ToList();

            if (resultado.Count > 0)
            {
                dgvTareas.DataSource = null;
                dgvTareas.DataSource = resultado;
            }
            else
            {
                MessageBox.Show("No se encontró ninguna tarea con ese código.");
            }
        }

        // Buscar por estado
        private void btnBuscarEstado_Click(object sender, EventArgs e)
        {
            if (cmbBuscarEstado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un estado para buscar.");
                return;
            }

            string estado = cmbBuscarEstado.SelectedItem.ToString();
            var resultado = listaTareas.Where(t => t.Estado == estado).ToList();

            dgvTareas.DataSource = null;
            dgvTareas.DataSource = resultado;
        }

        // Buscar por fechas
        private void btnBuscarFecha_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            var resultado = listaTareas.Where(t => t.Fecha.Date >= desde && t.Fecha.Date <= hasta).ToList();

            dgvTareas.DataSource = null;
            dgvTareas.DataSource = resultado;
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCodigo_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
