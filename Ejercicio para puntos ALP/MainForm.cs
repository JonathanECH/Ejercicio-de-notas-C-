/*
 * Creado por SharpDevelop.
 * Usuario: jonat
 * Fecha: 21/4/2025
 * Hora: 8:43 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Ejercicio_para_puntos_ALP
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		/*(Se tienen notas de un estudiante de programación,
		 * se debe realizar un programa en C# que calculé el número de notas,
		 * la sumatoria de las notas y la nota final,
		 * asume que cada nota está en una escala de 0-20pts.)
		 */
		void CalcularNotaFinal(out double Sumatoria, out double Nfinal, out int Count, out string ResumenNotas){
			double Nota;
			double[] NotaArreglo = new double[9];
			Sumatoria = 0.00;
			Count = 1;
			string NotaString;
			NotaString = Interaction.InputBox("Ingrese la nota Nro "+Count+"\n\n\n Escriba cero (0) para salir.","Nota Final","0");
			Nota = double.Parse(NotaString);
			while(NotaString != "0"){
				Sumatoria += Nota;
				NotaArreglo[Count - 1] += Nota;
				Count++;
				NotaString = Interaction.InputBox("Ingrese la nota Nro "+Count+"\n\n\n Escriba cero (0) para salir.","Nota Final","0");
				Nota = double.Parse(NotaString);
			}
			Nfinal = Sumatoria/(Count-1);
			ResumenNotas = NotasIngresadas(NotaArreglo, Count);
		}
		string NotasIngresadas(double[] nota, int contador)
		{
			string mensaje = "Notas ingresadas:\n\n";
			for(int i = 0; i < contador; i++){
				if(nota[i].ToString() == "0"){
					break;
				}
				mensaje += "Nota " + (i + 1) + ":" + nota[i] + "\n";
			}
			return mensaje;
		}
		void Boton1Click(object sender, EventArgs e)
		{
			double SumaN , NotaF;
			int NumeroN;
			string mensaje;
			CalcularNotaFinal(out SumaN, out NotaF, out NumeroN, out mensaje);
			NumeroN--;
			MessageBox.Show("Notas Ingresadas: "+NumeroN+"\nLa suma de las notas es de: "+SumaN+" Puntos"+"\nLa nota final es: "+ NotaF.ToString("F2")+" Puntos");
			MessageBox.Show(mensaje);
		}
	}
}
