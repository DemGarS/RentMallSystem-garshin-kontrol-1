namespace RentMallSystem
{
    partial class MenuForm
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnMalls = new System.Windows.Forms.Button();
            this.btnTenants = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblWelcome.Location = new System.Drawing.Point(55, 55);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(266, 32);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Добро пожаловать";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRole.Location = new System.Drawing.Point(55, 129);
            this.lblRole.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(77, 29);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Роль:";
            // 
            // btnMalls
            // 
            this.btnMalls.Location = new System.Drawing.Point(92, 222);
            this.btnMalls.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnMalls.Name = "btnMalls";
            this.btnMalls.Size = new System.Drawing.Size(275, 55);
            this.btnMalls.TabIndex = 2;
            this.btnMalls.Text = "Торговые центры";
            this.btnMalls.UseVisualStyleBackColor = true;
            this.btnMalls.Click += new System.EventHandler(this.btnMalls_Click);
            // 
            // btnTenants
            // 
            this.btnTenants.Location = new System.Drawing.Point(92, 295);
            this.btnTenants.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnTenants.Name = "btnTenants";
            this.btnTenants.Size = new System.Drawing.Size(275, 55);
            this.btnTenants.TabIndex = 3;
            this.btnTenants.Text = "Арендаторы";
            this.btnTenants.UseVisualStyleBackColor = true;
            this.btnTenants.Click += new System.EventHandler(this.btnTenants_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(92, 369);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(275, 55);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 517);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnTenants);
            this.Controls.Add(this.btnMalls);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.lblWelcome);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnMalls;
        private System.Windows.Forms.Button btnTenants;
        private System.Windows.Forms.Button btnLogout;
    }
}