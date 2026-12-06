namespace gestione_conti_correnti
{
    partial class Form_arp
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
            this.btn_cambia = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_aggiorna = new System.Windows.Forms.Button();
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
            this.lbx_nome.Location = new System.Drawing.Point(146, 69);
            this.lbx_nome.Name = "lbx_nome";
            this.lbx_nome.Size = new System.Drawing.Size(120, 108);
            this.lbx_nome.TabIndex = 0;
            // 
            // lbx_numero
            // 
            this.lbx_numero.FormattingEnabled = true;
            this.lbx_numero.Location = new System.Drawing.Point(338, 69);
            this.lbx_numero.Name = "lbx_numero";
            this.lbx_numero.Size = new System.Drawing.Size(120, 108);
            this.lbx_numero.TabIndex = 1;
            // 
            // lbx_saldo
            // 
            this.lbx_saldo.FormattingEnabled = true;
            this.lbx_saldo.Location = new System.Drawing.Point(530, 69);
            this.lbx_saldo.Name = "lbx_saldo";
            this.lbx_saldo.Size = new System.Drawing.Size(120, 108);
            this.lbx_saldo.TabIndex = 2;
            // 
            // btn_numero
            // 
            this.btn_numero.Enabled = false;
            this.btn_numero.Location = new System.Drawing.Point(54, 244);
            this.btn_numero.Name = "btn_numero";
            this.btn_numero.Size = new System.Drawing.Size(75, 64);
            this.btn_numero.TabIndex = 3;
            this.btn_numero.Text = "Trova con numero di conto";
            this.btn_numero.UseVisualStyleBackColor = true;
            this.btn_numero.Click += new System.EventHandler(this.btn_numero_Click);
            // 
            // btn_nome
            // 
            this.btn_nome.Enabled = false;
            this.btn_nome.Location = new System.Drawing.Point(169, 244);
            this.btn_nome.Name = "btn_nome";
            this.btn_nome.Size = new System.Drawing.Size(75, 64);
            this.btn_nome.TabIndex = 4;
            this.btn_nome.Text = "Trova con nome del conto";
            this.btn_nome.UseVisualStyleBackColor = true;
            this.btn_nome.Click += new System.EventHandler(this.btn_nome_Click);
            // 
            // btn_conto_rosso
            // 
            this.btn_conto_rosso.Location = new System.Drawing.Point(284, 244);
            this.btn_conto_rosso.Name = "btn_conto_rosso";
            this.btn_conto_rosso.Size = new System.Drawing.Size(75, 64);
            this.btn_conto_rosso.TabIndex = 5;
            this.btn_conto_rosso.Text = "Trova conti in rosso";
            this.btn_conto_rosso.UseVisualStyleBackColor = true;
            this.btn_conto_rosso.Click += new System.EventHandler(this.btn_conto_rosso_Click);
            // 
            // btn_saldo_massimo
            // 
            this.btn_saldo_massimo.Location = new System.Drawing.Point(399, 244);
            this.btn_saldo_massimo.Name = "btn_saldo_massimo";
            this.btn_saldo_massimo.Size = new System.Drawing.Size(75, 64);
            this.btn_saldo_massimo.TabIndex = 6;
            this.btn_saldo_massimo.Text = "Trova conto con il saldo massimo";
            this.btn_saldo_massimo.UseVisualStyleBackColor = true;
            this.btn_saldo_massimo.Click += new System.EventHandler(this.btn_saldo_massimo_Click);
            // 
            // btn_media
            // 
            this.btn_media.Location = new System.Drawing.Point(514, 244);
            this.btn_media.Name = "btn_media";
            this.btn_media.Size = new System.Drawing.Size(75, 64);
            this.btn_media.TabIndex = 7;
            this.btn_media.Text = "Calcola la media dei saldi";
            this.btn_media.UseVisualStyleBackColor = true;
            this.btn_media.Click += new System.EventHandler(this.btn_media_Click);
            // 
            // btn_saldo_crescente
            // 
            this.btn_saldo_crescente.Location = new System.Drawing.Point(629, 244);
            this.btn_saldo_crescente.Name = "btn_saldo_crescente";
            this.btn_saldo_crescente.Size = new System.Drawing.Size(75, 64);
            this.btn_saldo_crescente.TabIndex = 8;
            this.btn_saldo_crescente.Text = "Visualizza saldi in ordine crescente";
            this.btn_saldo_crescente.UseVisualStyleBackColor = true;
            this.btn_saldo_crescente.Click += new System.EventHandler(this.btn_saldo_crescente_Click);
            // 
            // txt_numero
            // 
            this.txt_numero.Location = new System.Drawing.Point(42, 214);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(100, 20);
            this.txt_numero.TabIndex = 9;
            this.txt_numero.TextChanged += new System.EventHandler(this.txt_numero_TextChanged);
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(157, 214);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(100, 20);
            this.txt_nome.TabIndex = 10;
            this.txt_nome.TextChanged += new System.EventHandler(this.txt_nome_TextChanged);
            // 
            // grb_numero
            // 
            this.grb_numero.Controls.Add(this.lbl_numero);
            this.grb_numero.Location = new System.Drawing.Point(134, 314);
            this.grb_numero.Name = "grb_numero";
            this.grb_numero.Size = new System.Drawing.Size(489, 110);
            this.grb_numero.TabIndex = 15;
            this.grb_numero.TabStop = false;
            this.grb_numero.Visible = false;
            // 
            // lbl_numero
            // 
            this.lbl_numero.AutoSize = true;
            this.lbl_numero.Location = new System.Drawing.Point(9, 40);
            this.lbl_numero.Name = "lbl_numero";
            this.lbl_numero.Size = new System.Drawing.Size(83, 26);
            this.lbl_numero.TabIndex = 0;
            this.lbl_numero.Text = "Groupbox \r\nnumero di conto";
            // 
            // grb_nome
            // 
            this.grb_nome.Controls.Add(this.lbl_nome);
            this.grb_nome.Location = new System.Drawing.Point(130, 325);
            this.grb_nome.Name = "grb_nome";
            this.grb_nome.Size = new System.Drawing.Size(496, 100);
            this.grb_nome.TabIndex = 16;
            this.grb_nome.TabStop = false;
            this.grb_nome.Visible = false;
            // 
            // lbl_nome
            // 
            this.lbl_nome.AutoSize = true;
            this.lbl_nome.Location = new System.Drawing.Point(13, 40);
            this.lbl_nome.Name = "lbl_nome";
            this.lbl_nome.Size = new System.Drawing.Size(80, 26);
            this.lbl_nome.TabIndex = 0;
            this.lbl_nome.Text = "groupbox \r\nnome del conto";
            // 
            // grb_conto_rosso
            // 
            this.grb_conto_rosso.Controls.Add(this.lbl_conto_rosso);
            this.grb_conto_rosso.Location = new System.Drawing.Point(137, 325);
            this.grb_conto_rosso.Name = "grb_conto_rosso";
            this.grb_conto_rosso.Size = new System.Drawing.Size(483, 100);
            this.grb_conto_rosso.TabIndex = 17;
            this.grb_conto_rosso.TabStop = false;
            this.grb_conto_rosso.Visible = false;
            // 
            // lbl_conto_rosso
            // 
            this.lbl_conto_rosso.AutoSize = true;
            this.lbl_conto_rosso.Location = new System.Drawing.Point(6, 40);
            this.lbl_conto_rosso.Name = "lbl_conto_rosso";
            this.lbl_conto_rosso.Size = new System.Drawing.Size(54, 26);
            this.lbl_conto_rosso.TabIndex = 0;
            this.lbl_conto_rosso.Text = "groupbox \r\nconti rossi";
            // 
            // grb_saldo_massimo
            // 
            this.grb_saldo_massimo.Controls.Add(this.lbl_saldo_massimo);
            this.grb_saldo_massimo.Location = new System.Drawing.Point(130, 325);
            this.grb_saldo_massimo.Name = "grb_saldo_massimo";
            this.grb_saldo_massimo.Size = new System.Drawing.Size(496, 100);
            this.grb_saldo_massimo.TabIndex = 18;
            this.grb_saldo_massimo.TabStop = false;
            this.grb_saldo_massimo.Visible = false;
            // 
            // lbl_saldo_massimo
            // 
            this.lbl_saldo_massimo.AutoSize = true;
            this.lbl_saldo_massimo.Location = new System.Drawing.Point(13, 40);
            this.lbl_saldo_massimo.Name = "lbl_saldo_massimo";
            this.lbl_saldo_massimo.Size = new System.Drawing.Size(78, 26);
            this.lbl_saldo_massimo.TabIndex = 0;
            this.lbl_saldo_massimo.Text = "groupbox\r\n saldo massimo";
            // 
            // grb_media
            // 
            this.grb_media.Controls.Add(this.lbl_media);
            this.grb_media.Location = new System.Drawing.Point(132, 325);
            this.grb_media.Name = "grb_media";
            this.grb_media.Size = new System.Drawing.Size(492, 100);
            this.grb_media.TabIndex = 19;
            this.grb_media.TabStop = false;
            this.grb_media.Visible = false;
            // 
            // lbl_media
            // 
            this.lbl_media.AutoSize = true;
            this.lbl_media.Location = new System.Drawing.Point(11, 40);
            this.lbl_media.Name = "lbl_media";
            this.lbl_media.Size = new System.Drawing.Size(61, 26);
            this.lbl_media.TabIndex = 0;
            this.lbl_media.Text = "groupbox \r\nmedia conti";
            // 
            // grb_saldo_crescente
            // 
            this.grb_saldo_crescente.Controls.Add(this.lbl_saldo_crescente);
            this.grb_saldo_crescente.Location = new System.Drawing.Point(134, 325);
            this.grb_saldo_crescente.Name = "grb_saldo_crescente";
            this.grb_saldo_crescente.Size = new System.Drawing.Size(488, 100);
            this.grb_saldo_crescente.TabIndex = 20;
            this.grb_saldo_crescente.TabStop = false;
            this.grb_saldo_crescente.Visible = false;
            // 
            // lbl_saldo_crescente
            // 
            this.lbl_saldo_crescente.AutoSize = true;
            this.lbl_saldo_crescente.Location = new System.Drawing.Point(6, 5);
            this.lbl_saldo_crescente.Name = "lbl_saldo_crescente";
            this.lbl_saldo_crescente.Size = new System.Drawing.Size(68, 26);
            this.lbl_saldo_crescente.TabIndex = 0;
            this.lbl_saldo_crescente.Text = "groupbox \r\nsaldi cresenti";
            // 
            // btn_cambia
            // 
            this.btn_cambia.Location = new System.Drawing.Point(681, 25);
            this.btn_cambia.Name = "btn_cambia";
            this.btn_cambia.Size = new System.Drawing.Size(75, 23);
            this.btn_cambia.TabIndex = 21;
            this.btn_cambia.Text = "Cambia";
            this.btn_cambia.UseVisualStyleBackColor = true;
            this.btn_cambia.Click += new System.EventHandler(this.btn_cambia_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(658, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "Cambia informazioni conto";
            // 
            // btn_aggiorna
            // 
            this.btn_aggiorna.Location = new System.Drawing.Point(359, 183);
            this.btn_aggiorna.Name = "btn_aggiorna";
            this.btn_aggiorna.Size = new System.Drawing.Size(75, 34);
            this.btn_aggiorna.TabIndex = 23;
            this.btn_aggiorna.Text = "Aggiorna listbox";
            this.btn_aggiorna.UseVisualStyleBackColor = true;
            this.btn_aggiorna.Click += new System.EventHandler(this.btn_aggiorna_Click);
            // 
            // Form_arp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_aggiorna);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_cambia);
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
            this.Name = "Form_arp";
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
        private System.Windows.Forms.Button btn_cambia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_aggiorna;
    }
}

