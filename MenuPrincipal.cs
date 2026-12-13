namespace AppFinal
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }
        private void MostrarControl(UserControl control)
        {
            this.Controls.Clear();

            control.Dock = DockStyle.Fill; 
            if(control is MenuProduct c)
            {
                c.VolverAlInicio += Llamado;
            }
            if (control is MarcaPrincipal b)
            {
                b.VolverAlInicio += Llamado;
            }
            this.Controls.Add(control);
        }

        private void btnMarca_Click(object sender, EventArgs e)
        {
            MostrarControl(new MarcaPrincipal());
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            MostrarControl(new MenuProduct());
        }
        private void Cleaned()
        {
            this.Controls.Clear();
            InitializeComponent();

        }
        private void Llamado(object sender, EventArgs A)
        {
            Cleaned();
        }
    }
}
