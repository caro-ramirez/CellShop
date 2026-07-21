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
            this.lblRolPadre = new System.Windows.Forms.Label();
            this.cmbRolPadre = new System.Windows.Forms.ComboBox();
            this.btnAsignarRolPadre = new System.Windows.Forms.Button();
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
            this.cmbUserRol = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPermisos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRoles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(17, 549);
            this.treeView1.Margin = new System.Windows.Forms.Padding(4);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(1535, 243);
            this.treeView1.TabIndex = 8;
            // 
            // btnNuevoPermiso
            // 
            this.btnNuevoPermiso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(156)))), ((int)(((byte)(207)))));
            this.btnNuevoPermiso.Enabled = false;
            this.btnNuevoPermiso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoPermiso.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevoPermiso.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnNuevoPermiso.Location = new System.Drawing.Point(32, 122);
            this.btnNuevoPermiso.Margin = new System.Windows.Forms.Padding(4);
            this.btnNuevoPermiso.Name = "btnNuevoPermiso";
            this.btnNuevoPermiso.Size = new System.Drawing.Size(224, 35);
            this.btnNuevoPermiso.TabIndex = 22;
            this.btnNuevoPermiso.Tag = "233";
            this.btnNuevoPermiso.Text = "Nuevo Permiso";
            this.btnNuevoPermiso.UseVisualStyleBackColor = false;
            this.btnNuevoPermiso.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtPermiso
            // 
            this.txtPermiso.Enabled = false;
            this.txtPermiso.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPermiso.Location = new System.Drawing.Point(5, 31);
            this.txtPermiso.Margin = new System.Windows.Forms.Padding(4);
            this.txtPermiso.Name = "txtPermiso";
            this.txtPermiso.Size = new System.Drawing.Size(287, 27);
            this.txtPermiso.TabIndex = 23;
            // 
            // txtID
            // 
            this.txtID.Enabled = false;
            this.txtID.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(5, 87);
            this.txtID.Margin = new System.Windows.Forms.Padding(4);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(287, 27);
            this.txtID.TabIndex = 24;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 22);
            this.label1.TabIndex = 25;
            this.label1.Tag = "231";
            this.label1.Text = "Nombre Permiso";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 62);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 22);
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
            this.dataGridPermisos.Location = new System.Drawing.Point(9, 210);
            this.dataGridPermisos.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridPermisos.Name = "dataGridPermisos";
            this.dataGridPermisos.ReadOnly = true;
            this.dataGridPermisos.RowHeadersWidth = 51;
            this.dataGridPermisos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridPermisos.Size = new System.Drawing.Size(467, 185);
            this.dataGridPermisos.TabIndex = 27;
            this.dataGridPermisos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPermisos_CellClick);
            this.dataGridPermisos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPermisos_CellContentClick);
            this.dataGridPermisos.Click += new System.EventHandler(this.dataGridPermisos_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(5, 184);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 22);
            this.label3.TabIndex = 28;
            this.label3.Tag = "243";
            this.label3.Text = "Permisos";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(480, 184);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 22);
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
            this.dataGridRoles.Location = new System.Drawing.Point(484, 209);
            this.dataGridRoles.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridRoles.Name = "dataGridRoles";
            this.dataGridRoles.ReadOnly = true;
            this.dataGridRoles.RowHeadersWidth = 51;
            this.dataGridRoles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridRoles.Size = new System.Drawing.Size(469, 186);
            this.dataGridRoles.TabIndex = 34;
            this.dataGridRoles.CellBorderStyleChanged += new System.EventHandler(this.dataGridRoles_CellBorderStyleChanged);
            this.dataGridRoles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridRoles_CellClick);
            this.dataGridRoles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridRoles_CellContentClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(297, 62);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 22);
            this.label5.TabIndex = 33;
            this.label5.Tag = "235";
            this.label5.Text = "ID Rol";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(296, 6);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 22);
            this.label6.TabIndex = 32;
            this.label6.Tag = "234";
            this.label6.Text = "Nombre Rol";
            // 
            // txtIDRol
            // 
            this.txtIDRol.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDRol.Location = new System.Drawing.Point(300, 87);
            this.txtIDRol.Margin = new System.Windows.Forms.Padding(4);
            this.txtIDRol.Name = "txtIDRol";
            this.txtIDRol.Size = new System.Drawing.Size(299, 27);
            this.txtIDRol.TabIndex = 31;
            // 
            // txtRol
            // 
            this.txtRol.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRol.Location = new System.Drawing.Point(300, 31);
            this.txtRol.Margin = new System.Windows.Forms.Padding(4);
            this.txtRol.Name = "txtRol";
            this.txtRol.Size = new System.Drawing.Size(299, 27);
            this.txtRol.TabIndex = 30;
            //
            // lblRolPadre
            //
            this.lblRolPadre.AutoSize = true;
            this.lblRolPadre.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRolPadre.Location = new System.Drawing.Point(17, 429);
            this.lblRolPadre.Name = "lblRolPadre";
            this.lblRolPadre.Size = new System.Drawing.Size(130, 22);
            this.lblRolPadre.TabIndex = 32;
            this.lblRolPadre.Tag = "GESTROL_LBL_ROL_PADRE";
            this.lblRolPadre.Text = "Rol padre (opcional)";
            //
            // cmbRolPadre
            //
            this.cmbRolPadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRolPadre.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRolPadre.FormattingEnabled = true;
            this.cmbRolPadre.Location = new System.Drawing.Point(160, 426);
            this.cmbRolPadre.Name = "cmbRolPadre";
            this.cmbRolPadre.Size = new System.Drawing.Size(260, 29);
            this.cmbRolPadre.TabIndex = 33;
            //
            // btnAsignarRolPadre
            //
            this.btnAsignarRolPadre.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAsignarRolPadre.Location = new System.Drawing.Point(432, 423);
            this.btnAsignarRolPadre.Name = "btnAsignarRolPadre";
            this.btnAsignarRolPadre.Size = new System.Drawing.Size(430, 35);
            this.btnAsignarRolPadre.TabIndex = 34;
            this.btnAsignarRolPadre.Tag = "GESTROL_BTN_ASIGNAR_ROL_PADRE";
            this.btnAsignarRolPadre.Text = "Asignar Rol padre al Rol seleccionado en la grilla";
            this.btnAsignarRolPadre.UseVisualStyleBackColor = true;
            this.btnAsignarRolPadre.Click += new System.EventHandler(this.btnAsignarRolPadre_Click);
            // 
            // btnnuevoRol
            // 
            this.btnnuevoRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(156)))), ((int)(((byte)(207)))));
            this.btnnuevoRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnuevoRol.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnuevoRol.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnnuevoRol.Location = new System.Drawing.Point(331, 122);
            this.btnnuevoRol.Margin = new System.Windows.Forms.Padding(4);
            this.btnnuevoRol.Name = "btnnuevoRol";
            this.btnnuevoRol.Size = new System.Drawing.Size(234, 35);
            this.btnnuevoRol.TabIndex = 29;
            this.btnnuevoRol.Tag = "236";
            this.btnnuevoRol.Text = "Nuevo Rol";
            this.btnnuevoRol.UseVisualStyleBackColor = false;
            this.btnnuevoRol.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(9, 523);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(205, 22);
            this.label7.TabIndex = 36;
            this.label7.Tag = "246";
            this.label7.Text = "Jerarquía de Roles y Permisos";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(613, 6);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 22);
            this.label8.TabIndex = 41;
            this.label8.Tag = "237";
            this.label8.Text = "ID Rol";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(613, 62);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 22);
            this.label9.TabIndex = 40;
            this.label9.Tag = "238";
            this.label9.Text = "ID Permiso";
            // 
            // txtAddRol
            // 
            this.txtAddRol.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddRol.Location = new System.Drawing.Point(617, 31);
            this.txtAddRol.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddRol.Name = "txtAddRol";
            this.txtAddRol.Size = new System.Drawing.Size(336, 27);
            this.txtAddRol.TabIndex = 39;
            // 
            // txtAddPermiso
            // 
            this.txtAddPermiso.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddPermiso.Location = new System.Drawing.Point(617, 87);
            this.txtAddPermiso.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddPermiso.Name = "txtAddPermiso";
            this.txtAddPermiso.Size = new System.Drawing.Size(336, 27);
            this.txtAddPermiso.TabIndex = 38;
            // 
            // btnAgregarPermiso
            // 
            this.btnAgregarPermiso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(156)))), ((int)(((byte)(207)))));
            this.btnAgregarPermiso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarPermiso.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarPermiso.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAgregarPermiso.Location = new System.Drawing.Point(670, 122);
            this.btnAgregarPermiso.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarPermiso.Name = "btnAgregarPermiso";
            this.btnAgregarPermiso.Size = new System.Drawing.Size(236, 35);
            this.btnAgregarPermiso.TabIndex = 37;
            this.btnAgregarPermiso.Tag = "239";
            this.btnAgregarPermiso.Text = "Agregar Permiso";
            this.btnAgregarPermiso.UseVisualStyleBackColor = false;
            this.btnAgregarPermiso.Click += new System.EventHandler(this.button3_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(4, 6);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 22);
            this.label11.TabIndex = 49;
            this.label11.Tag = "240";
            this.label11.Text = "ID Rol";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(4, 61);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(59, 22);
            this.label12.TabIndex = 48;
            this.label12.Tag = "241";
            this.label12.Text = "Usuario";
            // 
            // txtUserRol
            // 
            this.txtUserRol.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserRol.Location = new System.Drawing.Point(8, 30);
            this.txtUserRol.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserRol.Name = "txtUserRol";
            this.txtUserRol.Size = new System.Drawing.Size(563, 27);
            this.txtUserRol.TabIndex = 47;
            this.txtUserRol.Visible = false;
            //
            // cmbUserRol
            //
            this.cmbUserRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserRol.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbUserRol.FormattingEnabled = true;
            this.cmbUserRol.Location = new System.Drawing.Point(8, 30);
            this.cmbUserRol.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUserRol.Name = "cmbUserRol";
            this.cmbUserRol.Size = new System.Drawing.Size(563, 29);
            this.cmbUserRol.TabIndex = 48;
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.Location = new System.Drawing.Point(8, 87);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(563, 27);
            this.txtUsername.TabIndex = 46;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(156)))), ((int)(((byte)(207)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(228, 122);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(149, 35);
            this.button1.TabIndex = 45;
            this.button1.Tag = "242";
            this.button1.Text = "Asignar Rol";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(15, 183);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(66, 22);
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
            this.dataGridView2.Location = new System.Drawing.Point(8, 209);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView2.Size = new System.Drawing.Size(563, 186);
            this.dataGridView2.TabIndex = 50;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.txtPermiso);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btnNuevoPermiso);
            this.panel1.Controls.Add(this.txtID);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtRol);
            this.panel1.Controls.Add(this.btnnuevoRol);
            this.panel1.Controls.Add(this.txtIDRol);
            this.panel1.Controls.Add(this.btnAgregarPermiso);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtAddPermiso);
            this.panel1.Controls.Add(this.dataGridRoles);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.dataGridPermisos);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtAddRol);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(8, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(957, 404);
            this.panel1.TabIndex = 52;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.dataGridView2);
            this.panel2.Controls.Add(this.txtUserRol);
            this.panel2.Controls.Add(this.cmbUserRol);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.txtUsername);
            this.panel2.Location = new System.Drawing.Point(973, 15);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(579, 404);
            this.panel2.TabIndex = 53;
            // 
            // frm_GestionRoles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1572, 805);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblRolPadre);
            this.Controls.Add(this.cmbRolPadre);
            this.Controls.Add(this.btnAsignarRolPadre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frm_GestionRoles";
            this.Load += new System.EventHandler(this.frm_GestionRoles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPermisos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRoles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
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
        private System.Windows.Forms.Label lblRolPadre;
        private System.Windows.Forms.ComboBox cmbRolPadre;
        private System.Windows.Forms.Button btnAsignarRolPadre;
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
        private System.Windows.Forms.ComboBox cmbUserRol;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}