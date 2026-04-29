using BLL_H;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellShop
{
    public partial class CargarIdioma : Form
    {
        BLLIdioma bllidioma = new BLLIdioma();

        public CargarIdioma()
        {
            InitializeComponent();
        }

        private void CargarIdioma_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = bllidioma.RetornarIdiomas();
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}
