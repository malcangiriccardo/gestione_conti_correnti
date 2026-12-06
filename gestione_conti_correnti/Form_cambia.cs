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

        int conto = -1;
        bool nome, cognome, numero, saldo, numero_cifra = true, saldo_cifra = true;

        private void btn_conferma_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_numero_conto.Text))
            {
                for (int i = 0; i < txt_numero_conto.Text.Length; i++)
                {
                    if (!char.IsDigit(txt_numero_conto.Text[i]) || txt_numero_conto.TextLength != 5)
                    {
                        numero_cifra = false;
                    }
                }
            }

            if (!string.IsNullOrEmpty(txt_saldo.Text))
            {
                for (int i = 0; i < txt_saldo.Text.Length; i++)
                {
                    if (!char.IsDigit(txt_saldo.Text[i]))
                    {
                        saldo_cifra = false;
                    }
                }
            }


            if (nome && cognome && numero && saldo && conto != -1 && numero_cifra && saldo_cifra)
            {
                
                Dati_condivisi.nomi[conto].nome = txt_nome.Text;
                Dati_condivisi.nomi[conto].cognome = txt_cognome.Text;
                Dati_condivisi.numero[conto] = txt_numero_conto.Text;
                Dati_condivisi.saldo[conto] = Convert.ToInt32(txt_saldo.Text);
            }
            else
            {
                MessageBox.Show("Qualquadra non cosa","Errore",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_nome.Text))
            {
                nome = false;
            }
            else
            {
                nome = true;
            }
        }

        private void txt_numero_conto_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_numero_conto.Text))
            {
                numero = false;
            }
            else
            {
                numero = true;
            }
        }

        private void txt_saldo_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_saldo.Text))
            {
                saldo = false;
            }
            else
            {
                saldo = true;
            }
        }

        private void btn_nome_Click(object sender, EventArgs e)
        {
            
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
                btn_conferma.Enabled = true;
            }
            else
            {
                btn_conferma.Enabled = false;
                MessageBox.Show("Nessun conto corrisponde al nome inserito", "Conto inesistente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txt_cognome_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_nome_conto.Text))
            {
                cognome = false;
            }
            else
            {
                cognome= true;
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
            DialogResult risposta = MessageBox.Show("Sei sicuro di voler tornare al menu principale?\nLe modifiche effettuate senza aver premuto conferma non saranno salvate", "Indietro", MessageBoxButtons.OKCancel,  MessageBoxIcon.Question);

            if (risposta == DialogResult.OK)
            {
                this.Close(); 
            }
        }
    }
}
