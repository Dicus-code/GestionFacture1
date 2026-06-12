namespace GestionFacture1
{
    public partial class Form1 : Form
    {
        // Ajoutez la liste des factures ici
        private List<Facture> Factures = new List<Facture>();

        private System.Windows.Forms.DateTimePicker dtpDate;

        public Form1()
        {
            InitializeComponent();
        }

        private void AjouterFacture()
        {
            try
            {
                if (!ValiderChamps())
                    return;

                Facture nouvelleFacture = new Facture
                {
                    Id = int.TryParse(txtNumero.Text.Trim(), out int id) ? id : 0,
                    Date = dtpDate.Value,
                    Montant = double.Parse(txtMontant.Text),
                    Devise = cmbDevise.SelectedItem?.ToString() ?? string.Empty,
                    DelaiPaiement = txtDelai.Text,
                    MoyenPaiement = cmbPaiement.SelectedItem?.ToString() ?? string.Empty,
                    Observation = txtObservation.Text.Trim()
                };

                Factures.Add(nouvelleFacture);
                RafraichirAffichage();
                NettoyerChamps();

                MessageBox.Show("✓ Facture ajoutée avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Vérifiez que le montant et le délai sont des nombres valides.",
                    "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("Numéro de facture requis.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Focus();
                return false;
            }

            if (!double.TryParse(txtMontant.Text, out _))
            {
                MessageBox.Show("Montant invalide.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontant.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDelai.Text))
            {
                MessageBox.Show("Délai de paiement invalide.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDelai.Focus();
                return false;
            }

            return true;
        }

        private void RafraichirAffichage()
        {
            dgvFactures.DataSource = null;
            dgvFactures.DataSource = Factures;
        }

        private void NettoyerChamps()
        {
            txtNumero.Clear();
            txtMontant.Clear();
            txtDelai.Clear();
            txtObservation.Clear();
            dtpDate.Value = DateTime.Now;
            cmbDevise.SelectedIndex = 0;
            cmbPaiement.SelectedIndex = 0;
            txtNumero.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            AjouterFacture();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumero.Text.Trim(), out int id))
            {
                MessageBox.Show("Numéro de facture invalide.");
                return;
            }
            Facture f = Factures.FirstOrDefault(x => x.Id == id);
            if (f != null)
            {
                f.Date = dtpDate.Value;
                f.Montant = double.Parse(txtMontant.Text);
                f.Devise = cmbDevise.Text;
                f.DelaiPaiement = txtDelai.Text;
                f.MoyenPaiement = cmbPaiement.Text;
                f.Observation = txtObservation.Text;

                RafraichirAffichage();
                MessageBox.Show("Modification réussie.");
            }
            else
            {
                MessageBox.Show("Facture introuvable.");
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumero.Text.Trim(), out int id))
            {
                MessageBox.Show("Numéro de facture invalide.");
                return;
            }
            Facture f = Factures.FirstOrDefault(x => x.Id == id);
            if (f != null)
            {
                Factures.Remove(f);
                RafraichirAffichage();
                MessageBox.Show("Facture supprimée.");
            }
            else
            {
                MessageBox.Show("Facture non trouvée.");
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {

        }

        private void dgvFactures_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNumero.Text = dgvFactures.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtMontant.Text = dgvFactures.Rows[e.RowIndex].Cells["Montant"].Value.ToString();
                cmbDevise.Text = dgvFactures.Rows[e.RowIndex].Cells["Devise"].Value.ToString();
                txtDelai.Text = dgvFactures.Rows[e.RowIndex].Cells["DelaiPaiement"].Value.ToString();
                cmbPaiement.Text = dgvFactures.Rows[e.RowIndex].Cells["MoyenPaiement"].Value.ToString();
                txtObservation.Text = dgvFactures.Rows[e.RowIndex].Cells["Observation"].Value.ToString();
            }
        }
    }
    // The error CS1061 indicates that the 'Facture' class does not have a property named 'Numero'.
    // Based on the context, it seems that 'Numero' is being used as a unique identifier for each invoice.
    // To fix this, we need to add the 'Numero' property to the 'Facture' class.

    public class Facture
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double Montant { get; set; }
        public string Devise { get; set; }
        public string DelaiPaiement { get; set; }
        public string MoyenPaiement { get; set; }
        public string Observation { get; set; }
    }
}