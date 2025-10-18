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
	public class Alumno:Persona,Observador
	{
		private int legajo;
		private double promedio;
		private EstrategiaDeComparacion estrategia;
		public Alumno(string nombre,int dni,int legajo,double promedio,EstrategiaDeComparacion estrategia):base(nombre,dni)
		{
			this.nombre=nombre;
			this.dni=dni;
			this.legajo=legajo;
			this.promedio=promedio;
			this.estrategia=estrategia;
		}
		public int getLegajo(){
			return this.legajo;
		}
		public double getPromedio(){
			return this.promedio;
		}
		public int getDniAlumno(){
			return this.dni;
		}
		public string getNombreAlumno(){
			return this.nombre;
		}
		public override string ToString()
		{
			return string.Format("Nombre:{0} Dni:{1} Legajo:{2} Promedio: {3}", nombre, dni,legajo,promedio);
		}
		public void setEstrategia(EstrategiaDeComparacion est){
			estrategia=est;	
		}
		public override bool sosIgual(Comparable c){
			return estrategia.sosIgual(this,(Alumno)c);
		}
		public override bool sosMenor(Comparable c){
			return estrategia.sosMenor(this,(Alumno)c);
		}
		public override bool sosMayor(Comparable c){
			return estrategia.sosMayor(this,(Alumno)c);
		}
		public void prestarAtencion(){
			Console.WriteLine("prestar atencion");
		}
		public void distraerse(){
			Console.WriteLine("Distraerse");
		}
		public void actualizar(Observado o){
			if(((Profesor)o).getHablando()){
				prestarAtencion();
			}
			else{
				distraerse();
			}
		}

	}
}
