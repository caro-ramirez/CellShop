using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfDocument = PdfSharp.Pdf.PdfDocument;

namespace CellShop
{
    public partial class frm_Reporte1_Ventas : FormObserverWraper
    {
        BLL_H.Empleado negEmpleado = new BLL_H.Empleado();

        public frm_Reporte1_Ventas()
        {
            InitializeComponent();
        }

        private void btn_aplicar_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negEmpleado.ListarVentasHorario(dateTimePicker1.Value, dateTimePicker2.Value);

        }

        private void frm_Reporte1_Ventas_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negEmpleado.ListarVentas();

            DateTime horario = dateTimePicker1.Value;

            /// MessageBox.Show(horario.ToShortDateString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";
            saveFileDialog.Title = "Guardar reporte PDF";
            saveFileDialog.FileName = "Reporte.pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                using (PdfDocument pdf = new PdfDocument())
                {
                    PdfSharp.Pdf.PdfPage page = pdf.AddPage();
                    XGraphics gfx = XGraphics.FromPdfPage(page);
                    XFont font = new XFont("Arial", 12);

                    // Agregar encabezado
                    gfx.DrawString("Reporte de Ventas", font, XBrushes.Black, new XRect(0, 10, page.Width, 20), XStringFormats.Center);

                    // Agregar nombre de la empresa y dirección
                    gfx.DrawString("Farmacia CO\nCalle Simple 123", font, XBrushes.Black, new XRect(0, 30, page.Width, 40), XStringFormats.Center);

                    // Agregar fecha del reporte
                    string fechaReporte = $"Fecha del Reporte: {DateTime.Now.ToString("dd/MM/yyyy")}";
                    gfx.DrawString(fechaReporte, font, XBrushes.Black, new XRect(0, 60, page.Width, 20), XStringFormats.Center);

                    // Agregar espacio después de la fecha
                    int espacioDespuesDeFecha = 30;
                    gfx.DrawString(" ", font, XBrushes.Black, new XRect(0, 60 + espacioDespuesDeFecha, page.Width, 20), XStringFormats.Center);

                    // Agregar imagen en la esquina superior derecha
                    XImage image = XImage.FromFile("C:\\Users\\Kev\\Downloads\\Facu\\Diploma\\logo_farmacia.png"); // Reemplaza con la ruta de tu imagen
                    double imageWidth = 100; // Ajusta el ancho de la imagen según tus necesidades
                    double imageHeight = imageWidth * image.PixelHeight / image.PixelWidth;
                    gfx.DrawImage(image, page.Width - imageWidth - 20, 10, imageWidth, imageHeight);

                    // Agregar tabla de datos
                    int yPosition = 150;

                    // Dibujar nombres de las columnas
                    int xPosition = 20;
                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        gfx.DrawString(column.HeaderText, font, XBrushes.Black, new XRect(xPosition, yPosition, page.Width, 20), XStringFormats.TopLeft);
                        xPosition += 100; // Ajusta el espacio entre celdas, puedes cambiar según tus necesidades
                    }

                    // Ajustar la posición Y después de dibujar los nombres de las columnas
                    yPosition += 20;

                    // Dibujar datos de la tabla
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        xPosition = 20;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            gfx.DrawString(cell.Value.ToString(), font, XBrushes.Black, new XRect(xPosition, yPosition, page.Width, 20), XStringFormats.TopLeft);
                            xPosition += 100; // Ajusta el espacio entre celdas, puedes cambiar según tus necesidades
                        }
                        yPosition += 20;
                    }

                    pdf.Save(filePath);
                }

                MessageBox.Show(Traductor.T("MSG_REPORTE_PDF_EXITO", "El reporte PDF se ha generado y guardado con éxito."), Traductor.T("MSG_EXITO_TITULO", "Éxito"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}