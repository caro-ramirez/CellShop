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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBorrarIdioma
            // 
            this.btnBorrarIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrarIdioma.Location = new System.Drawing.Point(529, 417);
            this.btnBorrarIdioma.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrarIdioma.Name = "btnBorrarIdioma";
            this.btnBorrarIdioma.Size = new System.Drawing.Size(199, 53);
            this.btnBorrarIdioma.TabIndex = 45;
            this.btnBorrarIdioma.Text = "Borrar Idioma";
            this.btnBorrarIdioma.UseVisualStyleBackColor = true;
            this.btnBorrarIdioma.Click += new System.EventHandler(this.btnBorrarIdioma_Click);
            // 
            // btnEditarIdioma
            // 
            this.btnEditarIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarIdioma.Location = new System.Drawing.Point(529, 225);
            this.btnEditarIdioma.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditarIdioma.Name = "btnEditarIdioma";
            this.btnEditarIdioma.Size = new System.Drawing.Size(199, 55);
            this.btnEditarIdioma.TabIndex = 44;
            this.btnEditarIdioma.Text = "Editar Nombre del Idioma";
            this.btnEditarIdioma.UseVisualStyleBackColor = true;
            this.btnEditarIdioma.Click += new System.EventHandler(this.btnEditarIdioma_Click);
            // 
            // btnAgregarIdioma
            // 
            this.btnAgregarIdioma.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarIdioma.Location = new System.Drawing.Point(529, 155);
            this.btnAgregarIdioma.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarIdioma.Name = "btnAgregarIdioma";
            this.btnAgregarIdioma.Size = new System.Drawing.Size(199, 53);
            this.btnAgregarIdioma.TabIndex = 43;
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
            this.dataGridView1.Size = new System.Drawing.Size(499, 457);
            this.dataGridView1.TabIndex = 42;
            // 
            // txtNombreIdioma
            // 
            this.txtNombreIdioma.Location = new System.Drawing.Point(529, 43);
            this.txtNombreIdioma.Name = "txtNombreIdioma";
            this.txtNombreIdioma.Size = new System.Drawing.Size(300, 22);
            this.txtNombreIdioma.TabIndex = 46;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(529, 90);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(300, 22);
            this.txtDescripcion.TabIndex = 47;
            // 
            // lblNombreIdioma
            // 
            this.lblNombreIdioma.AutoSize = true;
            this.lblNombreIdioma.Location = new System.Drawing.Point(526, 24);
            this.lblNombreIdioma.Name = "lblNombreIdioma";
            this.lblNombreIdioma.Size = new System.Drawing.Size(51, 16);
            this.lblNombreIdioma.TabIndex = 48;
            this.lblNombreIdioma.Text = "Idioma:";
            // 
            // lblIdiomaDesc
            // 
            this.lblIdiomaDesc.AutoSize = true;
            this.lblIdiomaDesc.Location = new System.Drawing.Point(526, 71);
            this.lblIdiomaDesc.Name = "lblIdiomaDesc";
            this.lblIdiomaDesc.Size = new System.Drawing.Size(79, 16);
            this.lblIdiomaDesc.TabIndex = 49;
            this.lblIdiomaDesc.Text = "Descripcion";
            // 
            // CargarIdioma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.lblIdiomaDesc);
            this.Controls.Add(this.lblNombreIdioma);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.txtNombreIdioma);
            this.Controls.Add(this.btnBorrarIdioma);
            this.Controls.Add(this.btnEditarIdioma);
            this.Controls.Add(this.btnAgregarIdioma);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CargarIdioma";
            this.Text = "CargarIdioma";
            this.Load += new System.EventHandler(this.CargarIdioma_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
    }
}