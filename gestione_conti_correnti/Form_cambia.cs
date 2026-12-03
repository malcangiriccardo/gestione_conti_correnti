using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestione_conti_correnti
{
    public partial class Form_cambia : Form
    {
        public Form_cambia()
        {
            InitializeComponent();
        }

        bool cambia, nome, numero, saldo;

        private void btn_nome_Click(object sender, EventArgs e)
        {
            int conto = -1;
            string nome_conto = txt_nome_conto.Text;
            for (int i = 0; i < 7; i++)
            {
                if (nome_conto == Convert.ToString(Dati_condivisi.nomi[i].nome) + " " + Convert.ToString(Dati_condivisi.nomi[i].cognome))
                {
                    conto = i;
                }
            }
            if (conto != -1)
            {
                lbl_nome.Text = Dati_condivisi.numero[conto] + ", " + Dati_condivisi.saldo[conto];
            }
            else
            {
                lbl_nome.Text = "Nessun conto corrisponde a questo nome";
            }
        }

        private void txt_nome_conto_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_nome_conto.Text))
            {
                btn_nome.Enabled = false;
            }
            else
            {
                btn_nome.Enabled = true;
            }
        }

        private void btn_indietro_Click(object sender, EventArgs e)
        {
            DialogResult risposta = MessageBox.Show("Sei sicuro di voler tornare al menu principale?", "Indietro", MessageBoxButtons.OKCancel,  MessageBoxIcon.Question);

            if (risposta == DialogResult.OK)
            {
                this.Close(); 
            }
        }
    }
}
