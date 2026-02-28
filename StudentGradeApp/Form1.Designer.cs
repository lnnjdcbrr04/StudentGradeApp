namespace StudentGradeApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelN = new System.Windows.Forms.Label();
            this.labelG = new System.Windows.Forms.Label();
            this.labelE = new System.Windows.Forms.Label();
            this.labelM = new System.Windows.Forms.Label();
            this.labelS = new System.Windows.Forms.Label();
            this.labelF = new System.Windows.Forms.Label();
            this.labelH = new System.Windows.Forms.Label();
            this.stu_name = new System.Windows.Forms.TextBox();
            this.English = new System.Windows.Forms.TextBox();
            this.Math = new System.Windows.Forms.TextBox();
            this.Science = new System.Windows.Forms.TextBox();
            this.Filipino = new System.Windows.Forms.TextBox();
            this.History = new System.Windows.Forms.TextBox();
            this.buttonG = new System.Windows.Forms.Button();
            this.labelP = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelN
            // 
            this.labelN.AutoSize = true;
            this.labelN.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelN.Location = new System.Drawing.Point(115, 74);
            this.labelN.Name = "labelN";
            this.labelN.Size = new System.Drawing.Size(40, 15);
            this.labelN.TabIndex = 0;
            this.labelN.Text = "Name:";
            // 
            // labelG
            // 
            this.labelG.AutoSize = true;
            this.labelG.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelG.Location = new System.Drawing.Point(162, 109);
            this.labelG.Name = "labelG";
            this.labelG.Size = new System.Drawing.Size(48, 17);
            this.labelG.TabIndex = 1;
            this.labelG.Text = "Grade";
            this.labelG.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelE
            // 
            this.labelE.AutoSize = true;
            this.labelE.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelE.Location = new System.Drawing.Point(110, 141);
            this.labelE.Name = "labelE";
            this.labelE.Size = new System.Drawing.Size(47, 15);
            this.labelE.TabIndex = 2;
            this.labelE.Text = "English";
            // 
            // labelM
            // 
            this.labelM.AutoSize = true;
            this.labelM.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelM.Location = new System.Drawing.Point(117, 178);
            this.labelM.Name = "labelM";
            this.labelM.Size = new System.Drawing.Size(36, 15);
            this.labelM.TabIndex = 3;
            this.labelM.Text = "Math";
            // 
            // labelS
            // 
            this.labelS.AutoSize = true;
            this.labelS.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelS.Location = new System.Drawing.Point(108, 211);
            this.labelS.Name = "labelS";
            this.labelS.Size = new System.Drawing.Size(48, 15);
            this.labelS.TabIndex = 4;
            this.labelS.Text = "Science";
            // 
            // labelF
            // 
            this.labelF.AutoSize = true;
            this.labelF.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelF.Location = new System.Drawing.Point(110, 245);
            this.labelF.Name = "labelF";
            this.labelF.Size = new System.Drawing.Size(47, 15);
            this.labelF.TabIndex = 5;
            this.labelF.Text = "Filipino";
            // 
            // labelH
            // 
            this.labelH.AutoSize = true;
            this.labelH.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelH.Location = new System.Drawing.Point(110, 277);
            this.labelH.Name = "labelH";
            this.labelH.Size = new System.Drawing.Size(47, 15);
            this.labelH.TabIndex = 6;
            this.labelH.Text = "History";
            // 
            // stu_name
            // 
            this.stu_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stu_name.Location = new System.Drawing.Point(159, 69);
            this.stu_name.Multiline = true;
            this.stu_name.Name = "stu_name";
            this.stu_name.Size = new System.Drawing.Size(253, 25);
            this.stu_name.TabIndex = 7;
            // 
            // English
            // 
            this.English.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.English.Location = new System.Drawing.Point(159, 136);
            this.English.Multiline = true;
            this.English.Name = "English";
            this.English.Size = new System.Drawing.Size(82, 25);
            this.English.TabIndex = 8;
            // 
            // Math
            // 
            this.Math.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Math.Location = new System.Drawing.Point(159, 173);
            this.Math.Multiline = true;
            this.Math.Name = "Math";
            this.Math.Size = new System.Drawing.Size(82, 25);
            this.Math.TabIndex = 9;
            // 
            // Science
            // 
            this.Science.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Science.Location = new System.Drawing.Point(159, 206);
            this.Science.Multiline = true;
            this.Science.Name = "Science";
            this.Science.Size = new System.Drawing.Size(82, 25);
            this.Science.TabIndex = 10;
            // 
            // Filipino
            // 
            this.Filipino.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Filipino.Location = new System.Drawing.Point(159, 239);
            this.Filipino.Multiline = true;
            this.Filipino.Name = "Filipino";
            this.Filipino.Size = new System.Drawing.Size(82, 25);
            this.Filipino.TabIndex = 11;
            // 
            // History
            // 
            this.History.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.History.Location = new System.Drawing.Point(159, 272);
            this.History.Multiline = true;
            this.History.Name = "History";
            this.History.Size = new System.Drawing.Size(82, 25);
            this.History.TabIndex = 12;
            // 
            // buttonG
            // 
            this.buttonG.BackColor = System.Drawing.Color.Pink;
            this.buttonG.Font = new System.Drawing.Font("Sitka Subheading", 9.749999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonG.Location = new System.Drawing.Point(159, 313);
            this.buttonG.Name = "buttonG";
            this.buttonG.Size = new System.Drawing.Size(125, 38);
            this.buttonG.TabIndex = 13;
            this.buttonG.Text = "Generate Average";
            this.buttonG.UseVisualStyleBackColor = false;
            this.buttonG.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelP
            // 
            this.labelP.AutoSize = true;
            this.labelP.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelP.Location = new System.Drawing.Point(378, 183);
            this.labelP.Name = "labelP";
            this.labelP.Size = new System.Drawing.Size(0, 22);
            this.labelP.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelP);
            this.Controls.Add(this.buttonG);
            this.Controls.Add(this.History);
            this.Controls.Add(this.Filipino);
            this.Controls.Add(this.Science);
            this.Controls.Add(this.Math);
            this.Controls.Add(this.English);
            this.Controls.Add(this.stu_name);
            this.Controls.Add(this.labelH);
            this.Controls.Add(this.labelF);
            this.Controls.Add(this.labelS);
            this.Controls.Add(this.labelM);
            this.Controls.Add(this.labelE);
            this.Controls.Add(this.labelG);
            this.Controls.Add(this.labelN);
            this.Name = "Form1";
            this.Text = "Student Grade Application";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelN;
        private System.Windows.Forms.Label labelG;
        private System.Windows.Forms.Label labelE;
        private System.Windows.Forms.Label labelM;
        private System.Windows.Forms.Label labelS;
        private System.Windows.Forms.Label labelF;
        private System.Windows.Forms.Label labelH;
        private System.Windows.Forms.TextBox stu_name;
        private System.Windows.Forms.TextBox English;
        private System.Windows.Forms.TextBox Math;
        private System.Windows.Forms.TextBox Science;
        private System.Windows.Forms.TextBox Filipino;
        private System.Windows.Forms.TextBox History;
        private System.Windows.Forms.Button buttonG;
        private System.Windows.Forms.Label labelP;
    }
}

