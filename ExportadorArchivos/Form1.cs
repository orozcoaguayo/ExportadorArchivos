using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Wordprocessing; // Fundamental para Paragraph, Run y Text
using Newtonsoft.Json;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace ExportadorArchivos
{
    public partial class Form1 : Form
    {
        DataTable tabla = new DataTable();


        public Form1()
        {
            InitializeComponent();
            cbExportar.Items.Add("Excel");
            cbExportar.Items.Add("Word");
            cbExportar.Items.Add("PowerPoint");
            cbExportar.SelectedIndex = 0;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos|*.csv;*.txt;*.json;*.xml";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                lblArchivo.Text = "Archivo: " + ofd.FileName;
                string ext = Path.GetExtension(ofd.FileName).ToLower();

                if (ext == ".csv" || ext == ".txt")
                    CargarCSV(ofd.FileName);
                else if (ext == ".json")
                    CargarJSON(ofd.FileName);
                else if (ext == ".xml")
                    CargarXML(ofd.FileName);
            }
        }

        void CargarCSV(string ruta)
        {
            tabla = new DataTable();
            string[] lineas = File.ReadAllLines(ruta);

            string[] columnas = lineas[0].Split(',');
            foreach (string col in columnas)
                tabla.Columns.Add(col);

            for (int i = 1; i < lineas.Length; i++)
                tabla.Rows.Add(lineas[i].Split(','));

            dgvDatos.DataSource = tabla;
        }

        void CargarJSON(string ruta)
        {
            string json = File.ReadAllText(ruta);
            tabla = JsonConvert.DeserializeObject<DataTable>(json);
            dgvDatos.DataSource = tabla;
        }

        void CargarXML(string ruta)
        {
            DataSet ds = new DataSet();
            ds.ReadXml(ruta);
            tabla = ds.Tables[0];
            dgvDatos.DataSource = tabla;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (tabla.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar");
                return;
            }

            if (cbExportar.Text == "Excel")
                ExportarExcel();
            else if (cbExportar.Text == "Word")
                ExportarWord();
            else if (cbExportar.Text == "PowerPoint")
                ExportarPowerPoint();
        }
        void ExportarExcel()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel|*.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(tabla, "Datos");
                    wb.SaveAs(sfd.FileName);
                }
                MessageBox.Show("Exportado a Excel");
            }
        }
        void ExportarWord()
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Word|*.docx" };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (WordprocessingDocument doc = WordprocessingDocument.Create(sfd.FileName, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = doc.AddMainDocumentPart();

                    // Usamos el nombre completo para evitar el error rojo
                    mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
                    DocumentFormat.OpenXml.Wordprocessing.Body body = mainPart.Document.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Body());

                    foreach (DataRow row in tabla.Rows)
                    {
                        string lineaTexto = string.Join(" | ", row.ItemArray);

                        var para = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                        var run = new DocumentFormat.OpenXml.Wordprocessing.Run();
                        var text = new DocumentFormat.OpenXml.Wordprocessing.Text(lineaTexto);

                        run.Append(text);
                        para.Append(run);
                        body.Append(para);
                    }
                    mainPart.Document.Save(); // No olvides el Save
                }
                MessageBox.Show("Exportado a Word correctamente");
            }
        }





        void ExportarPowerPoint()
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "PowerPoint|*.pptx" };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (PresentationDocument ppt = PresentationDocument.Create(sfd.FileName, PresentationDocumentType.Presentation))
                {
                    
                    PresentationPart presentationPart = ppt.AddPresentationPart();
                    presentationPart.Presentation = new Presentation(); // Sin el 'PresentationFormat'



                    presentationPart.Presentation.Save();
                }
                MessageBox.Show("Archivo de PowerPoint creado (Estructura base)");
            }
        }

    }
    }

