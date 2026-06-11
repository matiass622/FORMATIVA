using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace FORMATIVA
{
    
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string rutaArchivo = "transportes.json";

                if (File.Exists(rutaArchivo))
                {
                    string jsonString = File.ReadAllText(rutaArchivo);
                    List<Transporte>? listaTransportes = JsonSerializer.Deserialize<List<Transporte>>(jsonString);

                    if (listaTransportes != null)
                    {
                        cboTransporte.DataSource = listaTransportes;
                        cboTransporte.DisplayMember = "Nombre";
                        cboTransporte.ValueMember = "Precio";
                    }
                }
                else
                {
                    MessageBox.Show("No se encontró el archivo transportes.json en la carpeta del programa.", "Error de Configuración", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar el archivo JSON: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            decimal presupuesto = 0;
            if (!decimal.TryParse(txtPresupuesto.Text, out presupuesto) || presupuesto < 0)
            {
                MessageBox.Show("Por favor, ingrese un monto de presupuesto válido y positivo.", "Datos Inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int diasAsistencia = (int)nudDias.Value;
            bool almuerzoGratis = chkAlmuerzo.Checked;

            decimal precioPasaje = 0;
            if (cboTransporte.SelectedItem is Transporte transporteSeleccionado)
            {
                precioPasaje = transporteSeleccionado.Precio;
            }

            decimal gastoTransporte = (precioPasaje * 2) * diasAsistencia;
            decimal gastoColacion = almuerzoGratis ? 0 : (3500 * diasAsistencia);
            decimal gastoTotal = gastoTransporte + gastoColacion;

            int porcentaje = 0;
            if (presupuesto > 0)
            {
                porcentaje = (int)((gastoTotal / presupuesto) * 100);
            }

            if (porcentaje > 100)
            {
                progressBarGasto.Value = 100;
            }
            else
            {
                progressBarGasto.Value = porcentaje;
            }

            label1.Text = $"Gasto Estimado: ${gastoTotal:N0} ({porcentaje}% del presupuesto)";

            if (gastoTotal > presupuesto)
            {
                label1.ForeColor = Color.Red;
                MessageBox.Show("¡Alerta! Estás excediendo el presupuesto máximo establecido para la semana.", "Presupuesto Superado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                label1.ForeColor = Color.DarkGreen;
            }
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }

        private void cboTransporte_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

  
    public class Transporte
    {
        public string? Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}