using BLL_H;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CellShop
{
    public partial class ModificarIdioma : FormObserverWraper
    {
        public ModificarIdioma()
        {
            InitializeComponent();
        }
        BLLIdioma idioma = new BLLIdioma();

        private void ModificarIdioma_Load(object sender, EventArgs e)
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DataSource = idioma.DevolverIdiomas();
            comboBox1.DisplayMember = "Idioma";
            dataGridView1.ReadOnly = true;
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        private void button1_Click(object sender, EventArgs e)
        {
            idioma.EditarTraduccion(dataGridView1.CurrentRow.Cells[0].Value.ToString(), textBox1.Text, dataGridView1.CurrentRow.Cells[2].Value.ToString());
            dataGridView1.DataSource = idioma.RetornarTablaIdioma(comboBox1.SelectedItem.ToString());
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            textBox1.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = idioma.RetornarTablaIdioma(comboBox1.SelectedItem.ToString());
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            textBox1.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox1.Focus();
            textBox1.SelectionStart = textBox1.Text.Length;
        }
    }
}
