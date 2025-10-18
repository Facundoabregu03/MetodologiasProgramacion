/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 27/5/2025
 * Time: 15:48
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of DecoradorPorLegajo.
	/// </summary>
	public class DecoradorPorLegajo:DecoradorAlumno
	{
		public DecoradorPorLegajo(IAlumno alumno):base(alumno){}
		public override string mostrarCalificacion(){
			string result = base.mostrarCalificacion();
			result += " legajo: " + getLegajo();
			return result;
		}
	}
}
