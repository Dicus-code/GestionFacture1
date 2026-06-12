
namespace GestionFacture1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dgvFactures = new DataGridView();
            dtDate = new DateTimePicker();
            cmbPaiement = new ComboBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            txtObservation = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cmbDevise = new ComboBox();
            btnAfficher = new Button();
            txtNumero = new TextBox();
            txtMontant = new TextBox();
            txtDelai = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvFactures).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(140, 29);
            label1.Name = "label1";
            label1.Size = new Size(58, 25);
            label1.TabIndex = 0;
            label1.Text = "Date :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(140, 104);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 1;
            label2.Text = "Numéro :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(140, 170);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 2;
            label3.Text = "Montant :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(140, 238);
            label4.Name = "label4";
            label4.Size = new Size(73, 25);
            label4.TabIndex = 3;
            label4.Text = "Devise :";
            // 
            // dgvFactures
            // 
            dgvFactures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFactures.Location = new Point(569, 335);
            dgvFactures.Name = "dgvFactures";
            dgvFactures.RowHeadersWidth = 62;
            dgvFactures.Size = new Size(360, 225);
            dgvFactures.TabIndex = 4;
            dgvFactures.CellContentClick += dgvFactures_CellContentClick;
            // 
            // dtDate
            // 
            dtDate.Location = new Point(253, 24);
            dtDate.Name = "dtDate";
            dtDate.Size = new Size(283, 31);
            dtDate.TabIndex = 5;
            // 
            // cmbPaiement
            // 
            cmbPaiement.FormattingEnabled = true;
            cmbPaiement.Location = new Point(253, 362);
            cmbPaiement.Name = "cmbPaiement";
            cmbPaiement.Size = new Size(283, 33);
            cmbPaiement.TabIndex = 7;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(830, 41);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 34);
            btnAjouter.TabIndex = 8;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(830, 113);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(112, 34);
            btnModifier.TabIndex = 9;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(830, 182);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(112, 34);
            btnSupprimer.TabIndex = 10;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // txtObservation
            // 
            txtObservation.Location = new Point(253, 426);
            txtObservation.Name = "txtObservation";
            txtObservation.Size = new Size(283, 31);
            txtObservation.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(140, 300);
            label5.Name = "label5";
            label5.Size = new Size(60, 25);
            label5.TabIndex = 13;
            label5.Text = "Délai :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(140, 362);
            label6.Name = "label6";
            label6.Size = new Size(93, 25);
            label6.TabIndex = 14;
            label6.Text = "Paiement :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(136, 432);
            label7.Name = "label7";
            label7.Size = new Size(118, 25);
            label7.TabIndex = 15;
            label7.Text = "Observation :";
            // 
            // cmbDevise
            // 
            cmbDevise.FormattingEnabled = true;
            cmbDevise.Location = new Point(253, 238);
            cmbDevise.Name = "cmbDevise";
            cmbDevise.Size = new Size(283, 33);
            cmbDevise.TabIndex = 6;
            // 
            // btnAfficher
            // 
            btnAfficher.Location = new Point(830, 251);
            btnAfficher.Name = "btnAfficher";
            btnAfficher.Size = new Size(112, 34);
            btnAfficher.TabIndex = 18;
            btnAfficher.Text = "Afficher";
            btnAfficher.UseVisualStyleBackColor = true;
            btnAfficher.Click += btnAfficher_Click;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(253, 103);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(283, 31);
            txtNumero.TabIndex = 19;
            // 
            // txtMontant
            // 
            txtMontant.Location = new Point(253, 164);
            txtMontant.Name = "txtMontant";
            txtMontant.Size = new Size(283, 31);
            txtMontant.TabIndex = 20;
            // 
            // txtDelai
            // 
            txtDelai.Location = new Point(253, 294);
            txtDelai.Name = "txtDelai";
            txtDelai.Size = new Size(283, 31);
            txtDelai.TabIndex = 21;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 593);
            Controls.Add(txtDelai);
            Controls.Add(txtMontant);
            Controls.Add(txtNumero);
            Controls.Add(btnAfficher);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtObservation);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(cmbPaiement);
            Controls.Add(cmbDevise);
            Controls.Add(dtDate);
            Controls.Add(dgvFactures);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Facture";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFactures).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dgvFactures;
        private DateTimePicker dtDate;
        private ComboBox cmbPaiement;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private TextBox txtObservation;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cmbDevise;
        private Button btnAfficher;
        private TextBox txtNumero;
        private TextBox txtMontant;
        private TextBox txtDelai;
    }
}
