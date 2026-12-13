using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AppFinal.Object;

namespace AppFinal
{
    public partial class MarcaPrincipal : UserControl
    {
        List<MarcaClass> marcas = new List<MarcaClass>();
        bool cargando = false;

        public event EventHandler? VolverAlInicio;

        public MarcaPrincipal()
        {
            InitializeComponent();

            textBox1.MaxLength = 100;
            textBox2.MaxLength = 255;
            checkBox1.Checked = true;

            Load += MarcaPrincipal_Load;
            textBox3.TextChanged += textBox3_TextChanged;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            pictureBox1.Click += pictureBox1_Click;
            pictureBox2.Click += pictureBox2_Click;
            pictureBox3.Click += pictureBox3_Click;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            VolverAlInicio?.Invoke(this, EventArgs.Empty);
        }

        private void CargarDesdeSql()
        {
            using var context = new DataContext();
            marcas = context.Marcas.OrderBy(m => m.Nombre).ToList();
            MostrarLista();
        }

        private void MostrarLista()
        {
            string filtro = textBox3.Text.Trim().ToLower();

            var lista = marcas.Where(m => filtro == ""
                                       || m.Id.ToString() == filtro
                                       || m.Nombre.ToLower().Contains(filtro)
                                       || m.Descripcion.ToLower().Contains(filtro)).ToList();

            cargando = true;
            listBox1.DataSource = null;
            listBox1.DataSource = lista;
            listBox1.SelectedIndex = -1;
            cargando = false;
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            checkBox1.Checked = true;
            listBox1.SelectedIndex = -1;
        }

        private void MarcaPrincipal_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            CargarDesdeSql();
        }

        private void textBox3_TextChanged(object? sender, EventArgs e)
        {
            MostrarLista();
        }

        private void listBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cargando) return;

            var seleccionada = listBox1.SelectedItem as MarcaClass;
            if (seleccionada == null) return;

            textBox1.Text = seleccionada.Nombre;
            textBox2.Text = seleccionada.Descripcion;
            checkBox1.Checked = seleccionada.Activo;
        }

        private void pictureBox1_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            try
            {
                string nombre = textBox1.Text.Trim();
                string descripcion = textBox2.Text.Trim();

                using var context = new DataContext();
                if (context.Marcas.Any(m => m.Nombre == nombre))
                {
                    MessageBox.Show("Ya existe una marca con ese nombre.");
                    return;
                }

                var marca = new MarcaClass(0, nombre, descripcion, checkBox1.Checked);
                context.Marcas.Add(marca);
                context.SaveChanges();

                CargarDesdeSql();
                LimpiarCampos();
                MessageBox.Show("Marca agregada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureBox2_Click(object? sender, EventArgs e)
        {
            var seleccionada = listBox1.SelectedItem as MarcaClass;
            if (seleccionada == null)
            {
                MessageBox.Show("Seleccione una marca de la lista.");
                return;
            }

            var respuesta = MessageBox.Show($"La marca {seleccionada.Nombre} será eliminada. ¿Desea continuar?",
                                            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                using var context = new DataContext();
                var m = context.Marcas.FirstOrDefault(x => x.Id == seleccionada.Id);
                if (m != null)
                {
                    int usados = context.Productos.Count(p => p.Marca == m.Nombre);
                    if (usados > 0)
                    {
                        MessageBox.Show($"No se puede eliminar la marca {m.Nombre}: {usados} producto(s) la usan.\n" +
                                        "Puede desmarcar \"Activo\" para desactivarla.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    context.Marcas.Remove(m);
                    context.SaveChanges();
                }

                CargarDesdeSql();
                LimpiarCampos();
                MessageBox.Show("Marca eliminada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureBox3_Click(object? sender, EventArgs e)
        {
            var seleccionada = listBox1.SelectedItem as MarcaClass;
            if (seleccionada == null)
            {
                MessageBox.Show("Seleccione una marca de la lista.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            try
            {
                string nombre = textBox1.Text.Trim();
                string descripcion = textBox2.Text.Trim();

                using var context = new DataContext();
                var m = context.Marcas.FirstOrDefault(x => x.Id == seleccionada.Id);
                if (m == null)
                {
                    MessageBox.Show("La marca no existe.");
                    return;
                }
                if (context.Marcas.Any(x => x.Nombre == nombre && x.Id != m.Id))
                {
                    MessageBox.Show("Ya existe otra marca con ese nombre.");
                    return;
                }

                string anterior = m.Nombre;
                if (anterior != nombre)
                {
                    foreach (var prod in context.Productos.Where(p => p.Marca == anterior))
                        prod.Marca = nombre;
                }

                m.Nombre = nombre;
                m.Descripcion = descripcion;
                m.Activo = checkBox1.Checked;
                context.SaveChanges();

                CargarDesdeSql();
                LimpiarCampos();
                MessageBox.Show("Marca modificada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}