using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Planeador_de_rotina
{
    public partial class splash : Form
    {
        public splash()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {   //Logica ->  Marinela
            // 1- Funcao de responsavel pelo splash Screen , tela de carregamento
            timer1.Stop();
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void splash_Load(object sender, EventArgs e)
        {

        }
    }
}
