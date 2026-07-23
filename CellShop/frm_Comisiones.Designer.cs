namespace CellShop
{
    partial class frm_Comisiones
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
            this.lblPeriodoTitulo = new System.Windows.Forms.Label();
            this.txtPeriodo = new System.Windows.Forms.TextBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.lblEscala = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnMarcarPagada = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPeriodoTitulo
            // 
            this.lblPeriodoTitulo.AutoSize = true;
            this.lblPeriodoTitulo.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPeriodoTitulo.Location = new System.Drawing.Point(27, 22);
            this.lblPeriodoTitulo.Name = "lblPeriodoTitulo";
            this.lblPeriodoTitulo.Size = new System.Drawing.Size(144, 22);
            this.lblPeriodoTitulo.TabIndex = 0;
            this.lblPeriodoTitulo.Text = "Periodo (YYYY-MM):";
            // 
            // txtPeriodo
            // 
            this.txtPeriodo.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPeriodo.Location = new System.Drawing.Point(190, 19);
            this.txtPeriodo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPeriodo.Name = "txtPeriodo";
            this.txtPeriodo.Size = new System.Drawing.Size(120, 27);
            this.txtPeriodo.TabIndex = 1;
            // 
            // btnGenerar
            // 
            this.btnGenerar.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerar.Location = new System.Drawing.Point(333, 15);
            this.btnGenerar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(200, 37);
            this.btnGenerar.TabIndex = 2;
            this.btnGenerar.Text = "Generar Liquidaciones";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // lblEscala
            // 
            this.lblEscala.AutoSize = true;
            this.lblEscala.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscala.Location = new System.Drawing.Point(27, 52);
            this.lblEscala.Name = "lblEscala";
            this.lblEscala.Size = new System.Drawing.Size(61, 22);
            this.lblEscala.TabIndex = 3;
            this.lblEscala.Text = "(escala)";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(31, 88);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(845, 320);
            this.dataGridView1.TabIndex = 4;
            // 
            // btnMarcarPagada
            // 
            this.btnMarcarPagada.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarcarPagada.Location = new System.Drawing.Point(31, 412);
            this.btnMarcarPagada.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMarcarPagada.Name = "btnMarcarPagada";
            this.btnMarcarPagada.Size = new System.Drawing.Size(220, 33);
            this.btnMarcarPagada.TabIndex = 5;
            this.btnMarcarPagada.Text = "Marcar como Pagada";
            this.btnMarcarPagada.UseVisualStyleBackColor = true;
            this.btnMarcarPagada.Click += new System.EventHandler(this.btnMarcarPagada_Click);
            // 
            // frm_Comisiones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 456);
            this.Controls.Add(this.btnMarcarPagada);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblEscala);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.txtPeriodo);
            this.Controls.Add(this.lblPeriodoTitulo);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frm_Comisiones";
            this.Text = "frm_Comisiones";
            this.Load += new System.EventHandler(this.frm_Comisiones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPeriodoTitulo;
        private System.Windows.Forms.TextBox txtPeriodo;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Label lblEscala;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnMarcarPagada;
    }
}