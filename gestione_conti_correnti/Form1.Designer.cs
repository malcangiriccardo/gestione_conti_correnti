namespace gestione_conti_correnti
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbx_nome = new System.Windows.Forms.ListBox();
            this.lbx_numero = new System.Windows.Forms.ListBox();
            this.lbx_saldo = new System.Windows.Forms.ListBox();
            this.btn_numero = new System.Windows.Forms.Button();
            this.btn_nome = new System.Windows.Forms.Button();
            this.btn_conto_rosso = new System.Windows.Forms.Button();
            this.btn_saldo_massimo = new System.Windows.Forms.Button();
            this.btn_media = new System.Windows.Forms.Button();
            this.btn_saldo_crescente = new System.Windows.Forms.Button();
            this.txt_numero = new System.Windows.Forms.TextBox();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.grb_numero = new System.Windows.Forms.GroupBox();
            this.lbl_numero = new System.Windows.Forms.Label();
            this.grb_nome = new System.Windows.Forms.GroupBox();
            this.lbl_nome = new System.Windows.Forms.Label();
            this.grb_conto_rosso = new System.Windows.Forms.GroupBox();
            this.lbl_conto_rosso = new System.Windows.Forms.Label();
            this.grb_saldo_massimo = new System.Windows.Forms.GroupBox();
            this.lbl_saldo_massimo = new System.Windows.Forms.Label();
            this.grb_media = new System.Windows.Forms.GroupBox();
            this.lbl_media = new System.Windows.Forms.Label();
            this.grb_saldo_crescente = new System.Windows.Forms.GroupBox();
            this.lbl_saldo_crescente = new System.Windows.Forms.Label();
            this.grb_numero.SuspendLayout();
            this.grb_nome.SuspendLayout();
            this.grb_conto_rosso.SuspendLayout();
            this.grb_saldo_massimo.SuspendLayout();
            this.grb_media.SuspendLayout();
            this.grb_saldo_crescente.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbx_nome
            // 
            this.lbx_nome.FormattingEnabled = true;
            this.lbx_nome.ItemHeight = 16;
            this.lbx_nome.Location = new System.Drawing.Point(195, 85);
            this.lbx_nome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbx_nome.Name = "lbx_nome";
            this.lbx_nome.Size = new System.Drawing.Size(159, 132);
            this.lbx_nome.TabIndex = 0;
            // 
            // lbx_numero
            // 
            this.lbx_numero.FormattingEnabled = true;
            this.lbx_numero.ItemHeight = 16;
            this.lbx_numero.Location = new System.Drawing.Point(451, 85);
            this.lbx_numero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbx_numero.Name = "lbx_numero";
            this.lbx_numero.Size = new System.Drawing.Size(159, 132);
            this.lbx_numero.TabIndex = 1;
            // 
            // lbx_saldo
            // 
            this.lbx_saldo.FormattingEnabled = true;
            this.lbx_saldo.ItemHeight = 16;
            this.lbx_saldo.Location = new System.Drawing.Point(707, 85);
            this.lbx_saldo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbx_saldo.Name = "lbx_saldo";
            this.lbx_saldo.Size = new System.Drawing.Size(159, 132);
            this.lbx_saldo.TabIndex = 2;
            // 
            // btn_numero
            // 
            this.btn_numero.Enabled = false;
            this.btn_numero.Location = new System.Drawing.Point(72, 300);
            this.btn_numero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_numero.Name = "btn_numero";
            this.btn_numero.Size = new System.Drawing.Size(100, 79);
            this.btn_numero.TabIndex = 3;
            this.btn_numero.Text = "Trova con numero di conto";
            this.btn_numero.UseVisualStyleBackColor = true;
            this.btn_numero.Click += new System.EventHandler(this.btn_numero_Click);
            // 
            // btn_nome
            // 
            this.btn_nome.Enabled = false;
            this.btn_nome.Location = new System.Drawing.Point(225, 300);
            this.btn_nome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_nome.Name = "btn_nome";
            this.btn_nome.Size = new System.Drawing.Size(100, 79);
            this.btn_nome.TabIndex = 4;
            this.btn_nome.Text = "Trova con nome del conto";
            this.btn_nome.UseVisualStyleBackColor = true;
            this.btn_nome.Click += new System.EventHandler(this.btn_nome_Click);
            // 
            // btn_conto_rosso
            // 
            this.btn_conto_rosso.Location = new System.Drawing.Point(379, 300);
            this.btn_conto_rosso.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_conto_rosso.Name = "btn_conto_rosso";
            this.btn_conto_rosso.Size = new System.Drawing.Size(100, 79);
            this.btn_conto_rosso.TabIndex = 5;
            this.btn_conto_rosso.Text = "Trova conti in rosso";
            this.btn_conto_rosso.UseVisualStyleBackColor = true;
            this.btn_conto_rosso.Click += new System.EventHandler(this.btn_conto_rosso_Click);
            // 
            // btn_saldo_massimo
            // 
            this.btn_saldo_massimo.Location = new System.Drawing.Point(532, 300);
            this.btn_saldo_massimo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_saldo_massimo.Name = "btn_saldo_massimo";
            this.btn_saldo_massimo.Size = new System.Drawing.Size(100, 79);
            this.btn_saldo_massimo.TabIndex = 6;
            this.btn_saldo_massimo.Text = "Trova conto con il saldo massimo";
            this.btn_saldo_massimo.UseVisualStyleBackColor = true;
            this.btn_saldo_massimo.Click += new System.EventHandler(this.btn_saldo_massimo_Click);
            // 
            // btn_media
            // 
            this.btn_media.Location = new System.Drawing.Point(685, 300);
            this.btn_media.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_media.Name = "btn_media";
            this.btn_media.Size = new System.Drawing.Size(100, 79);
            this.btn_media.TabIndex = 7;
            this.btn_media.Text = "Calcola la media dei saldi";
            this.btn_media.UseVisualStyleBackColor = true;
            this.btn_media.Click += new System.EventHandler(this.btn_media_Click);
            // 
            // btn_saldo_crescente
            // 
            this.btn_saldo_crescente.Location = new System.Drawing.Point(839, 300);
            this.btn_saldo_crescente.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_saldo_crescente.Name = "btn_saldo_crescente";
            this.btn_saldo_crescente.Size = new System.Drawing.Size(100, 79);
            this.btn_saldo_crescente.TabIndex = 8;
            this.btn_saldo_crescente.Text = "Visualizza saldi in ordine crescente";
            this.btn_saldo_crescente.UseVisualStyleBackColor = true;
            this.btn_saldo_crescente.Click += new System.EventHandler(this.btn_saldo_crescente_Click);
            // 
            // txt_numero
            // 
            this.txt_numero.Location = new System.Drawing.Point(56, 263);
            this.txt_numero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(132, 22);
            this.txt_numero.TabIndex = 9;
            this.txt_numero.TextChanged += new System.EventHandler(this.txt_numero_TextChanged);
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(209, 263);
            this.txt_nome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(132, 22);
            this.txt_nome.TabIndex = 10;
            this.txt_nome.TextChanged += new System.EventHandler(this.txt_nome_TextChanged);
            // 
            // grb_numero
            // 
            this.grb_numero.Controls.Add(this.lbl_numero);
            this.grb_numero.Location = new System.Drawing.Point(178, 387);
            this.grb_numero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_numero.Name = "grb_numero";
            this.grb_numero.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_numero.Size = new System.Drawing.Size(652, 136);
            this.grb_numero.TabIndex = 15;
            this.grb_numero.TabStop = false;
            this.grb_numero.Visible = false;
            // 
            // lbl_numero
            // 
            this.lbl_numero.AutoSize = true;
            this.lbl_numero.Location = new System.Drawing.Point(12, 49);
            this.lbl_numero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_numero.Name = "lbl_numero";
            this.lbl_numero.Size = new System.Drawing.Size(102, 32);
            this.lbl_numero.TabIndex = 0;
            this.lbl_numero.Text = "Groupbox \r\nnumero di conto";
            // 
            // grb_nome
            // 
            this.grb_nome.Controls.Add(this.lbl_nome);
            this.grb_nome.Location = new System.Drawing.Point(173, 400);
            this.grb_nome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_nome.Name = "grb_nome";
            this.grb_nome.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_nome.Size = new System.Drawing.Size(661, 123);
            this.grb_nome.TabIndex = 16;
            this.grb_nome.TabStop = false;
            this.grb_nome.Visible = false;
            // 
            // lbl_nome
            // 
            this.lbl_nome.AutoSize = true;
            this.lbl_nome.Location = new System.Drawing.Point(17, 49);
            this.lbl_nome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_nome.Name = "lbl_nome";
            this.lbl_nome.Size = new System.Drawing.Size(99, 32);
            this.lbl_nome.TabIndex = 0;
            this.lbl_nome.Text = "groupbox \r\nnome del conto";
            // 
            // grb_conto_rosso
            // 
            this.grb_conto_rosso.Controls.Add(this.lbl_conto_rosso);
            this.grb_conto_rosso.Location = new System.Drawing.Point(183, 400);
            this.grb_conto_rosso.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_conto_rosso.Name = "grb_conto_rosso";
            this.grb_conto_rosso.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_conto_rosso.Size = new System.Drawing.Size(644, 123);
            this.grb_conto_rosso.TabIndex = 17;
            this.grb_conto_rosso.TabStop = false;
            this.grb_conto_rosso.Visible = false;
            // 
            // lbl_conto_rosso
            // 
            this.lbl_conto_rosso.AutoSize = true;
            this.lbl_conto_rosso.Location = new System.Drawing.Point(8, 49);
            this.lbl_conto_rosso.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_conto_rosso.Name = "lbl_conto_rosso";
            this.lbl_conto_rosso.Size = new System.Drawing.Size(67, 32);
            this.lbl_conto_rosso.TabIndex = 0;
            this.lbl_conto_rosso.Text = "groupbox \r\nconti rossi";
            // 
            // grb_saldo_massimo
            // 
            this.grb_saldo_massimo.Controls.Add(this.lbl_saldo_massimo);
            this.grb_saldo_massimo.Location = new System.Drawing.Point(173, 400);
            this.grb_saldo_massimo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_saldo_massimo.Name = "grb_saldo_massimo";
            this.grb_saldo_massimo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_saldo_massimo.Size = new System.Drawing.Size(661, 123);
            this.grb_saldo_massimo.TabIndex = 18;
            this.grb_saldo_massimo.TabStop = false;
            this.grb_saldo_massimo.Visible = false;
            // 
            // lbl_saldo_massimo
            // 
            this.lbl_saldo_massimo.AutoSize = true;
            this.lbl_saldo_massimo.Location = new System.Drawing.Point(17, 49);
            this.lbl_saldo_massimo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_saldo_massimo.Name = "lbl_saldo_massimo";
            this.lbl_saldo_massimo.Size = new System.Drawing.Size(102, 32);
            this.lbl_saldo_massimo.TabIndex = 0;
            this.lbl_saldo_massimo.Text = "groupbox\r\n saldo massimo";
            // 
            // grb_media
            // 
            this.grb_media.Controls.Add(this.lbl_media);
            this.grb_media.Location = new System.Drawing.Point(176, 400);
            this.grb_media.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_media.Name = "grb_media";
            this.grb_media.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_media.Size = new System.Drawing.Size(656, 123);
            this.grb_media.TabIndex = 19;
            this.grb_media.TabStop = false;
            this.grb_media.Visible = false;
            // 
            // lbl_media
            // 
            this.lbl_media.AutoSize = true;
            this.lbl_media.Location = new System.Drawing.Point(15, 49);
            this.lbl_media.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_media.Name = "lbl_media";
            this.lbl_media.Size = new System.Drawing.Size(76, 32);
            this.lbl_media.TabIndex = 0;
            this.lbl_media.Text = "groupbox \r\nmedia conti";
            // 
            // grb_saldo_crescente
            // 
            this.grb_saldo_crescente.Controls.Add(this.lbl_saldo_crescente);
            this.grb_saldo_crescente.Location = new System.Drawing.Point(179, 400);
            this.grb_saldo_crescente.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_saldo_crescente.Name = "grb_saldo_crescente";
            this.grb_saldo_crescente.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb_saldo_crescente.Size = new System.Drawing.Size(651, 123);
            this.grb_saldo_crescente.TabIndex = 20;
            this.grb_saldo_crescente.TabStop = false;
            this.grb_saldo_crescente.Visible = false;
            // 
            // lbl_saldo_crescente
            // 
            this.lbl_saldo_crescente.AutoSize = true;
            this.lbl_saldo_crescente.Location = new System.Drawing.Point(8, 6);
            this.lbl_saldo_crescente.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_saldo_crescente.Name = "lbl_saldo_crescente";
            this.lbl_saldo_crescente.Size = new System.Drawing.Size(86, 32);
            this.lbl_saldo_crescente.TabIndex = 0;
            this.lbl_saldo_crescente.Text = "groupbox \r\nsaldi cresenti";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.txt_numero);
            this.Controls.Add(this.btn_saldo_crescente);
            this.Controls.Add(this.btn_media);
            this.Controls.Add(this.btn_saldo_massimo);
            this.Controls.Add(this.btn_conto_rosso);
            this.Controls.Add(this.btn_nome);
            this.Controls.Add(this.btn_numero);
            this.Controls.Add(this.lbx_saldo);
            this.Controls.Add(this.lbx_numero);
            this.Controls.Add(this.lbx_nome);
            this.Controls.Add(this.grb_saldo_crescente);
            this.Controls.Add(this.grb_media);
            this.Controls.Add(this.grb_saldo_massimo);
            this.Controls.Add(this.grb_nome);
            this.Controls.Add(this.grb_conto_rosso);
            this.Controls.Add(this.grb_numero);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grb_numero.ResumeLayout(false);
            this.grb_numero.PerformLayout();
            this.grb_nome.ResumeLayout(false);
            this.grb_nome.PerformLayout();
            this.grb_conto_rosso.ResumeLayout(false);
            this.grb_conto_rosso.PerformLayout();
            this.grb_saldo_massimo.ResumeLayout(false);
            this.grb_saldo_massimo.PerformLayout();
            this.grb_media.ResumeLayout(false);
            this.grb_media.PerformLayout();
            this.grb_saldo_crescente.ResumeLayout(false);
            this.grb_saldo_crescente.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbx_nome;
        private System.Windows.Forms.ListBox lbx_numero;
        private System.Windows.Forms.ListBox lbx_saldo;
        private System.Windows.Forms.Button btn_numero;
        private System.Windows.Forms.Button btn_nome;
        private System.Windows.Forms.Button btn_conto_rosso;
        private System.Windows.Forms.Button btn_saldo_massimo;
        private System.Windows.Forms.Button btn_media;
        private System.Windows.Forms.Button btn_saldo_crescente;
        private System.Windows.Forms.TextBox txt_numero;
        private System.Windows.Forms.TextBox txt_nome;
        private System.Windows.Forms.GroupBox grb_numero;
        private System.Windows.Forms.GroupBox grb_nome;
        private System.Windows.Forms.GroupBox grb_conto_rosso;
        private System.Windows.Forms.GroupBox grb_saldo_massimo;
        private System.Windows.Forms.GroupBox grb_media;
        private System.Windows.Forms.GroupBox grb_saldo_crescente;
        private System.Windows.Forms.Label lbl_numero;
        private System.Windows.Forms.Label lbl_nome;
        private System.Windows.Forms.Label lbl_conto_rosso;
        private System.Windows.Forms.Label lbl_saldo_massimo;
        private System.Windows.Forms.Label lbl_media;
        private System.Windows.Forms.Label lbl_saldo_crescente;
    }
}

