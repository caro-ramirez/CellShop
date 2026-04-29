namespace CellShop
{
    partial class frm_GestionRoles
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
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.btnNuevoPermiso = new System.Windows.Forms.Button();
            this.txtPermiso = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridPermisos = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridRoles = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtIDRol = new System.Windows.Forms.TextBox();
            this.txtRol = new System.Windows.Forms.TextBox();
            this.btnnuevoRol = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtAddRol = new System.Windows.Forms.TextBox();
            this.txtAddPermiso = new System.Windows.Forms.TextBox();
            this.btnAgregarPermiso = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtUserRol = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPermisos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRoles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(767, 32);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(269, 406);
            this.treeView1.TabIndex = 8;
            // 
            // btnNuevoPermiso
            // 
            this.btnNuevoPermiso.Enabled = false;
            this.btnNuevoPermiso.Location = new System.Drawing.Point(12, 96);
            this.btnNuevoPermiso.Name = "btnNuevoPermiso";
            this.btnNuevoPermiso.Size = new System.Drawing.Size(100, 20);
            this.btnNuevoPermiso.TabIndex = 22;
            this.btnNuevoPermiso.Tag = "233";
            this.btnNuevoPermiso.Text = "Nuevo Permiso";
            this.btnNuevoPermiso.UseVisualStyleBackColor = true;
            this.btnNuevoPermiso.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtPermiso
            // 
            this.txtPermiso.Enabled = false;
            this.txtPermiso.Location = new System.Drawing.Point(12, 32);
            this.txtPermiso.Name = "txtPermiso";
            this.txtPermiso.Size = new System.Drawing.Size(100, 20);
            this.txtPermiso.TabIndex = 23;
            // 
            // txtID
            // 
            this.txtID.Enabled = false;
            this.txtID.Location = new System.Drawing.Point(12, 70);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 20);
            this.txtID.TabIndex = 24;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 25;
            this.label1.Tag = "231";
            this.label1.Text = "Nombre Permiso";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 26;
            this.label2.Tag = "232";
            this.label2.Text = "ID Permiso";
            // 
            // dataGridPermisos
            // 
            this.dataGridPermisos.AllowUserToAddRows = false;
            this.dataGridPermisos.AllowUserToDeleteRows = false;
            this.dataGridPermisos.AllowUserToOrderColumns = true;
            this.dataGridPermisos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridPermisos.Location = new System.Drawing.Point(69, 183);
            this.dataGridPermisos.Name = "dataGridPermisos";
            this.dataGridPermisos.ReadOnly = true;
            this.dataGridPermisos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridPermisos.Size = new System.Drawing.Size(129, 255);
            this.dataGridPermisos.TabIndex = 27;
            this.dataGridPermisos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPermisos_CellClick);
            this.dataGridPermisos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPermisos_CellContentClick);
            this.dataGridPermisos.Click += new System.EventHandler(this.dataGridPermisos_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(72, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 28;
            this.label3.Tag = "243";
            this.label3.Text = "Permisos";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(227, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 35;
            this.label4.Tag = "244";
            this.label4.Text = "Roles";
            // 
            // dataGridRoles
            // 
            this.dataGridRoles.AllowUserToAddRows = false;
            this.dataGridRoles.AllowUserToDeleteRows = false;
            this.dataGridRoles.AllowUserToOrderColumns = true;
            this.dataGridRoles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridRoles.Location = new System.Drawing.Point(230, 183);
            this.dataGridRoles.Name = "dataGridRoles";
            this.dataGridRoles.ReadOnly = true;
            this.dataGridRoles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridRoles.Size = new System.Drawing.Size(129, 255);
            this.dataGridRoles.TabIndex = 34;
            this.dataGridRoles.CellBorderStyleChanged += new System.EventHandler(this.dataGridRoles_CellBorderStyleChanged);
            this.dataGridRoles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridRoles_CellClick);
            this.dataGridRoles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridRoles_CellContentClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(173, 55);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 33;
            this.label5.Tag = "235";
            this.label5.Text = "ID Rol";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(171, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 32;
            this.label6.Tag = "234";
            this.label6.Text = "Nombre Rol";
            // 
            // txtIDRol
            // 
            this.txtIDRol.Location = new System.Drawing.Point(173, 70);
            this.txtIDRol.Name = "txtIDRol";
            this.txtIDRol.Size = new System.Drawing.Size(100, 20);
            this.txtIDRol.TabIndex = 31;
            // 
            // txtRol
            // 
            this.txtRol.Location = new System.Drawing.Point(173, 32);
            this.txtRol.Name = "txtRol";
            this.txtRol.Size = new System.Drawing.Size(100, 20);
            this.txtRol.TabIndex = 30;
            // 
            // btnnuevoRol
            // 
            this.btnnuevoRol.Location = new System.Drawing.Point(173, 96);
            this.btnnuevoRol.Name = "btnnuevoRol";
            this.btnnuevoRol.Size = new System.Drawing.Size(100, 20);
            this.btnnuevoRol.TabIndex = 29;
            this.btnnuevoRol.Tag = "236";
            this.btnnuevoRol.Text = "Nuevo Rol";
            this.btnnuevoRol.UseVisualStyleBackColor = true;
            this.btnnuevoRol.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(764, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(150, 13);
            this.label7.TabIndex = 36;
            this.label7.Tag = "246";
            this.label7.Text = "Jerarquía de Roles y Permisos";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(322, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 13);
            this.label8.TabIndex = 41;
            this.label8.Tag = "237";
            this.label8.Text = "ID Rol";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(320, 56);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 13);
            this.label9.TabIndex = 40;
            this.label9.Tag = "238";
            this.label9.Text = "ID Permiso";
            // 
            // txtAddRol
            // 
            this.txtAddRol.Location = new System.Drawing.Point(322, 32);
            this.txtAddRol.Name = "txtAddRol";
            this.txtAddRol.Size = new System.Drawing.Size(100, 20);
            this.txtAddRol.TabIndex = 39;
            // 
            // txtAddPermiso
            // 
            this.txtAddPermiso.Location = new System.Drawing.Point(322, 72);
            this.txtAddPermiso.Name = "txtAddPermiso";
            this.txtAddPermiso.Size = new System.Drawing.Size(100, 20);
            this.txtAddPermiso.TabIndex = 38;
            // 
            // btnAgregarPermiso
            // 
            this.btnAgregarPermiso.Location = new System.Drawing.Point(322, 96);
            this.btnAgregarPermiso.Name = "btnAgregarPermiso";
            this.btnAgregarPermiso.Size = new System.Drawing.Size(100, 20);
            this.btnAgregarPermiso.TabIndex = 37;
            this.btnAgregarPermiso.Tag = "239";
            this.btnAgregarPermiso.Text = "Agregar Permiso";
            this.btnAgregarPermiso.UseVisualStyleBackColor = true;
            this.btnAgregarPermiso.Click += new System.EventHandler(this.button3_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(505, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(37, 13);
            this.label11.TabIndex = 49;
            this.label11.Tag = "240";
            this.label11.Text = "ID Rol";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(503, 56);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(43, 13);
            this.label12.TabIndex = 48;
            this.label12.Tag = "241";
            this.label12.Text = "Usuario";
            // 
            // txtUserRol
            // 
            this.txtUserRol.Location = new System.Drawing.Point(505, 32);
            this.txtUserRol.Name = "txtUserRol";
            this.txtUserRol.Size = new System.Drawing.Size(100, 20);
            this.txtUserRol.TabIndex = 47;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(505, 72);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(100, 20);
            this.txtUsername.TabIndex = 46;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(505, 96);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 20);
            this.button1.TabIndex = 45;
            this.button1.Tag = "242";
            this.button1.Text = "Asignar Rol";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(502, 167);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(48, 13);
            this.label13.TabIndex = 51;
            this.label13.Tag = "245";
            this.label13.Text = "Usuarios";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AllowUserToOrderColumns = true;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(505, 183);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView2.Size = new System.Drawing.Size(197, 255);
            this.dataGridView2.TabIndex = 50;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel1.Location = new System.Drawing.Point(6, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(430, 434);
            this.panel1.TabIndex = 52;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel2.Location = new System.Drawing.Point(477, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(243, 434);
            this.panel2.TabIndex = 53;
            // 
            // frm_GestionRoles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 450);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtUserRol);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtAddRol);
            this.Controls.Add(this.txtAddPermiso);
            this.Controls.Add(this.btnAgregarPermiso);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dataGridRoles);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtIDRol);
            this.Controls.Add(this.txtRol);
            this.Controls.Add(this.btnnuevoRol);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridPermisos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.txtPermiso);
            this.Controls.Add(this.btnNuevoPermiso);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "frm_GestionRoles";
            this.Load += new System.EventHandler(this.frm_GestionRoles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPermisos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRoles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Button btnNuevoPermiso;
        private System.Windows.Forms.TextBox txtPermiso;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridPermisos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridRoles;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtIDRol;
        private System.Windows.Forms.TextBox txtRol;
        private System.Windows.Forms.Button btnnuevoRol;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAddRol;
        private System.Windows.Forms.TextBox txtAddPermiso;
        private System.Windows.Forms.Button btnAgregarPermiso;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtUserRol;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}