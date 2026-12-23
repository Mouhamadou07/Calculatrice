namespace Calculatrice
{
    using System;
    using System.Globalization;
    using System.Windows.Forms;

    public partial class frmCalculatrice : Form
    {

        double valeur1 = 0;          // premier opérande
        string operateur = "";       // + - × ÷ (vide si aucun)
        bool nouvelleSaisie = true;  // le prochain chiffre remplace l'affichage
        double memoire = 0;
        private readonly string sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        public string Sep => sep;

        public frmCalculatrice()
        {
            InitializeComponent();
        }

        double Lire() { 
            double v;
            return double.TryParse(txtAffichage.Text, out v) ? v : 0;
        }
        void Afficher(double v) { 
            txtAffichage.Text = v.ToString("G15"); 
        }
        void Erreur(string message) { 
            txtAffichage.Text = message; 
            lblHistorique.Text = ""; 
            operateur = ""; 
            valeur1 = 0;
            nouvelleSaisie = true;
        }

        double? Calculer(double a, double b, string op) { 
            switch (op) { case "+": return a + b;   
            case "-": return a - b; 
            case "×": return a * b; 
            case "÷": return (b == 0) ? (double?)null : a / b; } return b; 
        }

        private void Chiffre_Click(object sender, EventArgs e) { Button b = (Button)sender; 
         if (nouvelleSaisie || txtAffichage.Text == "0") txtAffichage.Text = b.Text; 
         else txtAffichage.Text += b.Text;
         nouvelleSaisie = false;
        }

        private void btnVirgule_Click(object sender, EventArgs e) { 
           if (nouvelleSaisie) { txtAffichage.Text = "0" + Sep; 
                nouvelleSaisie = false; } 
            else if (!txtAffichage.Text.Contains(Sep)) txtAffichage.Text += Sep; 
        }

        private void Operateur_Click(object sender, EventArgs e) { 
            Button b = (Button)sender; 
            if (operateur != "" && !nouvelleSaisie) { 
                double? r = Calculer(valeur1, Lire(), operateur); 
                if (r == null) { Erreur("Division impossible");
                 return; } valeur1 = r.Value; Afficher(valeur1);
                } 
            else if (operateur == "") valeur1 = Lire(); 
            operateur = b.Text; 
            lblHistorique.Text = valeur1.ToString("G15") + " " + operateur; nouvelleSaisie = true; 
        }

        private void btnCE_Click(object sender, EventArgs e) { 
            txtAffichage.Text = "0"; 
            nouvelleSaisie = true; 
        }


        private void btnC_Click(object sender, EventArgs e) { 
            txtAffichage.Text = "0"; 
            lblHistorique.Text = ""; 
            valeur1 = 0; 
            operateur = ""; 
            nouvelleSaisie = true; 
        }

        private void btnRetour_Click(object sender, EventArgs e) { 
            if (nouvelleSaisie) return; 
            string t = txtAffichage.Text; t = t.Substring(0, t.Length - 1); 
            if (t == "" || t == "-") { 
                t = "0"; nouvelleSaisie = true; 
            } 
            txtAffichage.Text = t; 
        }

        private void btnSigne_Click(object sender, EventArgs e) { 
            double v = Lire(); 
            if (v != 0) Afficher(-v); 
        }

        private void btnPourcent_Click(object sender, EventArgs e)
        {         // 200 + 10 % -> 20 (10 % de 200)
                  double v = (operateur == "") ? 0 : valeur1 * Lire() / 100;        
                   Afficher(v);        
            nouvelleSaisie = false;    
        }

        private void btnRacine_Click(object sender, EventArgs e) { 
            double v = Lire(); 
            if (v < 0) { Erreur("Entrée incorrecte");
                return; 
            } 
            Afficher(Math.Sqrt(v)); nouvelleSaisie = true;
        }

        private void btnCarre_Click(object sender, EventArgs e) { 
            double v = Lire(); Afficher(v * v); 
            nouvelleSaisie = true; 
        }

        private void btnInverse_Click(object sender, EventArgs e) { 
            double v = Lire(); 
            if (v == 0) { Erreur("Division impossible"); 
            return; 
            } 
            Afficher(1 / v); 
            nouvelleSaisie = true; 
        }

        // ---------- Mémoire ---------- 
        private void btnMC_Click(object sender, EventArgs e) { memoire = 0; }
        private void btnMR_Click(object sender, EventArgs e)
        {
            Afficher(memoire);
            nouvelleSaisie = true;
        }

        private void BtnMPlus_Click(object sender, EventArgs e) { memoire += Lire(); nouvelleSaisie = true; }
        private void btnMMoins_Click(object sender, EventArgs e) { memoire -= Lire(); nouvelleSaisie = true; }
        private void btnMS_Click(object sender, EventArgs e) { memoire = Lire(); nouvelleSaisie = true; }



        private void btnMPlus_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnDiv_Click(object sender, EventArgs e)
        {

        }

        private void btnSous_Click(object sender, EventArgs e)
        {

        }

        private void frmCalculatrice_Load(object sender, EventArgs e)
        {

        }
    }
}
