using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TercerParcial
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            this.btnCalcular.Click += btnCalcular_Click;
            this.btnLimpiar.Click += btnLimpiar_Click;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txbNombre.Text.Trim();

                
                if (string.IsNullOrWhiteSpace(txbEdad.Text))
                {
                    MessageBox.Show("La edad no puede estar vacía.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbEdad.Focus();
                    return;
                }

                if (!int.TryParse(txbEdad.Text.Trim(), out int edad))
                {
                    MessageBox.Show("La edad debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbEdad.Focus();
                    return;
                }

                if (edad < 12 || edad > 90)
                {
                    MessageBox.Show("La edad debe estar entre 12 y 90 años.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbEdad.Focus();
                    return;
                }

                
                if (!rbtnBasica.Checked && !rbtnEstandar.Checked && !rbtnPremium.Checked)
                {
                    MessageBox.Show("Debe seleccionarse al menos un tipo de membresía.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                decimal costoBase = 0m;
                string tipoMembresia = string.Empty;
                if (rbtnBasica.Checked)
                {
                    costoBase = 300m;
                    tipoMembresia = "Básica";
                }
                else if (rbtnEstandar.Checked)
                {
                    costoBase = 500m;
                    tipoMembresia = "Estándar";
                }
                else if (rbtnPremium.Checked)
                {
                    costoBase = 800m;
                    tipoMembresia = "Premium";
                }

                decimal costoServicios = 0m;
                List<string> serviciosSeleccionados = new List<string>();
                if (chkbAlberca.Checked)
                {
                    costoServicios += 80m;
                    serviciosSeleccionados.Add("Acceso a alberca");
                }
                if (chkbEstacionamiento.Checked)
                {
                    costoServicios += 50m;
                    serviciosSeleccionados.Add("Estacionamiento");
                }
                if (chkbNutriologo.Checked)
                {
                    costoServicios += 100m;
                    serviciosSeleccionados.Add("Nutriólogo");
                }
                if (chkbCasillero.Checked)
                {
                    costoServicios += 40m;
                    serviciosSeleccionados.Add("Guardarropa/Casillero");
                }

                decimal subtotal = costoBase + costoServicios;

               
                decimal descuentoPorcentaje = 0m;
                if (edad >= 12 && edad <= 17)
                {
                    descuentoPorcentaje = 0.15m; 
                }
                else if (edad >= 60)
                {
                    descuentoPorcentaje = 0.20m; 
                }

                decimal montoDescuento = subtotal * descuentoPorcentaje;
                decimal total = subtotal - montoDescuento;

                
                string serviciosText = serviciosSeleccionados.Count > 0 ? string.Join(", ", serviciosSeleccionados) : "Ninguno";

                
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Resumen de la cotización:");
                sb.AppendLine($"Nombre: {nombre}");
                sb.AppendLine($"Edad: {edad}");
                sb.AppendLine($"Tipo de membresía: {tipoMembresia}");
                sb.AppendLine($"Servicios adicionales: {serviciosText}");
                sb.AppendLine($"Costo base: {costoBase:C}");
                sb.AppendLine($"Costo servicios: {costoServicios:C}");
                sb.AppendLine($"Subtotal: {subtotal:C}");
                sb.AppendLine($"Descuento aplicado: {descuentoPorcentaje:P0}");
                sb.AppendLine($"Monto descuento: {montoDescuento:C}");
                sb.AppendLine($"Total a pagar: {total:C}");

                MessageBox.Show(sb.ToString(), "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Se produjo un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            try
            {
                txbNombre.Clear();
                txbEdad.Clear();
                rbtnBasica.Checked = false;
                rbtnEstandar.Checked = false;
                rbtnPremium.Checked = false;
                chkbAlberca.Checked = false;
                chkbEstacionamiento.Checked = false;
                chkbNutriologo.Checked = false;
                chkbCasillero.Checked = false;

                txbNombre.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Se produjo un error al limpiar el formulario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
