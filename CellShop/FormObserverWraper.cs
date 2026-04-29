
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_H;

namespace CellShop
{
    public partial class FormObserverWraper : Form
    {
        private readonly BLL_H.Observador formObservador;

        public FormObserverWraper()
        {
            this.formObservador = new BLL_H.Observador(this);

            InitializeComponent();
        }

        private void FormObserverWraper_Load(object sender, EventArgs e)
        {
            BLL_H.IdiomaService.GetInstance.Attach(formObservador);

        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormObserverWraper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "FormObserverWraper";
            this.Text = "FormObserverWraper";
            this.Load += new System.EventHandler(this.FormObserverWraper_Load);
            this.ResumeLayout(false);

        }
    }
}
