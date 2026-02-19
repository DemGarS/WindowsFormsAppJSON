namespace WindowsFormsAppJSON
{
    partial class UserControJuri
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.BindingSource userBindingSource;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelId;
        private System.Windows.Forms.Label labelDob;
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.Label labelIdValue;
        private System.Windows.Forms.Label labelDobValue;
        private System.Windows.Forms.Label labelGenderValue;
        private System.Windows.Forms.Panel panel1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.userBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelName = new System.Windows.Forms.Label();
            this.labelId = new System.Windows.Forms.Label();
            this.labelDob = new System.Windows.Forms.Label();
            this.labelGender = new System.Windows.Forms.Label();
            this.labelIdValue = new System.Windows.Forms.Label();
            this.labelDobValue = new System.Windows.Forms.Label();
            this.labelGenderValue = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.labelGenderValue);
            this.panel1.Controls.Add(this.labelDobValue);
            this.panel1.Controls.Add(this.labelIdValue);
            this.panel1.Controls.Add(this.labelGender);
            this.panel1.Controls.Add(this.labelDob);
            this.panel1.Controls.Add(this.labelId);
            this.panel1.Controls.Add(this.labelName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(600, 85);
            this.panel1.TabIndex = 0;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelName.Location = new System.Drawing.Point(12, 10);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(83, 19);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Фамилия ИО";
            // 
            // labelId
            // 
            this.labelId.AutoSize = true;
            this.labelId.Location = new System.Drawing.Point(13, 40);
            this.labelId.Name = "labelId";
            this.labelId.Size = new System.Drawing.Size(21, 15);
            this.labelId.TabIndex = 1;
            this.labelId.Text = "ID:";
            // 
            // labelDob
            // 
            this.labelDob.AutoSize = true;
            this.labelDob.Location = new System.Drawing.Point(150, 40);
            this.labelDob.Name = "labelDob";
            this.labelDob.Size = new System.Drawing.Size(86, 15);
            this.labelDob.TabIndex = 2;
            this.labelDob.Text = "DateOfBirth:";
            // 
            // labelGender
            // 
            this.labelGender.AutoSize = true;
            this.labelGender.Location = new System.Drawing.Point(360, 40);
            this.labelGender.Name = "labelGender";
            this.labelGender.Size = new System.Drawing.Size(60, 15);
            this.labelGender.TabIndex = 3;
            this.labelGender.Text = "GenderID:";
            // 
            // labelIdValue
            // 
            this.labelIdValue.AutoSize = true;
            this.labelIdValue.Location = new System.Drawing.Point(40, 40);
            this.labelIdValue.Name = "labelIdValue";
            this.labelIdValue.Size = new System.Drawing.Size(13, 15);
            this.labelIdValue.TabIndex = 4;
            this.labelIdValue.Text = "-";
            // 
            // labelDobValue
            // 
            this.labelDobValue.AutoSize = true;
            this.labelDobValue.Location = new System.Drawing.Point(242, 40);
            this.labelDobValue.Name = "labelDobValue";
            this.labelDobValue.Size = new System.Drawing.Size(13, 15);
            this.labelDobValue.TabIndex = 5;
            this.labelDobValue.Text = "-";
            // 
            // labelGenderValue
            // 
            this.labelGenderValue.AutoSize = true;
            this.labelGenderValue.Location = new System.Drawing.Point(426, 40);
            this.labelGenderValue.Name = "labelGenderValue";
            this.labelGenderValue.Size = new System.Drawing.Size(13, 15);
            this.labelGenderValue.TabIndex = 6;
            this.labelGenderValue.Text = "-";
            // 
            // UserControJuri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "UserControJuri";
            this.Size = new System.Drawing.Size(600, 85);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
