namespace ExpertSystemDemo
{
    partial class frmEducation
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
            this.btnEvaluateEducation = new System.Windows.Forms.Button();
            this.rbLow = new System.Windows.Forms.RadioButton();
            this.rbHigh = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEvaluateEducation
            // 
            this.btnEvaluateEducation.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnEvaluateEducation.Font = new System.Drawing.Font("Roboto", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvaluateEducation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEvaluateEducation.Location = new System.Drawing.Point(40, 258);
            this.btnEvaluateEducation.Name = "btnEvaluateEducation";
            this.btnEvaluateEducation.Size = new System.Drawing.Size(172, 48);
            this.btnEvaluateEducation.TabIndex = 9;
            this.btnEvaluateEducation.Text = "Evaluate";
            this.btnEvaluateEducation.UseVisualStyleBackColor = false;
            this.btnEvaluateEducation.Click += new System.EventHandler(this.btnEvaluateEducation_Click);
            // 
            // rbLow
            // 
            this.rbLow.AutoSize = true;
            this.rbLow.Font = new System.Drawing.Font("Roboto Condensed SemiBold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLow.Location = new System.Drawing.Point(58, 184);
            this.rbLow.Name = "rbLow";
            this.rbLow.Size = new System.Drawing.Size(165, 32);
            this.rbLow.TabIndex = 8;
            this.rbLow.TabStop = true;
            this.rbLow.Text = "Low Education";
            this.rbLow.UseVisualStyleBackColor = true;
            // 
            // rbHigh
            // 
            this.rbHigh.AutoSize = true;
            this.rbHigh.Font = new System.Drawing.Font("Roboto Condensed SemiBold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbHigh.Location = new System.Drawing.Point(58, 142);
            this.rbHigh.Name = "rbHigh";
            this.rbHigh.Size = new System.Drawing.Size(171, 32);
            this.rbHigh.TabIndex = 7;
            this.rbHigh.TabStop = true;
            this.rbHigh.Text = "High Education";
            this.rbHigh.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Roboto", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(691, 66);
            this.label1.TabIndex = 6;
            this.label1.Text = "Would the Applicant\'s Education Characterized as High Or Low ?";
            // 
            // frmEducation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEvaluateEducation);
            this.Controls.Add(this.rbLow);
            this.Controls.Add(this.rbHigh);
            this.Controls.Add(this.label1);
            this.Name = "frmEducation";
            this.Text = "frmEducationcs";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEvaluateEducation;
        private System.Windows.Forms.RadioButton rbLow;
        private System.Windows.Forms.RadioButton rbHigh;
        private System.Windows.Forms.Label label1;
    }
}