#nullable disable
namespace ReuEmergency
{
    partial class EmergencyForm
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
            this.lblHouse = new System.Windows.Forms.Label();
            this.cbHouse = new System.Windows.Forms.ComboBox();
            this.lblResident = new System.Windows.Forms.Label();
            this.cbResident = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.lblPlace = new System.Windows.Forms.Label();
            this.txtPlace = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHouse
            // 
            this.lblHouse.AutoSize = true;
            this.lblHouse.Location = new System.Drawing.Point(20, 23);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(31, 15);
            this.lblHouse.TabIndex = 0;
            this.lblHouse.Text = "Дом *";
            // 
            // cbHouse
            // 
            this.cbHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHouse.FormattingEnabled = true;
            this.cbHouse.Location = new System.Drawing.Point(160, 20);
            this.cbHouse.Name = "cbHouse";
            this.cbHouse.Size = new System.Drawing.Size(400, 23);
            this.cbHouse.TabIndex = 1;
            // 
            // lblResident
            // 
            this.lblResident.AutoSize = true;
            this.lblResident.Location = new System.Drawing.Point(20, 63);
            this.lblResident.Name = "lblResident";
            this.lblResident.Size = new System.Drawing.Size(60, 15);
            this.lblResident.TabIndex = 2;
            this.lblResident.Text = "Заявитель";
            // 
            // cbResident
            // 
            this.cbResident.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbResident.FormattingEnabled = true;
            this.cbResident.Location = new System.Drawing.Point(160, 60);
            this.cbResident.Name = "cbResident";
            this.cbResident.Size = new System.Drawing.Size(400, 23);
            this.cbResident.TabIndex = 3;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(20, 103);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(78, 15);
            this.lblType.TabIndex = 4;
            this.lblType.Text = "Вид аварии *";
            // 
            // cbType
            // 
            this.cbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbType.FormattingEnabled = true;
            this.cbType.Location = new System.Drawing.Point(160, 100);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(400, 23);
            this.cbType.TabIndex = 5;
            // 
            // lblPlace
            // 
            this.lblPlace.AutoSize = true;
            this.lblPlace.Location = new System.Drawing.Point(20, 143);
            this.lblPlace.Name = "lblPlace";
            this.lblPlace.Size = new System.Drawing.Size(52, 15);
            this.lblPlace.TabIndex = 6;
            this.lblPlace.Text = "Место *";
            // 
            // txtPlace
            // 
            this.txtPlace.MaxLength = 100;
            this.txtPlace.Location = new System.Drawing.Point(160, 140);
            this.txtPlace.Name = "txtPlace";
            this.txtPlace.Size = new System.Drawing.Size(400, 23);
            this.txtPlace.TabIndex = 7;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(20, 183);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(68, 15);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Описание *";
            // 
            // txtDescription
            // 
            this.txtDescription.Multiline = true;
            this.txtDescription.MaxLength = 500;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Location = new System.Drawing.Point(160, 180);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(400, 120);
            this.txtDescription.TabIndex = 9;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Location = new System.Drawing.Point(20, 315);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(540, 36);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "Срок устранения рассчитывается автоматически по нормативу вида аварии. Поля, отмеченные *, обязательны.";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(300, 385);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(150, 32);
            this.btnOk.TabIndex = 11;
            this.btnOk.Text = "Зарегистрировать";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.Windows.Forms.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(460, 385);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.Windows.Forms.EventHandler(this.btnCancel_Click);
            // 
            // EmergencyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(580, 435);
            this.Controls.Add(this.lblHouse);
            this.Controls.Add(this.cbHouse);
            this.Controls.Add(this.lblResident);
            this.Controls.Add(this.cbResident);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cbType);
            this.Controls.Add(this.lblPlace);
            this.Controls.Add(this.txtPlace);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmergencyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Новая авария";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.ComboBox cbHouse;
        private System.Windows.Forms.Label lblResident;
        private System.Windows.Forms.ComboBox cbResident;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cbType;
        private System.Windows.Forms.Label lblPlace;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
