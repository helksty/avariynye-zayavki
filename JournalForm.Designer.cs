#nullable disable
namespace ReuEmergency
{
    partial class JournalForm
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
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.pnlColorOverdue = new System.Windows.Forms.Panel();
            this.lblColorOverdue = new System.Windows.Forms.Label();
            this.pnlColorNormal = new System.Windows.Forms.Panel();
            this.lblColorNormal = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnAction1 = new System.Windows.Forms.Button();
            this.btnAction2 = new System.Windows.Forms.Button();
            this.btnCloseWindow = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.pnlLegend.SuspendLayout();
            this.pnlColorOverdue.SuspendLayout();
            this.pnlColorNormal.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Журнал аварий";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblHint.Location = new System.Drawing.Point(15, 40);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(1070, 34);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "";
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblStatus);
            this.pnlFilter.Controls.Add(this.cbStatus);
            this.pnlFilter.Location = new System.Drawing.Point(15, 78);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(300, 30);
            this.pnlFilter.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(0, 7);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 15);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Статус:";
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(60, 3);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(210, 23);
            this.cbStatus.TabIndex = 4;
            this.cbStatus.SelectedIndexChanged += new System.Windows.Forms.EventHandler(this.cbStatus_SelectedIndexChanged);
            // 
            // dgv
            // 
            this.dgv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.MultiSelect = false;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Location = new System.Drawing.Point(15, 115);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1070, 370);
            this.dgv.TabIndex = 5;
            this.dgv.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv_DataBindingComplete);
            // 
            // pnlLegend
            // 
            this.pnlLegend.Controls.Add(this.pnlColorOverdue);
            this.pnlLegend.Controls.Add(this.lblColorOverdue);
            this.pnlLegend.Controls.Add(this.pnlColorNormal);
            this.pnlLegend.Controls.Add(this.lblColorNormal);
            this.pnlLegend.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.pnlLegend.Location = new System.Drawing.Point(15, 493);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(1070, 28);
            this.pnlLegend.TabIndex = 6;
            // 
            // pnlColorOverdue
            // 
            this.pnlColorOverdue.BackColor = System.Drawing.Color.FromArgb(255, 205, 210);
            this.pnlColorOverdue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlColorOverdue.Location = new System.Drawing.Point(0, 5);
            this.pnlColorOverdue.Name = "pnlColorOverdue";
            this.pnlColorOverdue.Size = new System.Drawing.Size(18, 18);
            this.pnlColorOverdue.TabIndex = 7;
            // 
            // lblColorOverdue
            // 
            this.lblColorOverdue.AutoSize = true;
            this.lblColorOverdue.Location = new System.Drawing.Point(24, 6);
            this.lblColorOverdue.Name = "lblColorOverdue";
            this.lblColorOverdue.Size = new System.Drawing.Size(520, 15);
            this.lblColorOverdue.TabIndex = 8;
            this.lblColorOverdue.Text = "— срок устранения истёк, а работы не завершены (статусы «Принята», «Назначена», «В работе»)";
            // 
            // pnlColorNormal
            // 
            this.pnlColorNormal.BackColor = System.Drawing.Color.White;
            this.pnlColorNormal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlColorNormal.Location = new System.Drawing.Point(640, 5);
            this.pnlColorNormal.Name = "pnlColorNormal";
            this.pnlColorNormal.Size = new System.Drawing.Size(18, 18);
            this.pnlColorNormal.TabIndex = 9;
            // 
            // lblColorNormal
            // 
            this.lblColorNormal.AutoSize = true;
            this.lblColorNormal.Location = new System.Drawing.Point(664, 6);
            this.lblColorNormal.Name = "lblColorNormal";
            this.lblColorNormal.Size = new System.Drawing.Size(300, 15);
            this.lblColorNormal.TabIndex = 10;
            this.lblColorNormal.Text = "— авария в пределах срока или уже устранена";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnAction1);
            this.pnlButtons.Controls.Add(this.btnAction2);
            this.pnlButtons.Controls.Add(this.btnCloseWindow);
            this.pnlButtons.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlButtons.Location = new System.Drawing.Point(15, 530);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1070, 45);
            this.pnlButtons.TabIndex = 11;
            // 
            // btnAction1
            // 
            this.btnAction1.Location = new System.Drawing.Point(0, 5);
            this.btnAction1.Name = "btnAction1";
            this.btnAction1.Size = new System.Drawing.Size(260, 34);
            this.btnAction1.TabIndex = 12;
            this.btnAction1.Text = "Действие 1";
            this.btnAction1.UseVisualStyleBackColor = true;
            this.btnAction1.Click += new System.Windows.Forms.EventHandler(this.btnAction1_Click);
            // 
            // btnAction2
            // 
            this.btnAction2.Location = new System.Drawing.Point(270, 5);
            this.btnAction2.Name = "btnAction2";
            this.btnAction2.Size = new System.Drawing.Size(230, 34);
            this.btnAction2.TabIndex = 13;
            this.btnAction2.Text = "Действие 2";
            this.btnAction2.UseVisualStyleBackColor = true;
            this.btnAction2.Click += new System.Windows.Forms.EventHandler(this.btnAction2_Click);
            // 
            // btnCloseWindow
            // 
            this.btnCloseWindow.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCloseWindow.Location = new System.Drawing.Point(950, 5);
            this.btnCloseWindow.Name = "btnCloseWindow";
            this.btnCloseWindow.Size = new System.Drawing.Size(110, 34);
            this.btnCloseWindow.TabIndex = 14;
            this.btnCloseWindow.Text = "Закрыть окно";
            this.btnCloseWindow.UseVisualStyleBackColor = true;
            this.btnCloseWindow.Click += new System.Windows.Forms.EventHandler(this.btnCloseWindow_Click);
            // 
            // JournalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 590);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlLegend);
            this.Controls.Add(this.pnlButtons);
            this.Name = "JournalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Журнал аварий";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlLegend.ResumeLayout(false);
            this.pnlColorOverdue.ResumeLayout(false);
            this.pnlColorNormal.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlLegend.PerformLayout();
            this.pnlColorOverdue.PerformLayout();
            this.pnlColorNormal.PerformLayout();
            this.pnlButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Panel pnlColorOverdue;
        private System.Windows.Forms.Label lblColorOverdue;
        private System.Windows.Forms.Panel pnlColorNormal;
        private System.Windows.Forms.Label lblColorNormal;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnAction1;
        private System.Windows.Forms.Button btnAction2;
        private System.Windows.Forms.Button btnCloseWindow;
    }
}
