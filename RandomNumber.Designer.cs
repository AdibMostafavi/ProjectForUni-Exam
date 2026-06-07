namespace AdibMostafavi
{
    partial class RandomNumber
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.lblRandomNumber = new System.Windows.Forms.Label();
            this.txtMin = new System.Windows.Forms.TextBox();
            this.txtMax = new System.Windows.Forms.TextBox();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblMax = new System.Windows.Forms.Label();
            this.chkDecimal = new System.Windows.Forms.CheckBox();
            this.pnlResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(38, 29);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(310, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🎲 Random Number";
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(90, 147);
            this.btnGenerate.Margin = new System.Windows.Forms.Padding(2);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(210, 34);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "🎲 Generate Lucky Number";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            this.btnGenerate.MouseEnter += new System.EventHandler(this.btnGenerate_MouseEnter);
            this.btnGenerate.MouseLeave += new System.EventHandler(this.btnGenerate_MouseLeave);
            // 
            // pnlResult
            // 
            this.pnlResult.BackColor = System.Drawing.Color.Gray;
            this.pnlResult.Controls.Add(this.lblResultTitle);
            this.pnlResult.Controls.Add(this.lblRandomNumber);
            this.pnlResult.Location = new System.Drawing.Point(45, 233);
            this.pnlResult.Margin = new System.Windows.Forms.Padding(2);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Size = new System.Drawing.Size(300, 146);
            this.pnlResult.TabIndex = 2;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.Silver;
            this.lblResultTitle.Location = new System.Drawing.Point(15, 16);
            this.lblResultTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(53, 20);
            this.lblResultTitle.TabIndex = 5;
            this.lblResultTitle.Text = "Result";
            // 
            // lblRandomNumber
            // 
            this.lblRandomNumber.AutoSize = true;
            this.lblRandomNumber.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblRandomNumber.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblRandomNumber.Location = new System.Drawing.Point(27, 65);
            this.lblRandomNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRandomNumber.Name = "lblRandomNumber";
            this.lblRandomNumber.Size = new System.Drawing.Size(41, 54);
            this.lblRandomNumber.TabIndex = 6;
            this.lblRandomNumber.Text = "?";
            // 
            // txtMin
            // 
            this.txtMin.Location = new System.Drawing.Point(90, 84);
            this.txtMin.Name = "txtMin";
            this.txtMin.Size = new System.Drawing.Size(210, 20);
            this.txtMin.TabIndex = 1;
            this.txtMin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMin_KeyPress);
            // 
            // txtMax
            // 
            this.txtMax.Location = new System.Drawing.Point(90, 116);
            this.txtMax.Name = "txtMax";
            this.txtMax.Size = new System.Drawing.Size(210, 20);
            this.txtMax.TabIndex = 2;
            this.txtMax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMax_KeyPress);
            // 
            // lblMin
            // 
            this.lblMin.AutoSize = true;
            this.lblMin.BackColor = System.Drawing.Color.Transparent;
            this.lblMin.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblMin.Location = new System.Drawing.Point(28, 87);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(51, 13);
            this.lblMin.TabIndex = 4;
            this.lblMin.Text = "Minimum:";
            // 
            // lblMax
            // 
            this.lblMax.AutoSize = true;
            this.lblMax.BackColor = System.Drawing.Color.Transparent;
            this.lblMax.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblMax.Location = new System.Drawing.Point(28, 119);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(54, 13);
            this.lblMax.TabIndex = 4;
            this.lblMax.Text = "Maximum:";
            // 
            // chkDecimal
            // 
            this.chkDecimal.AutoSize = true;
            this.chkDecimal.BackColor = System.Drawing.Color.Transparent;
            this.chkDecimal.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.chkDecimal.Location = new System.Drawing.Point(90, 201);
            this.chkDecimal.Name = "chkDecimal";
            this.chkDecimal.Size = new System.Drawing.Size(94, 17);
            this.chkDecimal.TabIndex = 4;
            this.chkDecimal.Text = "Decimal Mode";
            this.chkDecimal.UseVisualStyleBackColor = false;
            this.chkDecimal.CheckedChanged += new System.EventHandler(this.chkDecimal_CheckedChanged);
            // 
            // RandomNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.BackgroundImage = global::AdibMostafavi.Properties.Resources.converted1;
            this.ClientSize = new System.Drawing.Size(390, 390);
            this.Controls.Add(this.chkDecimal);
            this.Controls.Add(this.lblMax);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.txtMax);
            this.Controls.Add(this.txtMin);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "RandomNumber";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Random Number Generator";
            this.pnlResult.ResumeLayout(false);
            this.pnlResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Panel pnlResult;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Label lblRandomNumber;
        private System.Windows.Forms.TextBox txtMin;
        private System.Windows.Forms.TextBox txtMax;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.CheckBox chkDecimal;
    }
}