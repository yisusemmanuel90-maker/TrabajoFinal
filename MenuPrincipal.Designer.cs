namespace AppFinal
{
    partial class MenuPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnMarca = new PictureBox();
            btnProduct = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnMarca).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnProduct).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.bienvenido_usuario;
            pictureBox1.Location = new Point(233, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(359, 29);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.seleccione_una_opcion;
            pictureBox2.Location = new Point(176, 80);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(481, 77);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // btnMarca
            // 
            btnMarca.Image = Properties.Resources.btn_marca;
            btnMarca.Location = new Point(318, 197);
            btnMarca.Name = "btnMarca";
            btnMarca.Size = new Size(199, 71);
            btnMarca.SizeMode = PictureBoxSizeMode.StretchImage;
            btnMarca.TabIndex = 2;
            btnMarca.TabStop = false;
            btnMarca.Click += btnMarca_Click;
            // 
            // btnProduct
            // 
            btnProduct.Image = Properties.Resources.btn_producto;
            btnProduct.Location = new Point(318, 287);
            btnProduct.Name = "btnProduct";
            btnProduct.Size = new Size(199, 72);
            btnProduct.SizeMode = PictureBoxSizeMode.StretchImage;
            btnProduct.TabIndex = 3;
            btnProduct.TabStop = false;
            btnProduct.Click += btnProduct_Click;
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnProduct);
            Controls.Add(btnMarca);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "MenuPrincipal";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnMarca).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnProduct).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox btnMarca;
        private PictureBox btnProduct;
    }
}
