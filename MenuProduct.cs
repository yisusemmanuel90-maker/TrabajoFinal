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
    public partial class MenuProduct : UserControl
    {
        List<ProductClass> productos = new List<ProductClass>();
        bool cargando = false;

        public event EventHandler? VolverAlInicio;

        public MenuProduct()
        {
            InitializeComponent();

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            Load += MenuProduct_Load;
            VisibleChanged += MenuProduct_VisibleChanged;
            textBox5.TextChanged += textBox5_TextChanged;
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
            productos = context.Productos.ToList();
            MostrarLista();
        }

        private void MostrarLista()
        {
            string filtro = textBox5.Text.Trim().ToLower();

            var lista = productos.Where(p => filtro == ""
                                          || p.Id.ToString() == filtro
                                          || p.Nombre.ToLower().Contains(filtro)
                                          || p.Marca.ToLower().Contains(filtro)
                                          || p.Categoria.ToLower().Contains(filtro)).ToList();

            cargando = true;
            listBox1.DataSource = null;
            listBox1.DataSource = lista;
            listBox1.SelectedIndex = -1;
            cargando = false;
        }

        private void CargarMarcas()
        {
            using var context = new DataContext();
            comboBox1.DataSource = context.Marcas.Where(m => m.Activo).Select(m => m.Nombre).ToList();
            comboBox1.SelectedIndex = -1;
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            listBox1.SelectedIndex = -1;
        }

        private void MenuProduct_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            CargarMarcas();
            CargarDesdeSql();
        }

        private void MenuProduct_VisibleChanged(object? sender, EventArgs e)
        {
            if (DesignMode || !Visible) return;

            CargarMarcas();
            CargarDesdeSql();
        }

        private void textBox5_TextChanged(object? sender, EventArgs e)
        {
            MostrarLista();
        }

        private void listBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cargando) return;

            var seleccionado = listBox1.SelectedItem as ProductClass;
            if (seleccionado == null) return;

            textBox1.Text = seleccionado.Nombre;
            comboBox1.SelectedItem = seleccionado.Marca;
            textBox3.Text = seleccionado.Categoria;
            textBox4.Text = seleccionado.Precio.ToString("0.00");
        }

        private void pictureBox1_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedItem == null
                || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }
            if (!decimal.TryParse(textBox4.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("Digite un precio válido.");
                return;
            }

            try
            {
                string marca = comboBox1.SelectedItem.ToString()!;

                using var context = new DataContext();
                if (!context.Marcas.Any(m => m.Nombre == marca))
                {
                    MessageBox.Show("La marca no existe. Regístrela primero en el menú de marcas.");
                    return;
                }

                var producto = new ProductClass(0, textBox1.Text.Trim(), marca, textBox3.Text.Trim(), precio);
                context.Productos.Add(producto);
                context.SaveChanges();

                CargarDesdeSql();
                LimpiarCampos();
                MessageBox.Show("Producto agregado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureBox2_Click(object? sender, EventArgs e)
        {
            var seleccionado = listBox1.SelectedItem as ProductClass;
            if (seleccionado == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.");
                return;
            }

            var respuesta = MessageBox.Show($"El producto {seleccionado.Nombre} será eliminado. ¿Desea continuar?",
                                            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                using var context = new DataContext();
                var p = context.Productos.FirstOrDefault(x => x.Id == seleccionado.Id);
                if (p != null)
                {
                    context.Productos.Remove(p);
                    context.SaveChanges();
                }

                CargarDesdeSql();
                LimpiarCampos();
                MessageBox.Show("Producto eliminado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureBox3_Click(object? sender, EventArgs e)
        {
            var seleccionado = listBox1.SelectedItem as ProductClass;
            if (seleccionado == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedItem == null
                || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }
            if (!decimal.TryParse(textBox4.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("Digite un precio válido.");
                return;
            }

            try
            {
                string marca = comboBox1.SelectedItem.ToString()!;

                using var context = new DataContext();
                var p = context.Productos.FirstOrDefault(x => x.Id == seleccionado.Id);
                if (p == null)
                {
                    MessageBox.Show("El producto no existe.");
                    return;
                }
                if (!context.Marcas.Any(m => m.Nombre == marca))
                {
                    MessageBox.Show("La marca no existe. Regístrela primero en el menú de marcas.");
                    return;
                }

                p.Nombre = textBox1.Text.Trim();
                p.Marca = marca;
                p.Categoria = textBox3.Text.Trim();
                p.Precio = precio;
                context.SaveChanges();

                CargarDesdeSql();
                LimpiarCampos();
                MessageBox.Show("Producto modificado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}