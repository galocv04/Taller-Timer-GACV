using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tallerTimer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int restante = 10;
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // Valida que en txtSegundos haya un número entero mayor a 0
            if (int.TryParse(txtSegundos.Text, out int segundos) && segundos > 0)
            {
                restante = segundos;
                lblTiempo.Text = restante.ToString();
                lblTiempo.ForeColor = Color.Green; // Vuelve al color normal
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Ingresa un número entero mayor a 0.");
            }
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            restante--;
            lblTiempo.Text = restante.ToString();

            if (restante == 0)
            {
                timer1.Stop();
                MessageBox.Show("¡Tiempo");
            }

            if(restante <= 3)
            {
                lblTiempo.ForeColor = Color.Red;
            }
        }

        private void lblTiempo_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            restante = 10;
            txtSegundos.Text = "10";
            lblTiempo.Text = restante.ToString();
            lblTiempo.ForeColor = Color.Green;
        }

        }
}
