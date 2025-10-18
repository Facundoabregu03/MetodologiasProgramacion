/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/5/2025
 * Time: 00:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of DecordadorAstericos.
	/// </summary>
	public class DecordadorAstericos: DecoradorAlumno
	{
		public DecordadorAstericos(IAlumno alumno):base(alumno){}
		public override string mostrarCalificacion(){
			string astericos="**********************************************";
			string resultado = "* "+ base.mostrarCalificacion()+ " *";
			return astericos + "\n" + resultado + "\n" + astericos;
		}
	}
	
}
