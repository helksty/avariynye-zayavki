#nullable disable
namespace ReuEmergency
{
    partial class CloseForm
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblCause = new System.Windows.Forms.Label();
            this.txtCause = new System.Windows.Forms.TextBox();
            this.lblWork = new System.Windows.Forms.Label();
            this.txtWork = new System.Windows.Forms.TextBox();
            this.lblMaterial = new System.Windows.Forms.Label();
            this.cbMaterial = new System.Windows.Forms.ComboBox();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvMaterials = new System.Windows.Forms.DataGridView();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = false;
            this.lblInfo.Location = new System.Drawing.Point(20, 12);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(620, 40);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "";
            // 
            // lblCause
            // 
            this.lblCause.AutoSize = true;
            this.lblCause.Location = new System.Drawing.Point(20, 63);
            this.lblCause.Name = "lblCause";
            this.lblCause.Size = new System.Drawing.Size(103, 15);
            this.lblCause.TabIndex = 1;
            this.lblCause.Text = "Причина аварии *";
            // 
            // txtCause
            // 
            this.txtCause.MaxLength = 200;
            this.txtCause.Location = new System.Drawing.Point(190, 60);
            this.txtCause.Name = "txtCause";
            this.txtCause.Size = new System.Drawing.Size(450, 23);
            this.txtCause.TabIndex = 2;
            // 
            // lblWork
            // 
            this.lblWork.AutoSize = true;
            this.lblWork.Location = new System.Drawing.Point(20, 103);
            this.lblWork.Name = "lblWork";
            this.lblWork.Size = new System.Drawing.Size(133, 15);
            this.lblWork.TabIndex = 3;
            this.lblWork.Text = "Выполненные работы *";
            // 
            // txtWork
            // 
            this.txtWork.Multiline = true;
            this.txtWork.MaxLength = 300;
            this.txtWork.Location = new System.Drawing.Point(190, 100);
            this.txtWork.Name = "txtWork";
            this.txtWork.Size = new System.Drawing.Size(450, 70);
            this.txtWork.TabIndex = 4;
            // 
            // lblMaterial
            // 
            this.lblMaterial.AutoSize = true;
            this.lblMaterial.Location = new System.Drawing.Point(20, 193);
            this.lblMaterial.Name = "lblMaterial";
            this.lblMaterial.Size = new System.Drawing.Size(52, 15);
            this.lblMaterial.TabIndex = 5;
            this.lblMaterial.Text = "Материал";
            // 
            // cbMaterial
            // 
            this.cbMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMaterial.FormattingEnabled = true;
            this.cbMaterial.Location = new System.Drawing.Point(190, 190);
            this.cbMaterial.Name = "cbMaterial";
            this.cbMaterial.Size = new System.Drawing.Size(260, 23);
            this.cbMaterial.TabIndex = 6;
            // 
            // numQty
            // 
            this.numQty.DecimalPlaces = 2;
            this.numQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0});
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 131072});
            this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0});
            this.numQty.Location = new System.Drawing.Point(460, 190);
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(90, 23);
            this.numQty.TabIndex = 7;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(560, 188);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 28);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.Windows.Forms.EventHandler(this.btnAdd_Click);
            // 
            // dgvMaterials
            // 
            this.dgvMaterials.AllowUserToAddRows = false;
            this.dgvMaterials.AllowUserToDeleteRows = false;
            this.dgvMaterials.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaterials.BackgroundColor = System.Drawing.Color.White;
            this.dgvMaterials.MultiSelect = false;
            this.dgvMaterials.ReadOnly = true;
            this.dgvMaterials.RowHeadersVisible = false;
            this.dgvMaterials.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaterials.Location = new System.Drawing.Point(20, 230);
            this.dgvMaterials.Name = "dgvMaterials";
            this.dgvMaterials.Size = new System.Drawing.Size(620, 250);
            this.dgvMaterials.TabIndex = 9;
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(20, 490);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(190, 30);
            this.btnRemove.TabIndex = 10;
            this.btnRemove.Text = "Удалить выбранный";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.Windows.Forms.EventHandler(this.btnRemove_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(370, 545);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(150, 32);
            this.btnOk.TabIndex = 11;
            this.btnOk.Text = "Закрыть аварию";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.Windows.Forms.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(530, 545);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 32);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.Windows.Forms.EventHandler(this.btnCancel_Click);
            // 
            // CloseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(660, 595);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblCause);
            this.Controls.Add(this.txtCause);
            this.Controls.Add(this.lblWork);
            this.Controls.Add(this.txtWork);
            this.Controls.Add(this.lblMaterial);
            this.Controls.Add(this.cbMaterial);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvMaterials);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CloseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Закрытие аварии — акт аварийного ремонта";
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblCause;
        private System.Windows.Forms.TextBox txtCause;
        private System.Windows.Forms.Label lblWork;
        private System.Windows.Forms.TextBox txtWork;
        private System.Windows.Forms.Label lblMaterial;
        private System.Windows.Forms.ComboBox cbMaterial;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvMaterials;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
