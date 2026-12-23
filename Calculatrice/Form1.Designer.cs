namespace Calculatrice
{
    partial class frmCalculatrice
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
            txtAffichage = new TextBox();
            btnMC = new Button();
            btnMR = new Button();
            btnMPlus = new Button();
            btnMMoins = new Button();
            btnMS = new Button();
            btnPourcent = new Button();
            btnRacine = new Button();
            btnCarre = new Button();
            btnInverse = new Button();
            btnC = new Button();
            btnRetour = new Button();
            btnCE = new Button();
            btnDiv = new Button();
            btn7 = new Button();
            btnMul = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn6 = new Button();
            button6 = new Button();
            btn4 = new Button();
            btnSous = new Button();
            btnAdd = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnEgal = new Button();
            btnVirgule = new Button();
            button15 = new Button();
            btnSigne = new Button();
            lblHistorique = new Label();
            SuspendLayout();
            // 
            // txtAffichage
            // 
            txtAffichage.Location = new Point(80, 50);
            txtAffichage.Multiline = true;
            txtAffichage.Name = "txtAffichage";
            txtAffichage.ReadOnly = true;
            txtAffichage.Size = new Size(639, 50);
            txtAffichage.TabIndex = 0;
            txtAffichage.TextAlign = HorizontalAlignment.Right;
            // 
            // btnMC
            // 
            btnMC.BackColor = SystemColors.ActiveBorder;
            btnMC.ForeColor = SystemColors.ActiveCaptionText;
            btnMC.Location = new Point(80, 117);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(73, 29);
            btnMC.TabIndex = 1;
            btnMC.Text = "MC";
            btnMC.UseVisualStyleBackColor = false;
            // 
            // btnMR
            // 
            btnMR.BackColor = SystemColors.ActiveBorder;
            btnMR.Location = new Point(208, 117);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(81, 29);
            btnMR.TabIndex = 2;
            btnMR.Text = "MR";
            btnMR.UseVisualStyleBackColor = false;
            // 
            // btnMPlus
            // 
            btnMPlus.BackColor = SystemColors.ActiveBorder;
            btnMPlus.Location = new Point(352, 117);
            btnMPlus.Name = "btnMPlus";
            btnMPlus.Size = new Size(68, 29);
            btnMPlus.TabIndex = 3;
            btnMPlus.Text = "M+";
            btnMPlus.UseVisualStyleBackColor = false;
            btnMPlus.Click += btnMPlus_Click;
            // 
            // btnMMoins
            // 
            btnMMoins.BackColor = SystemColors.ActiveBorder;
            btnMMoins.Location = new Point(488, 117);
            btnMMoins.Name = "btnMMoins";
            btnMMoins.Size = new Size(76, 29);
            btnMMoins.TabIndex = 4;
            btnMMoins.Text = "M-";
            btnMMoins.UseVisualStyleBackColor = false;
            // 
            // btnMS
            // 
            btnMS.BackColor = SystemColors.ActiveBorder;
            btnMS.Location = new Point(625, 117);
            btnMS.Name = "btnMS";
            btnMS.Size = new Size(70, 29);
            btnMS.TabIndex = 5;
            btnMS.Text = "MS";
            btnMS.UseVisualStyleBackColor = false;
            // 
            // btnPourcent
            // 
            btnPourcent.BackColor = SystemColors.ActiveBorder;
            btnPourcent.Location = new Point(71, 198);
            btnPourcent.Name = "btnPourcent";
            btnPourcent.Size = new Size(130, 29);
            btnPourcent.TabIndex = 6;
            btnPourcent.Text = "%";
            btnPourcent.UseVisualStyleBackColor = false;
            // 
            // btnRacine
            // 
            btnRacine.BackColor = SystemColors.ActiveBorder;
            btnRacine.Location = new Point(245, 198);
            btnRacine.Name = "btnRacine";
            btnRacine.Size = new Size(120, 29);
            btnRacine.TabIndex = 7;
            btnRacine.Text = "V";
            btnRacine.UseVisualStyleBackColor = false;
            btnRacine.Click += button2_Click;
            // 
            // btnCarre
            // 
            btnCarre.BackColor = SystemColors.ActiveBorder;
            btnCarre.Location = new Point(437, 198);
            btnCarre.Name = "btnCarre";
            btnCarre.Size = new Size(127, 29);
            btnCarre.TabIndex = 8;
            btnCarre.Text = "X²";
            btnCarre.UseVisualStyleBackColor = false;
            // 
            // btnInverse
            // 
            btnInverse.BackColor = SystemColors.ActiveBorder;
            btnInverse.Location = new Point(589, 198);
            btnInverse.Name = "btnInverse";
            btnInverse.Size = new Size(120, 29);
            btnInverse.TabIndex = 9;
            btnInverse.Text = "1/X";
            btnInverse.UseVisualStyleBackColor = false;
            // 
            // btnC
            // 
            btnC.BackColor = SystemColors.ActiveBorder;
            btnC.Location = new Point(245, 262);
            btnC.Name = "btnC";
            btnC.Size = new Size(130, 29);
            btnC.TabIndex = 10;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            // 
            // btnRetour
            // 
            btnRetour.BackColor = SystemColors.ActiveBorder;
            btnRetour.Location = new Point(434, 262);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(130, 29);
            btnRetour.TabIndex = 11;
            btnRetour.Text = "<";
            btnRetour.UseVisualStyleBackColor = false;
            // 
            // btnCE
            // 
            btnCE.BackColor = SystemColors.ActiveBorder;
            btnCE.Location = new Point(71, 262);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(130, 29);
            btnCE.TabIndex = 12;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = false;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = SystemColors.ActiveBorder;
            btnDiv.Location = new Point(589, 262);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(130, 29);
            btnDiv.TabIndex = 13;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += btnDiv_Click;
            // 
            // btn7
            // 
            btn7.BackColor = SystemColors.ActiveBorder;
            btn7.Location = new Point(71, 343);
            btn7.Name = "btn7";
            btn7.Size = new Size(130, 29);
            btn7.TabIndex = 14;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            // 
            // btnMul
            // 
            btnMul.BackColor = SystemColors.ActiveBorder;
            btnMul.Location = new Point(589, 343);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(130, 29);
            btnMul.TabIndex = 15;
            btnMul.Text = "x";
            btnMul.UseVisualStyleBackColor = false;
            // 
            // btn9
            // 
            btn9.BackColor = SystemColors.ActiveBorder;
            btn9.Location = new Point(434, 343);
            btn9.Name = "btn9";
            btn9.Size = new Size(130, 29);
            btn9.TabIndex = 16;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            // 
            // btn8
            // 
            btn8.BackColor = SystemColors.ActiveBorder;
            btn8.Location = new Point(245, 343);
            btn8.Name = "btn8";
            btn8.Size = new Size(130, 29);
            btn8.TabIndex = 17;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            // 
            // btn6
            // 
            btn6.BackColor = SystemColors.ActiveBorder;
            btn6.Location = new Point(437, 427);
            btn6.Name = "btn6";
            btn6.Size = new Size(130, 29);
            btn6.TabIndex = 18;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.ActiveBorder;
            button6.Location = new Point(245, 427);
            button6.Name = "button6";
            button6.Size = new Size(130, 29);
            button6.TabIndex = 19;
            button6.Text = "5";
            button6.UseVisualStyleBackColor = false;
            // 
            // btn4
            // 
            btn4.BackColor = SystemColors.ActiveBorder;
            btn4.Location = new Point(71, 427);
            btn4.Name = "btn4";
            btn4.Size = new Size(130, 29);
            btn4.TabIndex = 20;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            // 
            // btnSous
            // 
            btnSous.BackColor = SystemColors.ActiveBorder;
            btnSous.Location = new Point(589, 427);
            btnSous.Name = "btnSous";
            btnSous.Size = new Size(130, 29);
            btnSous.TabIndex = 21;
            btnSous.Text = "-";
            btnSous.UseVisualStyleBackColor = false;
            btnSous.Click += btnSous_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ActiveBorder;
            btnAdd.Location = new Point(589, 499);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 29);
            btnAdd.TabIndex = 22;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btn3
            // 
            btn3.BackColor = SystemColors.ActiveBorder;
            btn3.Location = new Point(434, 499);
            btn3.Name = "btn3";
            btn3.Size = new Size(130, 29);
            btn3.TabIndex = 23;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            // 
            // btn2
            // 
            btn2.BackColor = SystemColors.ActiveBorder;
            btn2.Location = new Point(245, 499);
            btn2.Name = "btn2";
            btn2.Size = new Size(130, 29);
            btn2.TabIndex = 24;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.ActiveBorder;
            btn1.Location = new Point(71, 499);
            btn1.Name = "btn1";
            btn1.Size = new Size(130, 29);
            btn1.TabIndex = 25;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            // 
            // btnEgal
            // 
            btnEgal.BackColor = SystemColors.ActiveBorder;
            btnEgal.Location = new Point(589, 569);
            btnEgal.Name = "btnEgal";
            btnEgal.Size = new Size(130, 29);
            btnEgal.TabIndex = 26;
            btnEgal.Text = "=";
            btnEgal.UseVisualStyleBackColor = false;
            // 
            // btnVirgule
            // 
            btnVirgule.BackColor = SystemColors.ActiveBorder;
            btnVirgule.Location = new Point(437, 569);
            btnVirgule.Name = "btnVirgule";
            btnVirgule.Size = new Size(130, 29);
            btnVirgule.TabIndex = 27;
            btnVirgule.Text = ",";
            btnVirgule.UseVisualStyleBackColor = false;
            // 
            // button15
            // 
            button15.BackColor = SystemColors.ActiveBorder;
            button15.Location = new Point(245, 569);
            button15.Name = "button15";
            button15.Size = new Size(130, 29);
            button15.TabIndex = 28;
            button15.Text = "0";
            button15.UseVisualStyleBackColor = false;
            // 
            // btnSigne
            // 
            btnSigne.BackColor = SystemColors.ActiveBorder;
            btnSigne.Location = new Point(71, 569);
            btnSigne.Name = "btnSigne";
            btnSigne.Size = new Size(130, 29);
            btnSigne.TabIndex = 29;
            btnSigne.Text = "+/-";
            btnSigne.UseVisualStyleBackColor = false;
            // 
            // lblHistorique
            // 
            lblHistorique.AutoSize = true;
            lblHistorique.Location = new Point(669, 27);
            lblHistorique.Name = "lblHistorique";
            lblHistorique.Size = new Size(35, 20);
            lblHistorique.TabIndex = 30;
            lblHistorique.Text = "12+";
            // 
            // frmCalculatrice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 651);
            ControlBox = false;
            Controls.Add(lblHistorique);
            Controls.Add(btnSigne);
            Controls.Add(button15);
            Controls.Add(btnVirgule);
            Controls.Add(btnEgal);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btnAdd);
            Controls.Add(btnSous);
            Controls.Add(btn4);
            Controls.Add(button6);
            Controls.Add(btn6);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btnMul);
            Controls.Add(btn7);
            Controls.Add(btnDiv);
            Controls.Add(btnCE);
            Controls.Add(btnRetour);
            Controls.Add(btnC);
            Controls.Add(btnInverse);
            Controls.Add(btnCarre);
            Controls.Add(btnRacine);
            Controls.Add(btnPourcent);
            Controls.Add(btnMS);
            Controls.Add(btnMMoins);
            Controls.Add(btnMPlus);
            Controls.Add(btnMR);
            Controls.Add(btnMC);
            Controls.Add(txtAffichage);
            Name = "frmCalculatrice";
            Text = "Calculatrice";
            Load += frmCalculatrice_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAffichage;
        private Button btnMC;
        private Button btnMR;
        private Button btnMPlus;
        private Button btnMMoins;
        private Button btnMS;
        private Button btnPourcent;
        private Button btnRacine;
        private Button btnCarre
            ;
        private Button btnInverse;
        private Button btnC;
        private Button btnRetour;
        private Button btnCE;
        private Button btnDiv;
        private Button btn7;
        private Button btnMul;
        private Button button2;
        private Button btn9;
        private Button btn8;
        private Button btn6;
        private Button button5;
        private Button button6;
        private Button btn4;
        private Button btnSous;
        private Button button8;
        private Button btnAdd;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnEgal;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button btnVirgule;
        private Button button15;
        private Button btnSigne;
        private Label lblHistorique;
    }
}
