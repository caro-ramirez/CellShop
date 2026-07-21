namespace CellShop
{
    partial class CargarIdioma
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
            this.btnBorrarIdioma = new System.Windows.Forms.Button();
            this.btnEditarIdioma = new System.Windows.Forms.Button();
            this.btnAgregarIdioma = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtNombreIdioma = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblNombreIdioma = new System.Windows.Forms.Label();
            this.lblIdiomaDesc = new System.Windows.Forms.Label();
            this.lblTraducciones = new System.Windows.Forms.Label();
            this.lblIdiomaATraducir = new System.Windows.Forms.Label();
            this.cmbIdiomaTraducir = new System.Windows.Forms.ComboBox();
            this.dataGridViewTraducciones = new System.Windows.Forms.DataGridView();
            this.txtTraduccion = new System.Windows.Forms.TextBox();
            this.btnTraducir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTraducciones)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBorrarIdioma
            // 
            this.btnBorrarIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrarIdioma.Location = new System.Drawing.Point(529, 225);
            this.btnBorrarIdioma.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrarIdioma.Name = "btnBorrarIdioma";
            this.btnBorrarIdioma.Size = new System.Drawing.Size(199, 40);
            this.btnBorrarIdioma.TabIndex = 45;
            this.btnBorrarIdioma.Tag = "CARGARIDIOMA_BTN_BORRAR";
            this.btnBorrarIdioma.Text = "Borrar Idioma";
            this.btnBorrarIdioma.UseVisualStyleBackColor = true;
            this.btnBorrarIdioma.Click += new System.EventHandler(this.btnBorrarIdioma_Click);
            // 
            // btnEditarIdioma
            // 
            this.btnEditarIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarIdioma.Location = new System.Drawing.Point(529, 176);
            this.btnEditarIdioma.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditarIdioma.Name = "btnEditarIdioma";
            this.btnEditarIdioma.Size = new System.Drawing.Size(199, 40);
            this.btnEditarIdioma.TabIndex = 44;
            this.btnEditarIdioma.Tag = "CARGARIDIOMA_BTN_EDITAR";
            this.btnEditarIdioma.Text = "Editar Nombre del Idioma";
            this.btnEditarIdioma.UseVisualStyleBackColor = true;
            this.btnEditarIdioma.Click += new System.EventHandler(this.btnEditarIdioma_Click);
            // 
            // btnAgregarIdioma
            // 
            this.btnAgregarIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarIdioma.Location = new System.Drawing.Point(529, 130);
            this.btnAgregarIdioma.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarIdioma.Name = "btnAgregarIdioma";
            this.btnAgregarIdioma.Size = new System.Drawing.Size(199, 38);
            this.btnAgregarIdioma.TabIndex = 43;
            this.btnAgregarIdioma.Tag = "CARGARIDIOMA_BTN_AGREGAR";
            this.btnAgregarIdioma.Text = "Agregar Idioma";
            this.btnAgregarIdioma.UseVisualStyleBackColor = true;
            this.btnAgregarIdioma.Click += new System.EventHandler(this.btnAgregarIdioma_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 13);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(499, 252);
            this.dataGridView1.TabIndex = 42;
            // 
            // txtNombreIdioma
            // 
            this.txtNombreIdioma.Location = new System.Drawing.Point(529, 38);
            this.txtNombreIdioma.Name = "txtNombreIdioma";
            this.txtNombreIdioma.Size = new System.Drawing.Size(300, 22);
            this.txtNombreIdioma.TabIndex = 46;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(530, 101);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(300, 22);
            this.txtDescripcion.TabIndex = 47;
            // 
            // lblNombreIdioma
            // 
            this.lblNombreIdioma.AutoSize = true;
            this.lblNombreIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreIdioma.Location = new System.Drawing.Point(526, 13);
            this.lblNombreIdioma.Name = "lblNombreIdioma";
            this.lblNombreIdioma.Size = new System.Drawing.Size(57, 22);
            this.lblNombreIdioma.TabIndex = 48;
            this.lblNombreIdioma.Tag = "CARGARIDIOMA_LBL_NOMBRE";
            this.lblNombreIdioma.Text = "Idioma:";
            // 
            // lblIdiomaDesc
            // 
            this.lblIdiomaDesc.AutoSize = true;
            this.lblIdiomaDesc.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdiomaDesc.Location = new System.Drawing.Point(526, 71);
            this.lblIdiomaDesc.Name = "lblIdiomaDesc";
            this.lblIdiomaDesc.Size = new System.Drawing.Size(84, 22);
            this.lblIdiomaDesc.TabIndex = 49;
            this.lblIdiomaDesc.Tag = "CARGARIDIOMA_LBL_DESC";
            this.lblIdiomaDesc.Text = "Descripcion";
            // 
            // lblTraducciones
            // 
            this.lblTraducciones.AutoSize = true;
            this.lblTraducciones.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTraducciones.Location = new System.Drawing.Point(12, 289);
            this.lblTraducciones.Name = "lblTraducciones";
            this.lblTraducciones.Size = new System.Drawing.Size(198, 19);
            this.lblTraducciones.TabIndex = 50;
            this.lblTraducciones.Tag = "CARGARIDIOMA_LBL_TRADUCCIONES";
            this.lblTraducciones.Text = "Traducciones del idioma";
            // 
            // lblIdiomaATraducir
            // 
            this.lblIdiomaATraducir.AutoSize = true;
            this.lblIdiomaATraducir.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdiomaATraducir.Location = new System.Drawing.Point(12, 322);
            this.lblIdiomaATraducir.Name = "lblIdiomaATraducir";
            this.lblIdiomaATraducir.Size = new System.Drawing.Size(57, 22);
            this.lblIdiomaATraducir.TabIndex = 51;
            this.lblIdiomaATraducir.Tag = "CARGARIDIOMA_LBL_IDIOMA_A_TRADUCIR";
            this.lblIdiomaATraducir.Text = "Idioma:";
            // 
            // cmbIdiomaTraducir
            // 
            this.cmbIdiomaTraducir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdiomaTraducir.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbIdiomaTraducir.FormattingEnabled = true;
            this.cmbIdiomaTraducir.Location = new System.Drawing.Point(75, 319);
            this.cmbIdiomaTraducir.Name = "cmbIdiomaTraducir";
            this.cmbIdiomaTraducir.Size = new System.Drawing.Size(250, 30);
            this.cmbIdiomaTraducir.TabIndex = 52;
            this.cmbIdiomaTraducir.SelectedIndexChanged += new System.EventHandler(this.cmbIdiomaTraducir_SelectedIndexChanged);
            // 
            // dataGridViewTraducciones
            // 
            this.dataGridViewTraducciones.AllowUserToAddRows = false;
            this.dataGridViewTraducciones.AllowUserToDeleteRows = false;
            this.dataGridViewTraducciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTraducciones.Location = new System.Drawing.Point(13, 356);
            this.dataGridViewTraducciones.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewTraducciones.MultiSelect = false;
            this.dataGridViewTraducciones.Name = "dataGridViewTraducciones";
            this.dataGridViewTraducciones.ReadOnly = true;
            this.dataGridViewTraducciones.RowHeadersWidth = 51;
            this.dataGridViewTraducciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewTraducciones.Size = new System.Drawing.Size(1315, 300);
            this.dataGridViewTraducciones.TabIndex = 53;
            this.dataGridViewTraducciones.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewTraducciones_CellClick);
            // 
            // txtTraduccion
            // 
            this.txtTraduccion.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTraduccion.Location = new System.Drawing.Point(13, 682);
            this.txtTraduccion.Name = "txtTraduccion";
            this.txtTraduccion.Size = new System.Drawing.Size(1000, 27);
            this.txtTraduccion.TabIndex = 54;
            // 
            // btnTraducir
            // 
            this.btnTraducir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(156)))), ((int)(((byte)(207)))));
            this.btnTraducir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraducir.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraducir.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnTraducir.Location = new System.Drawing.Point(1024, 674);
            this.btnTraducir.Margin = new System.Windows.Forms.Padding(4);
            this.btnTraducir.Name = "btnTraducir";
            this.btnTraducir.Size = new System.Drawing.Size(303, 44);
            this.btnTraducir.TabIndex = 55;
            this.btnTraducir.Tag = "MODIDIOMA_BTN_EDITAR_TRAD";
            this.btnTraducir.Text = "Traducir";
            this.btnTraducir.UseVisualStyleBackColor = false;
            this.btnTraducir.Click += new System.EventHandler(this.btnTraducir_Click);
            // 
            // CargarIdioma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 739);
            this.Controls.Add(this.btnTraducir);
            this.Controls.Add(this.txtTraduccion);
            this.Controls.Add(this.dataGridViewTraducciones);
            this.Controls.Add(this.cmbIdiomaTraducir);
            this.Controls.Add(this.lblIdiomaATraducir);
            this.Controls.Add(this.lblTraducciones);
            this.Controls.Add(this.lblIdiomaDesc);
            this.Controls.Add(this.lblNombreIdioma);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.txtNombreIdioma);
            this.Controls.Add(this.btnBorrarIdioma);
            this.Controls.Add(this.btnEditarIdioma);
            this.Controls.Add(this.btnAgregarIdioma);
            this.Controls.Add(this.dataGridView1);
            this.Name = "CargarIdioma";
            this.Text = "CargarIdioma";
            this.Load += new System.EventHandler(this.CargarIdioma_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTraducciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBorrarIdioma;
        private System.Windows.Forms.Button btnEditarIdioma;
        private System.Windows.Forms.Button btnAgregarIdioma;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtNombreIdioma;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblNombreIdioma;
        private System.Windows.Forms.Label lblIdiomaDesc;
        private System.Windows.Forms.Label lblTraducciones;
        private System.Windows.Forms.Label lblIdiomaATraducir;
        private System.Windows.Forms.ComboBox cmbIdiomaTraducir;
        private System.Windows.Forms.DataGridView dataGridViewTraducciones;
        private System.Windows.Forms.TextBox txtTraduccion;
        private System.Windows.Forms.Button btnTraducir;
    }
}