#nullable disable
namespace ReuEmergency
{
    partial class ReportForm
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
            this.lblTotal = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabStatus = new System.Windows.Forms.TabPage();
            this.dgvStatus = new System.Windows.Forms.DataGridView();
            this.tabOverdue = new System.Windows.Forms.TabPage();
            this.dgvOverdue = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).BeginInit();
            this.tabs.SuspendLayout();
            this.tabStatus.SuspendLayout();
            this.tabOverdue.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Location = new System.Drawing.Point(15, 14);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(110, 19);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Всего аварий: 0";
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabStatus);
            this.tabs.Controls.Add(this.tabOverdue);
            this.tabs.Location = new System.Drawing.Point(15, 45);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(830, 440);
            this.tabs.TabIndex = 1;
            // 
            // tabStatus
            // 
            this.tabStatus.Controls.Add(this.dgvStatus);
            this.tabStatus.Padding = new System.Windows.Forms.Padding(3);
            this.tabStatus.Location = new System.Drawing.Point(4, 24);
            this.tabStatus.Name = "tabStatus";
            this.tabStatus.Size = new System.Drawing.Size(822, 412);
            this.tabStatus.TabIndex = 2;
            this.tabStatus.Text = "По статусам";
            this.tabStatus.UseVisualStyleBackColor = true;
            // 
            // dgvStatus
            // 
            this.dgvStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStatus.AllowUserToAddRows = false;
            this.dgvStatus.AllowUserToDeleteRows = false;
            this.dgvStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatus.BackgroundColor = System.Drawing.Color.White;
            this.dgvStatus.MultiSelect = false;
            this.dgvStatus.ReadOnly = true;
            this.dgvStatus.RowHeadersVisible = false;
            this.dgvStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatus.Location = new System.Drawing.Point(3, 3);
            this.dgvStatus.Name = "dgvStatus";
            this.dgvStatus.Size = new System.Drawing.Size(816, 406);
            this.dgvStatus.TabIndex = 3;
            // 
            // tabOverdue
            // 
            this.tabOverdue.Controls.Add(this.dgvOverdue);
            this.tabOverdue.Padding = new System.Windows.Forms.Padding(3);
            this.tabOverdue.Location = new System.Drawing.Point(4, 24);
            this.tabOverdue.Name = "tabOverdue";
            this.tabOverdue.Size = new System.Drawing.Size(822, 412);
            this.tabOverdue.TabIndex = 4;
            this.tabOverdue.Text = "Просроченные";
            this.tabOverdue.UseVisualStyleBackColor = true;
            // 
            // dgvOverdue
            // 
            this.dgvOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOverdue.AllowUserToAddRows = false;
            this.dgvOverdue.AllowUserToDeleteRows = false;
            this.dgvOverdue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOverdue.BackgroundColor = System.Drawing.Color.White;
            this.dgvOverdue.MultiSelect = false;
            this.dgvOverdue.ReadOnly = true;
            this.dgvOverdue.RowHeadersVisible = false;
            this.dgvOverdue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOverdue.Location = new System.Drawing.Point(3, 3);
            this.dgvOverdue.Name = "dgvOverdue";
            this.dgvOverdue.Size = new System.Drawing.Size(816, 406);
            this.dgvOverdue.TabIndex = 5;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(745, 495);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.Windows.Forms.EventHandler(this.btnClose_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(860, 540);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.btnClose);
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отчёт руководителя по авариям";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).EndInit();
            this.tabs.ResumeLayout(false);
            this.tabStatus.ResumeLayout(false);
            this.tabOverdue.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabStatus;
        private System.Windows.Forms.DataGridView dgvStatus;
        private System.Windows.Forms.TabPage tabOverdue;
        private System.Windows.Forms.DataGridView dgvOverdue;
        private System.Windows.Forms.Button btnClose;
    }
}
