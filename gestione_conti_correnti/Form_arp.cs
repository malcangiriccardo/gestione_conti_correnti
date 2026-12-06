using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestione_conti_correnti
{
    
    public partial class Form_arp : Form
    {


        
       
        
        

        string nome_conto, numero_conto;
        int saldo_conto, conto = -1;

        public Form_arp()
        {

            

            InitializeComponent();

            for (int i = 0; i < 7; i++)
            {
                lbx_nome.Items.Add(Dati_condivisi.nomi[i].nome + " " + Dati_condivisi.nomi[i].cognome);
            }
            
            lbx_numero.Items.AddRange(Dati_condivisi.numero);
       
            foreach (int j in Dati_condivisi.saldo)
            {
                lbx_saldo.Items.Add(j);
            }

        }
        private void txt_numero_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_numero.Text))
            {
                btn_numero.Enabled = false;
            }
            else
            {
                btn_numero.Enabled = true;
            }
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_nome.Text))
            {
                btn_nome.Enabled = false;
            }
            else
            {
                btn_nome.Enabled = true;
            }
        }

        private void btn_numero_Click(object sender, EventArgs e)
        {
            conto = -1;
            numero_conto = txt_numero.Text;
            for (int i = 0; i < 7; i++)
            {
                if (numero_conto == Dati_condivisi.numero[i])
                {
                    conto = i;
                }
            }
            if (conto != -1)
            {
                lbl_numero.Text = Dati_condivisi.nomi[conto].nome + " " + Dati_condivisi.nomi[conto].cognome + ", " + Dati_condivisi.saldo[conto];
            }
            else
            {
                lbl_numero.Text = "Il numero di conto non esiste";
            }

            grb_numero.Visible = true;
            grb_nome.Visible = false;
            grb_conto_rosso.Visible = false;
            grb_saldo_massimo.Visible = false;
            grb_media.Visible = false;
            grb_saldo_crescente.Visible = false;
        }

        private void btn_nome_Click(object sender, EventArgs e)
        {
            conto = -1;
            nome_conto = txt_nome.Text;
            for (int i = 0; i < 7; i++)
            {
                if (nome_conto ==  Convert.ToString(Dati_condivisi.nomi[i].nome) + " " + Convert.ToString(Dati_condivisi.nomi[i].cognome ))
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
            grb_numero.Visible = false;
            grb_nome.Visible = true;
            grb_conto_rosso.Visible = false;
            grb_saldo_massimo.Visible = false;
            grb_media.Visible = false;
            grb_saldo_crescente.Visible = false;
        }

        private void btn_conto_rosso_Click(object sender, EventArgs e)
        {
            string conti_rossi = "";
            for (int i = 0; i < 7; i++)
            {
                if (Dati_condivisi.saldo[i] < 0)
                {
                    conti_rossi += Dati_condivisi.nomi[i].nome + " " + Dati_condivisi.nomi[i].cognome + ", " + Dati_condivisi.numero[i] + ", " + Dati_condivisi.saldo[i] + "\n";
                }
            }

            if(conti_rossi.Length > 0)
            {
                lbl_conto_rosso.Text = conti_rossi;
            }
            else
            {
                lbl_conto_rosso.Text = "Nessun conto è in negativo";
            }

            grb_numero.Visible = false;
            grb_nome.Visible = false;
            grb_conto_rosso.Visible = true;
            grb_saldo_massimo.Visible = false;
            grb_media.Visible = false;
            grb_saldo_crescente.Visible = false;
        }

        private void btn_saldo_massimo_Click(object sender, EventArgs e)
        {
            int saldo_max = 0;
            string conto_max = "";
            for (int i = 0; i < 7; i++)
            {
                if (i == 0)
                {
                    saldo_max = Dati_condivisi.saldo[i];
                    conto_max = Dati_condivisi.nomi[i].nome + " " + Dati_condivisi.nomi[i].cognome + ", " + Dati_condivisi.numero[i] + ", " + Dati_condivisi.saldo[i];
                }
                else if (saldo_max < Dati_condivisi.saldo[i])
                {
                    saldo_max = Dati_condivisi.saldo[i];
                    conto_max = Dati_condivisi.nomi[i].nome + " " + Dati_condivisi.nomi[i].cognome + ", " + Dati_condivisi.numero[i] + ", " + Dati_condivisi.saldo[i];
                }
            }
            lbl_saldo_massimo.Text = conto_max;
            grb_numero.Visible = false;
            grb_nome.Visible = false;
            grb_conto_rosso.Visible = false;
            grb_saldo_massimo.Visible = true;
            grb_media.Visible = false;
            grb_saldo_crescente.Visible = false;
        }

        private void btn_cambia_Click(object sender, EventArgs e)
        {
            Form_cambia f2 = new Form_cambia();

            f2.ShowDialog();  
        }

        private void btn_aggiorna_Click(object sender, EventArgs e)
        {
            lbx_nome.Items.Clear();

            for (int i = 0; i < 7; i++)
            {
                lbx_nome.Items.Add(Dati_condivisi.nomi[i].nome + " " + Dati_condivisi.nomi[i].cognome);
            }

            lbx_numero.Items.Clear();

            lbx_numero.Items.AddRange(Dati_condivisi.numero);

            lbx_saldo.Items.Clear();

            foreach (int j in Dati_condivisi.saldo)
            {
                lbx_saldo.Items.Add(j);
            }
        }

        private void btn_media_Click(object sender, EventArgs e)
        {
            
            float media, somma = 0;
            for (int i = 0; i < 7; i++)
            {
                somma += Dati_condivisi.saldo[i];
            }

            media = somma / 7;

            lbl_media.Text = "La media dei saldi è " + Convert.ToString(media);

            grb_numero.Visible = false;
            grb_nome.Visible = false;
            grb_conto_rosso.Visible = false;
            grb_saldo_massimo.Visible = false;
            grb_media.Visible = true;
            grb_saldo_crescente.Visible = false;
        }

        private void btn_saldo_crescente_Click(object sender, EventArgs e)
        {
            string ordine_cresciente = "";
            bool[] usati = new bool[] {false, false , false , false , false , false , false};
            int min = 0, saldo_min = 0, saldo_max = 0;

            for (int g = 0; g < 7; g++)
            {
                if (g == 0)
                {
                    saldo_max = Dati_condivisi.saldo[0];
                }
                else if (Dati_condivisi.saldo[g] > saldo_max)
                {
                    saldo_max = Dati_condivisi.saldo[g];
                }
            }
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    
                    if (Dati_condivisi.saldo[j] < saldo_min && usati[j]==false)
                    {
                        min = j;
                        saldo_min = Dati_condivisi.saldo[j];
                    }
                }

                
                usati[min] = true;
                ordine_cresciente += Dati_condivisi.nomi[min].cognome + ", " + Dati_condivisi.numero[min] + ", " + Dati_condivisi.saldo[min] + "\n";
                lbl_saldo_crescente.Text = ordine_cresciente;
                saldo_min = saldo_max + 1;
            }
            
            grb_numero.Visible = false;
            grb_nome.Visible = false;
            grb_conto_rosso.Visible = false;
            grb_saldo_massimo.Visible = false;
            grb_media.Visible = false;
            grb_saldo_crescente.Visible = true;
        }
    }
}
