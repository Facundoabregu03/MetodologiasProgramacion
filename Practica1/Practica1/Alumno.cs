/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 30/3/2025
 * Time: 00:48
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Alumno.
	/// </summary>
	public class Alumno:Persona
	{
		private int legajo;
		private double promedio;
		public Alumno(string nombre,int dni,int legajo,double promedio):base(nombre,dni)
		{
			this.dni=dni;
			this.nombre=nombre;
			this.legajo=legajo;
			this.promedio=promedio;
		}
		public int getLegajo(){
			return this.legajo;
		}
		public double getPromedio(){
			return this.promedio;
		}
		public override string ToString()
		{
			return string.Format("Nombre:{0} Dni:{1}", nombre, dni);
		}
		public bool sosIgual(Comparable c){
			return this.promedio==((Alumno)c).getPromedio();
		}
		public bool sosMenor(Comparable c){
			return this.promedio<((Alumno)c).getPromedio();
		}
		public bool sosMayor(Comparable c){
			return this.promedio>((Alumno)c).getPromedio();
		}

	}
}
