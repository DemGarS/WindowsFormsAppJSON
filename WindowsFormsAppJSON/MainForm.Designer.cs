namespace WindowsFormsAppJSON
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.BindingSource activityBindingSource;
        private System.Windows.Forms.DataGridView activityDataGridView;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonShowJuri;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.activityBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.activityDataGridView = new System.Windows.Forms.DataGridView();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonShowJuri = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.activityBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activityDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Activity (Festival / JSON)";
            // 
            // activityDataGridView
            // 
            this.activityDataGridView.AllowUserToAddRows = false;
            this.activityDataGridView.AllowUserToDeleteRows = false;
            this.activityDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.activityDataGridView.AutoGenerateColumns = false;
            this.activityDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.activityDataGridView.DataSource = this.activityBindingSource;
            this.activityDataGridView.Location = new System.Drawing.Point(12, 40);
            this.activityDataGridView.MultiSelect = false;
            this.activityDataGridView.Name = "activityDataGridView";
            this.activityDataGridView.ReadOnly = true;
            this.activityDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.activityDataGridView.Size = new System.Drawing.Size(860, 380);
            this.activityDataGridView.TabIndex = 1;

            // columns
            var colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTitle.DataPropertyName = "Title";
            colTitle.HeaderText = "Title";
            colTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            var colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDay.DataPropertyName = "Day";
            colDay.HeaderText = "Day";
            colDay.Width = 60;

            var colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTime.DataPropertyName = "Time";
            colTime.HeaderText = "Time";
            colTime.Width = 80;

            var colEventPlanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEventPlanID.DataPropertyName = "EventPlanID";
            colEventPlanID.HeaderText = "EventPlanID";
            colEventPlanID.Width = 90;

            var colModeratorID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colModeratorID.DataPropertyName = "ModeratorID";
            colModeratorID.HeaderText = "ModeratorID";
            colModeratorID.Width = 90;

            this.activityDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                colTitle, colDay, colTime, colEventPlanID, colModeratorID
            });

            // 
            // buttonAdd
            // 
            this.buttonAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAdd.Location = new System.Drawing.Point(572, 430);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(145, 35);
            this.buttonAdd.TabIndex = 2;
            this.buttonAdd.Text = "Добавить активность";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonShowJuri
            // 
            this.buttonShowJuri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonShowJuri.Location = new System.Drawing.Point(727, 430);
            this.buttonShowJuri.Name = "buttonShowJuri";
            this.buttonShowJuri.Size = new System.Drawing.Size(145, 35);
            this.buttonShowJuri.TabIndex = 3;
            this.buttonShowJuri.Text = "Показать жюри";
            this.buttonShowJuri.UseVisualStyleBackColor = true;
            this.buttonShowJuri.Click += new System.EventHandler(this.buttonShowJuri_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 477);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.activityDataGridView);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonShowJuri);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Festival — Activity";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.activityBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activityDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
