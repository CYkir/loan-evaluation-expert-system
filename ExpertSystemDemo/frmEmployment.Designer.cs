namespace ExpertSystemDemo
{
    partial class frmEmployment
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
            this.label1 = new System.Windows.Forms.Label();
            this.rbUnEmployed = new System.Windows.Forms.RadioButton();
            this.rbEmployed = new System.Windows.Forms.RadioButton();
            this.btnEvaluateEmployment = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Roboto", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(691, 66);
            this.label1.TabIndex = 1;
            this.label1.Text = "Would the Applicant\'s Employment Be Characterized As Employed Or UnEmployed ?";
            // 
            // rbUnEmployed
            // 
            this.rbUnEmployed.AutoSize = true;
            this.rbUnEmployed.Font = new System.Drawing.Font("Roboto Condensed SemiBold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbUnEmployed.Location = new System.Drawing.Point(50, 188);
            this.rbUnEmployed.Name = "rbUnEmployed";
            this.rbUnEmployed.Size = new System.Drawing.Size(145, 32);
            this.rbUnEmployed.TabIndex = 4;
            this.rbUnEmployed.TabStop = true;
            this.rbUnEmployed.Text = "UnEmployed";
            this.rbUnEmployed.UseVisualStyleBackColor = true;
            // 
            // rbEmployed
            // 
            this.rbEmployed.AutoSize = true;
            this.rbEmployed.Font = new System.Drawing.Font("Roboto Condensed SemiBold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbEmployed.Location = new System.Drawing.Point(50, 146);
            this.rbEmployed.Name = "rbEmployed";
            this.rbEmployed.Size = new System.Drawing.Size(121, 32);
            this.rbEmployed.TabIndex = 3;
            this.rbEmployed.TabStop = true;
            this.rbEmployed.Text = "Employed";
            this.rbEmployed.UseVisualStyleBackColor = true;
            // 
            // btnEvaluateEmployment
            // 
            this.btnEvaluateEmployment.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnEvaluateEmployment.Font = new System.Drawing.Font("Roboto", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvaluateEmployment.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEvaluateEmployment.Location = new System.Drawing.Point(32, 262);
            this.btnEvaluateEmployment.Name = "btnEvaluateEmployment";
            this.btnEvaluateEmployment.Size = new System.Drawing.Size(172, 48);
            this.btnEvaluateEmployment.TabIndex = 5;
            this.btnEvaluateEmployment.Text = "Evaluate";
            this.btnEvaluateEmployment.UseVisualStyleBackColor = false;
            this.btnEvaluateEmployment.Click += new System.EventHandler(this.btnEvaluateEmployment_Click);
            // 
            // frmEmployment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEvaluateEmployment);
            this.Controls.Add(this.rbUnEmployed);
            this.Controls.Add(this.rbEmployed);
            this.Controls.Add(this.label1);
            this.Name = "frmEmployment";
            this.Text = "frmEmployment";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbUnEmployed;
        private System.Windows.Forms.RadioButton rbEmployed;
        private System.Windows.Forms.Button btnEvaluateEmployment;
    }
}