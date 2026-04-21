namespace TercerParcial
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txbEdad = new System.Windows.Forms.TextBox();
            this.gbMembresia = new System.Windows.Forms.GroupBox();
            this.rbtnBasica = new System.Windows.Forms.RadioButton();
            this.rbtnEstandar = new System.Windows.Forms.RadioButton();
            this.rbtnPremium = new System.Windows.Forms.RadioButton();
            this.gbServicios = new System.Windows.Forms.GroupBox();
            this.chkbAlberca = new System.Windows.Forms.CheckBox();
            this.chkbEstacionamiento = new System.Windows.Forms.CheckBox();
            this.chkbNutriologo = new System.Windows.Forms.CheckBox();
            this.chkbCasillero = new System.Windows.Forms.CheckBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txbNombre = new System.Windows.Forms.TextBox();
            this.gbMembresia.SuspendLayout();
            this.gbServicios.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(12, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(596, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Calculadora de membresía - Gimnasio \"Fitness Pro\"";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Datos del Cliente:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 184);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Edad:";
            // 
            // txbEdad
            // 
            this.txbEdad.Location = new System.Drawing.Point(73, 181);
            this.txbEdad.Name = "txbEdad";
            this.txbEdad.Size = new System.Drawing.Size(100, 22);
            this.txbEdad.TabIndex = 3;
            // 
            // gbMembresia
            // 
            this.gbMembresia.Controls.Add(this.rbtnPremium);
            this.gbMembresia.Controls.Add(this.rbtnEstandar);
            this.gbMembresia.Controls.Add(this.rbtnBasica);
            this.gbMembresia.Location = new System.Drawing.Point(45, 242);
            this.gbMembresia.Name = "gbMembresia";
            this.gbMembresia.Size = new System.Drawing.Size(226, 157);
            this.gbMembresia.TabIndex = 4;
            this.gbMembresia.TabStop = false;
            this.gbMembresia.Text = "Tipo de Membresía";
            // 
            // rbtnBasica
            // 
            this.rbtnBasica.AutoSize = true;
            this.rbtnBasica.Location = new System.Drawing.Point(21, 37);
            this.rbtnBasica.Name = "rbtnBasica";
            this.rbtnBasica.Size = new System.Drawing.Size(166, 20);
            this.rbtnBasica.TabIndex = 0;
            this.rbtnBasica.TabStop = true;
            this.rbtnBasica.Text = "Básica                    ($300)";
            this.rbtnBasica.UseVisualStyleBackColor = true;
            // 
            // rbtnEstandar
            // 
            this.rbtnEstandar.AutoSize = true;
            this.rbtnEstandar.Location = new System.Drawing.Point(21, 74);
            this.rbtnEstandar.Name = "rbtnEstandar";
            this.rbtnEstandar.Size = new System.Drawing.Size(166, 20);
            this.rbtnEstandar.TabIndex = 1;
            this.rbtnEstandar.TabStop = true;
            this.rbtnEstandar.Text = "Estándar                ($500)";
            this.rbtnEstandar.UseVisualStyleBackColor = true;
            // 
            // rbtnPremium
            // 
            this.rbtnPremium.AutoSize = true;
            this.rbtnPremium.Location = new System.Drawing.Point(21, 109);
            this.rbtnPremium.Name = "rbtnPremium";
            this.rbtnPremium.Size = new System.Drawing.Size(165, 20);
            this.rbtnPremium.TabIndex = 2;
            this.rbtnPremium.TabStop = true;
            this.rbtnPremium.Text = "Premium                ($800)";
            this.rbtnPremium.UseVisualStyleBackColor = true;
            // 
            // gbServicios
            // 
            this.gbServicios.Controls.Add(this.chkbCasillero);
            this.gbServicios.Controls.Add(this.chkbNutriologo);
            this.gbServicios.Controls.Add(this.chkbEstacionamiento);
            this.gbServicios.Controls.Add(this.chkbAlberca);
            this.gbServicios.Location = new System.Drawing.Point(290, 247);
            this.gbServicios.Name = "gbServicios";
            this.gbServicios.Size = new System.Drawing.Size(237, 152);
            this.gbServicios.TabIndex = 5;
            this.gbServicios.TabStop = false;
            this.gbServicios.Text = "Servicios Adicionales";
            // 
            // chkbAlberca
            // 
            this.chkbAlberca.AutoSize = true;
            this.chkbAlberca.Location = new System.Drawing.Point(13, 33);
            this.chkbAlberca.Name = "chkbAlberca";
            this.chkbAlberca.Size = new System.Drawing.Size(175, 20);
            this.chkbAlberca.TabIndex = 0;
            this.chkbAlberca.Text = "Acceso a Alberca (+$80)";
            this.chkbAlberca.UseVisualStyleBackColor = true;
            // 
            // chkbEstacionamiento
            // 
            this.chkbEstacionamiento.AutoSize = true;
            this.chkbEstacionamiento.Location = new System.Drawing.Point(13, 66);
            this.chkbEstacionamiento.Name = "chkbEstacionamiento";
            this.chkbEstacionamiento.Size = new System.Drawing.Size(174, 20);
            this.chkbEstacionamiento.TabIndex = 1;
            this.chkbEstacionamiento.Text = "Estacionamiento   (+$50)";
            this.chkbEstacionamiento.UseVisualStyleBackColor = true;
            // 
            // chkbNutriologo
            // 
            this.chkbNutriologo.AutoSize = true;
            this.chkbNutriologo.Location = new System.Drawing.Point(13, 92);
            this.chkbNutriologo.Name = "chkbNutriologo";
            this.chkbNutriologo.Size = new System.Drawing.Size(176, 20);
            this.chkbNutriologo.TabIndex = 2;
            this.chkbNutriologo.Text = "Nutriólogo              (+$100)";
            this.chkbNutriologo.UseVisualStyleBackColor = true;
            // 
            // chkbCasillero
            // 
            this.chkbCasillero.AutoSize = true;
            this.chkbCasillero.Location = new System.Drawing.Point(13, 118);
            this.chkbCasillero.Name = "chkbCasillero";
            this.chkbCasillero.Size = new System.Drawing.Size(175, 20);
            this.chkbCasillero.TabIndex = 3;
            this.chkbCasillero.Text = "Casillero                   (+$40)";
            this.chkbCasillero.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(434, 437);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 6;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(533, 437);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(24, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 19);
            this.label4.TabIndex = 8;
            this.label4.Text = "Nombre:";
            // 
            // txbNombre
            // 
            this.txbNombre.Location = new System.Drawing.Point(99, 147);
            this.txbNombre.Name = "txbNombre";
            this.txbNombre.Size = new System.Drawing.Size(100, 22);
            this.txbNombre.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(656, 502);
            this.Controls.Add(this.txbNombre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.gbServicios);
            this.Controls.Add(this.gbMembresia);
            this.Controls.Add(this.txbEdad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Fitness Pro";
            this.gbMembresia.ResumeLayout(false);
            this.gbMembresia.PerformLayout();
            this.gbServicios.ResumeLayout(false);
            this.gbServicios.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txbEdad;
        private System.Windows.Forms.GroupBox gbMembresia;
        private System.Windows.Forms.RadioButton rbtnPremium;
        private System.Windows.Forms.RadioButton rbtnEstandar;
        private System.Windows.Forms.RadioButton rbtnBasica;
        private System.Windows.Forms.GroupBox gbServicios;
        private System.Windows.Forms.CheckBox chkbCasillero;
        private System.Windows.Forms.CheckBox chkbNutriologo;
        private System.Windows.Forms.CheckBox chkbEstacionamiento;
        private System.Windows.Forms.CheckBox chkbAlberca;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txbNombre;
    }
}

