namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblObject = new System.Windows.Forms.Label();
            this.txtObject = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.lblSystem = new System.Windows.Forms.Label();
            this.cmbSystem = new System.Windows.Forms.ComboBox();
            this.lblMount = new System.Windows.Forms.Label();
            this.cmbMount = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.txtEmployee = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Промышленные потолки «Горизонт»";
            // 
            // lblObject
            // 
            this.lblObject.AutoSize = true;
            this.lblObject.Location = new System.Drawing.Point(20, 60);
            this.lblObject.Name = "lblObject";
            this.lblObject.Size = new System.Drawing.Size(60, 13);
            this.lblObject.TabIndex = 1;
            this.lblObject.Text = "Объект:";
            // 
            // txtObject
            // 
            this.txtObject.Location = new System.Drawing.Point(120, 57);
            this.txtObject.Name = "txtObject";
            this.txtObject.Size = new System.Drawing.Size(220, 20);
            this.txtObject.TabIndex = 2;
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Location = new System.Drawing.Point(20, 90);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(70, 13);
            this.lblArea.TabIndex = 3;
            this.lblArea.Text = "Площадь, м²:";
            // 
            // txtArea
            // 
            this.txtArea.Location = new System.Drawing.Point(120, 87);
            this.txtArea.Name = "txtArea";
            this.txtArea.Size = new System.Drawing.Size(220, 20);
            this.txtArea.TabIndex = 4;
            // 
            // lblSystem
            // 
            this.lblSystem.AutoSize = true;
            this.lblSystem.Location = new System.Drawing.Point(20, 120);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(60, 13);
            this.lblSystem.TabIndex = 5;
            this.lblSystem.Text = "Система:";
            // 
            // cmbSystem
            // 
            this.cmbSystem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSystem.FormattingEnabled = true;
            this.cmbSystem.Items.AddRange(new object[] {
            "грильято",
            "кассета",
            "реечный",
            "акустический"});
            this.cmbSystem.Location = new System.Drawing.Point(120, 117);
            this.cmbSystem.Name = "cmbSystem";
            this.cmbSystem.Size = new System.Drawing.Size(220, 21);
            this.cmbSystem.TabIndex = 6;
            // 
            // lblMount
            // 
            this.lblMount.AutoSize = true;
            this.lblMount.Location = new System.Drawing.Point(20, 150);
            this.lblMount.Name = "lblMount";
            this.lblMount.Size = new System.Drawing.Size(60, 13);
            this.lblMount.TabIndex = 7;
            this.lblMount.Text = "Монтаж:";
            // 
            // cmbMount
            // 
            this.cmbMount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMount.FormattingEnabled = true;
            this.cmbMount.Items.AddRange(new object[] {
            "да",
            "нет"});
            this.cmbMount.Location = new System.Drawing.Point(120, 147);
            this.cmbMount.Name = "cmbMount";
            this.cmbMount.Size = new System.Drawing.Size(220, 21);
            this.cmbMount.TabIndex = 8;
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(20, 180);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(70, 13);
            this.lblEmployee.TabIndex = 9;
            this.lblEmployee.Text = "Сотрудник:";
            // 
            // txtEmployee
            // 
            this.txtEmployee.Location = new System.Drawing.Point(120, 177);
            this.txtEmployee.Name = "txtEmployee";
            this.txtEmployee.Size = new System.Drawing.Size(220, 20);
            this.txtEmployee.TabIndex = 10;
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(120, 215);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(110, 30);
            this.btnCalc.TabIndex = 11;
            this.btnCalc.Text = "Рассчитать";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(240, 215);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblResult.Location = new System.Drawing.Point(20, 260);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 21);
            this.lblResult.TabIndex = 13;
            // 
            // txtHistory
            // 
            this.txtHistory.Location = new System.Drawing.Point(20, 295);
            this.txtHistory.Multiline = true;
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.ReadOnly = true;
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Size = new System.Drawing.Size(420, 150);
            this.txtHistory.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 470);
            this.Controls.Add(this.txtHistory);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.txtEmployee);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.cmbMount);
            this.Controls.Add(this.lblMount);
            this.Controls.Add(this.cmbSystem);
            this.Controls.Add(this.lblSystem);
            this.Controls.Add(this.txtArea);
            this.Controls.Add(this.lblArea);
            this.Controls.Add(this.txtObject);
            this.Controls.Add(this.lblObject);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Промышленные потолки «Горизонт»";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblObject;
        private System.Windows.Forms.TextBox txtObject;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Label lblSystem;
        private System.Windows.Forms.ComboBox cmbSystem;
        private System.Windows.Forms.Label lblMount;
        private System.Windows.Forms.ComboBox cmbMount;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.TextBox txtEmployee;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtHistory;
    }
}