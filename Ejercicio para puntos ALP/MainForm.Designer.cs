/*
 * Creado por SharpDevelop.
 * Usuario: jonat
 * Fecha: 21/4/2025
 * Hora: 8:43 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Ejercicio_para_puntos_ALP
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button Boton1;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.Boton1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// Boton1
			// 
			this.Boton1.Location = new System.Drawing.Point(83, 111);
			this.Boton1.Name = "Boton1";
			this.Boton1.Size = new System.Drawing.Size(115, 48);
			this.Boton1.TabIndex = 0;
			this.Boton1.Text = "Aceptar";
			this.Boton1.UseVisualStyleBackColor = true;
			this.Boton1.Click += new System.EventHandler(this.Boton1Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.Boton1);
			this.Name = "MainForm";
			this.Text = "Ejercicio para puntos ALP";
			this.ResumeLayout(false);

		}
	}
}
