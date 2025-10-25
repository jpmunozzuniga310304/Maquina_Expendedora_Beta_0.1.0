using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maquinaExpendedora_Ejercicio
{
    public partial class Form1 : Form
    {
        Operaciones op = new Operaciones(); // instancia de la clase operaciones
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Image imagen1 = Image.FromFile(@"Imagenes\galletas_de_mantequilla_con_chocolate_55286_orig.jpg");
            bproducto1.Image = imagen1;
            bproducto1.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen2 = Image.FromFile(@"Imagenes\Imagen2.jpg");
            bproducto2.Image = imagen2;
            bproducto2.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen3 = Image.FromFile(@"Imagenes\Imagen3.jpg");
            bproducto3.Image = imagen3;
            bproducto3.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen4 = Image.FromFile(@"Imagenes\Imagen4.png");
            bproducto4.Image = imagen4;
            bproducto4.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen5 = Image.FromFile(@"Imagenes\Imagen5.jpg");
            bproducto5.Image = imagen5;
            bproducto5.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen6 = Image.FromFile(@"Imagenes\Imagen6.jpg");
            bproducto6.Image = imagen6;
            bproducto6.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen7 = Image.FromFile(@"Imagenes\Imagen7.jpg");
            bproducto7.Image = imagen7;
            bproducto7.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen8 = Image.FromFile(@"Imagenes\Imagen8.jpg");
            bproducto8.Image = imagen8;
            bproducto8.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen9 = Image.FromFile(@"Imagenes\Imagen9.jpg");
            bproducto9.Image = imagen9;
            bproducto9.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen10 = Image.FromFile(@"Imagenes\Imagen11.jpg");
            bproducto10.Image = imagen10;
            bproducto10.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen11 = Image.FromFile(@"Imagenes\Imagen12.jpg");
            bproducto11.Image = imagen11;
            bproducto11.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen12 = Image.FromFile(@"Imagenes\Imagen13.jpg");
            bproducto12.Image = imagen12;
            bproducto12.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen13 = Image.FromFile(@"Imagenes\Imagen14.jpg");
            bproducto13.Image = imagen13;
            bproducto13.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen14 = Image.FromFile(@"Imagenes\Imagen15.jpg");
            bproducto14.Image = imagen14;
            bproducto14.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen15 = Image.FromFile(@"Imagenes\Imagen17.jpg");
            bproducto15.Image = imagen15;
            bproducto15.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen16 = Image.FromFile(@"Imagenes\Imagen16.jpg");
            bproducto16.Image = imagen16;
            bproducto16.BackgroundImageLayout = ImageLayout.Stretch;

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bproducto1_Click(object sender, EventArgs e)
        {
        }

        private void button5_Click(object sender, EventArgs e)
        {
        }

        private void bproducto2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = Operaciones.comprarProducto(Tcodigo.Text, Tmonto.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Operaciones.Reporte());
        }

        private void ingresarProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Administracion admin = new Administracion(); // instancia de la ventana administracion
            admin.ShowDialog();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void bproducto3_Click(object sender, EventArgs e)
        {

        }

        private void bproducto4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }
    }
}
