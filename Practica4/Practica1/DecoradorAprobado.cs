/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/5/2025
 * Time: 00:09
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of DecoradorAprobado.
	/// </summary>
	public class DecoradorAprobado:DecoradorAlumno
	{
		public DecoradorAprobado(IAlumno alumno):base(alumno){}
		public override string mostrarCalificacion()
		{
			string nota="";
			string resultado= base.mostrarCalificacion();
			if(base.getCalificacion()>=7){
				nota= " Promocionado";
			}
			else if(base.getCalificacion()>=4 && base.getCalificacion()>=6){
				nota = " Aprobado";
			}
			else if(base.getCalificacion()<4){
				nota=" Desaprobado";
			}
			
			return resultado + nota;
		}
	}
}
