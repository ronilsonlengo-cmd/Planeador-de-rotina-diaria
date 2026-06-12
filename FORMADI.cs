using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Planeador_de_rotina
{                                       // logica -> Marinela
    public partial class FORMADI : Form //  esse Formulário é responsavel pela Adição de Tarefas
    {
         
        public string tarefaTexto;

        public FORMADI()
        {
            InitializeComponent();
        }

        private void FORMADI_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {//logica -> Marinela
            // Botão de Voltar.
            // responsavel pelo botao remover
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        // logica  5 - -> Marinela
        //  botão Salvar
        private void bxbS_Click(object sender, EventArgs e)
        {//logica 6- -> Marinela
         // Essa funcao realiza validacao (nome obrigatorio, horario valido)
         // se estiver tudo correto , configura "tarefaTexto" e fecha o dialogo com OK
            if (string.IsNullOrWhiteSpace(txtN.Text))
            {
                MessageBox.Show("Escreve o nome da tarefa", "Campo vazio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // logica 7- -> Marinela
            // hora de fim deve ser posterior à hora de início
            if (dtfim.Value <= dtinicio.Value)
            {
                MessageBox.Show("Hora de fim deve ser depois da hora de inicio!", "Horário inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            } // logica 8- -> Marinela
              // Essa funcao é responsavel por:
              // Validação: nome duplicado verifica na lista central do Form1
            if (Form1.Tasks.Any(t => t.Contains(txtN.Text)))
            {
                MessageBox.Show("Já existe uma tarefa com esse nome", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // logica 9 - -> Marinela
            // Se passou nas validações constrói a string da tarefa e fecha com OK
            tarefaTexto = txtN.Text + " - " + dtinicio.Text + " as " + dtfim.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtN_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
