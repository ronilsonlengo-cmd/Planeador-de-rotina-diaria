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
    public partial class Form1 : Form
    {// 1-  Dados e armazenamento -> Ivandro
        // Lista estática que atua como armazenamento em memória das tarefas.
        // Esta lista representa a camada de dados simples do aplicativo é o nosso banco de dados 
        public static List<string> Tasks = new List<string>(); 

        public Form1()
        {
            InitializeComponent();
            // Logica -> 2   Marinela
            // Configura a ListBox para seleção única (evita edição direta).
            listT.SelectionMode = SelectionMode.One;
            listT.Enabled = true;
            listT.AllowDrop = false;
            // 2- Dados e armazenamento -> Ivandro
            // Sincroniza as tarefas atualmente em memória.
            RefreshTaskList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void bxb1_Click(object sender, EventArgs e)
        {
            
        using (var form = new FORMADI())
        
            {   // Logica ->  3- Marinela 
                // Funcao do botao adicionar 
                if (form.ShowDialog() == DialogResult.OK)
                {
                   
                    Tasks.Add(form.tarefaTexto);
                    RefreshTaskList();
                }
            }
            




        }

        private void listT_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // botão Remover Tarefa.  4- -> Marinela
        // funcao responsavel pelo evento dp botao remover
        private void bxbRemover_Click(object sender, EventArgs e)
        {
            if (listT.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma tarefa para remover.", "Nenhuma seleção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resultado = MessageBox.Show($"eliminar tarefa?\n\n{listT.SelectedItem}", "Confirmar remoção", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {    // Dados e armazenamento -> Ivandro
                 // 3- Remove do armazenamento (camada de dados) 
                Tasks.Remove(listT.SelectedItem.ToString());
                RefreshTaskList();

            }
        }
         // 4- Dados e armazenamento -> Ivandro
        // Função de sincronização entre dados e UI
         
        private void RefreshTaskList()
        {
            listT.Items.Clear();
            foreach (var t in Tasks)
                listT.Items.Add(t);
            if (lblCount != null)
                lblCount.Text = $"Tarefas: {Tasks.Count}";
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCount_Click(object sender, EventArgs e)
        {

        }
    }
}
