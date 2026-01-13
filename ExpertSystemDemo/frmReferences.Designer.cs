namespace ExpertSystemDemo
{
    partial class frmReferences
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
            this.btnEvaluateRef = new System.Windows.Forms.Button();
            this.rbBad = new System.Windows.Forms.RadioButton();
            this.rbGood = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEvaluateRef
            // 
            this.btnEvaluateRef.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnEvaluateRef.Font = new System.Drawing.Font("Roboto", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvaluateRef.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEvaluateRef.Location = new System.Drawing.Point(46, 249);
            this.btnEvaluateRef.Name = "btnEvaluateRef";
            this.btnEvaluateRef.Size = new System.Drawing.Size(172, 48);
            this.btnEvaluateRef.TabIndex = 13;
            this.btnEvaluateRef.Text = "Evaluate";
            this.btnEvaluateRef.UseVisualStyleBackColor = false;
            this.btnEvaluateRef.Click += new System.EventHandler(this.btnEvaluateRef_Click);
            // 
            // rbBad
            // 
            this.rbBad.AutoSize = true;
            this.rbBad.Font = new System.Drawing.Font("Roboto Condensed SemiBold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbBad.Location = new System.Drawing.Point(64, 175);
            this.rbBad.Name = "rbBad";
            this.rbBad.Size = new System.Drawing.Size(176, 32);
            this.rbBad.TabIndex = 12;
            this.rbBad.TabStop = true;
            this.rbBad.Text = "Bad References";
            this.rbBad.UseVisualStyleBackColor = true;
            // 
            // rbGood
            // 
            this.rbGood.AutoSize = true;
            this.rbGood.Font = new System.Drawing.Font("Roboto Condensed SemiBold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbGood.Location = new System.Drawing.Point(64, 133);
            this.rbGood.Name = "rbGood";
            this.rbGood.Size = new System.Drawing.Size(187, 32);
            this.rbGood.TabIndex = 11;
            this.rbGood.TabStop = true;
            this.rbGood.Text = "Good References";
            this.rbGood.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Roboto", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(691, 66);
            this.label1.TabIndex = 10;
            this.label1.Text = "How are the applicant’s references?";
            // 
            // frmReferences
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEvaluateRef);
            this.Controls.Add(this.rbBad);
            this.Controls.Add(this.rbGood);
            this.Controls.Add(this.label1);
            this.Name = "frmReferences";
            this.Text = "frmReferences";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEvaluateRef;
        private System.Windows.Forms.RadioButton rbBad;
        private System.Windows.Forms.RadioButton rbGood;
        private System.Windows.Forms.Label label1;
    }
}