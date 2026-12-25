#nullable disable
namespace ReuEmergency
{
    partial class MainForm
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
            this.groupUser = new System.Windows.Forms.GroupBox();
            this.lblUserCaption = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblRoleCaption = new System.Windows.Forms.Label();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.lblRoleInfoCaption = new System.Windows.Forms.Label();
            this.txtRoleInfo = new System.Windows.Forms.TextBox();
            this.groupMenu = new System.Windows.Forms.GroupBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnJournal = new System.Windows.Forms.Button();
            this.btnAssign = new System.Windows.Forms.Button();
            this.btnWork = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnActs = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupUser.SuspendLayout();
            this.groupMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupUser
            // 
            this.groupUser.Controls.Add(this.lblUserCaption);
            this.groupUser.Controls.Add(this.txtUser);
            this.groupUser.Controls.Add(this.lblRoleCaption);
            this.groupUser.Controls.Add(this.txtRole);
            this.groupUser.Controls.Add(this.lblRoleInfoCaption);
            this.groupUser.Controls.Add(this.txtRoleInfo);
            this.groupUser.Location = new System.Drawing.Point(15, 12);
            this.groupUser.Name = "groupUser";
            this.groupUser.Size = new System.Drawing.Size(750, 190);
            this.groupUser.TabIndex = 0;
            this.groupUser.Text = "Текущий пользователь";
            // 
            // lblUserCaption
            // 
            this.lblUserCaption.AutoSize = true;
            this.lblUserCaption.Location = new System.Drawing.Point(15, 29);
            this.lblUserCaption.Name = "lblUserCaption";
            this.lblUserCaption.Size = new System.Drawing.Size(75, 15);
            this.lblUserCaption.TabIndex = 1;
            this.lblUserCaption.Text = "Пользователь:";
            // 
            // txtUser
            // 
            this.txtUser.ReadOnly = true;
            this.txtUser.Location = new System.Drawing.Point(140, 25);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(590, 23);
            this.txtUser.TabIndex = 2;
            // 
            // lblRoleCaption
            // 
            this.lblRoleCaption.AutoSize = true;
            this.lblRoleCaption.Location = new System.Drawing.Point(15, 64);
            this.lblRoleCaption.Name = "lblRoleCaption";
            this.lblRoleCaption.Size = new System.Drawing.Size(34, 15);
            this.lblRoleCaption.TabIndex = 3;
            this.lblRoleCaption.Text = "Роль:";
            // 
            // txtRole
            // 
            this.txtRole.ReadOnly = true;
            this.txtRole.Font = new System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.txtRole.Location = new System.Drawing.Point(140, 60);
            this.txtRole.Name = "txtRole";
            this.txtRole.Size = new System.Drawing.Size(590, 23);
            this.txtRole.TabIndex = 4;
            // 
            // lblRoleInfoCaption
            // 
            this.lblRoleInfoCaption.AutoSize = true;
            this.lblRoleInfoCaption.Location = new System.Drawing.Point(15, 99);
            this.lblRoleInfoCaption.Name = "lblRoleInfoCaption";
            this.lblRoleInfoCaption.Size = new System.Drawing.Size(110, 15);
            this.lblRoleInfoCaption.TabIndex = 5;
            this.lblRoleInfoCaption.Text = "Доступные функции:";
            // 
            // txtRoleInfo
            // 
            this.txtRoleInfo.Multiline = true;
            this.txtRoleInfo.ReadOnly = true;
            this.txtRoleInfo.Location = new System.Drawing.Point(140, 95);
            this.txtRoleInfo.Name = "txtRoleInfo";
            this.txtRoleInfo.Size = new System.Drawing.Size(590, 80);
            this.txtRoleInfo.TabIndex = 6;
            // 
            // groupMenu
            // 
            this.groupMenu.Controls.Add(this.btnRegister);
            this.groupMenu.Controls.Add(this.btnJournal);
            this.groupMenu.Controls.Add(this.btnAssign);
            this.groupMenu.Controls.Add(this.btnWork);
            this.groupMenu.Controls.Add(this.btnClose);
            this.groupMenu.Controls.Add(this.btnActs);
            this.groupMenu.Controls.Add(this.btnReport);
            this.groupMenu.Controls.Add(this.btnExit);
            this.groupMenu.Location = new System.Drawing.Point(15, 215);
            this.groupMenu.Name = "groupMenu";
            this.groupMenu.Size = new System.Drawing.Size(750, 270);
            this.groupMenu.TabIndex = 7;
            this.groupMenu.Text = "Функции системы (кнопки чужих ролей заблокированы)";
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(15, 30);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(350, 44);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "Регистрация аварии";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.Windows.Forms.EventHandler(this.btnRegister_Click);
            // 
            // btnJournal
            // 
            this.btnJournal.Location = new System.Drawing.Point(385, 30);
            this.btnJournal.Name = "btnJournal";
            this.btnJournal.Size = new System.Drawing.Size(350, 44);
            this.btnJournal.TabIndex = 9;
            this.btnJournal.Text = "Журнал аварий";
            this.btnJournal.UseVisualStyleBackColor = true;
            this.btnJournal.Click += new System.Windows.Forms.EventHandler(this.btnJournal_Click);
            // 
            // btnAssign
            // 
            this.btnAssign.Location = new System.Drawing.Point(15, 90);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(350, 44);
            this.btnAssign.TabIndex = 10;
            this.btnAssign.Text = "Назначение исполнителя";
            this.btnAssign.UseVisualStyleBackColor = true;
            this.btnAssign.Click += new System.Windows.Forms.EventHandler(this.btnAssign_Click);
            // 
            // btnWork
            // 
            this.btnWork.Location = new System.Drawing.Point(385, 90);
            this.btnWork.Name = "btnWork";
            this.btnWork.Size = new System.Drawing.Size(350, 44);
            this.btnWork.TabIndex = 11;
            this.btnWork.Text = "Мои аварии (выполнение)";
            this.btnWork.UseVisualStyleBackColor = true;
            this.btnWork.Click += new System.Windows.Forms.EventHandler(this.btnWork_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(15, 150);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(350, 44);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Закрытие аварии (акт)";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.Windows.Forms.EventHandler(this.btnClose_Click);
            // 
            // btnActs
            // 
            this.btnActs.Location = new System.Drawing.Point(385, 150);
            this.btnActs.Name = "btnActs";
            this.btnActs.Size = new System.Drawing.Size(350, 44);
            this.btnActs.TabIndex = 13;
            this.btnActs.Text = "Просмотр актов";
            this.btnActs.UseVisualStyleBackColor = true;
            this.btnActs.Click += new System.Windows.Forms.EventHandler(this.btnActs_Click);
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(15, 210);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(350, 44);
            this.btnReport.TabIndex = 14;
            this.btnReport.Text = "Отчёт руководителя";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.Windows.Forms.EventHandler(this.btnReport_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(385, 210);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(350, 44);
            this.btnExit.TabIndex = 15;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.Windows.Forms.EventHandler(this.btnExit_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.groupUser);
            this.Controls.Add(this.groupMenu);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главная кнопочная форма — учёт аварийных ремонтов";
            this.groupUser.ResumeLayout(false);
            this.groupMenu.ResumeLayout(false);
            this.groupUser.PerformLayout();
            this.groupMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupUser;
        private System.Windows.Forms.Label lblUserCaption;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblRoleCaption;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.Label lblRoleInfoCaption;
        private System.Windows.Forms.TextBox txtRoleInfo;
        private System.Windows.Forms.GroupBox groupMenu;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnJournal;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Button btnWork;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnActs;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnExit;
    }
}
