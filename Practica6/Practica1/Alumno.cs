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
	public class Alumno:Persona,Observador,IAlumno
	{
		private int legajo;
		private double promedio;
		private EstrategiaDeComparacion estrategia;
		private int calificacion;
		public Alumno(string nombre,int dni,int legajo,double promedio,EstrategiaDeComparacion estrategia,int calificacion):base(nombre,dni)
		{
			this.nombre=nombre;
			this.dni=dni;
			this.legajo=legajo;
			this.promedio=promedio;
			this.estrategia=estrategia;
			this.calificacion=calificacion;
		}
		public int getLegajo(){
			return this.legajo;
		}
		public void setNombre(string nom){
			this.nombre=nom;
		}
		public double getPromedio(){
			return this.promedio;
		}
		public int getDniAlumno(){
			return this.dni;
		}
		public string getNombreAlumno(){
			return "Soy alumno real: "+this.nombre;
		}
		public int getCalificacion(){
			return this.calificacion;
		}
		public override string ToString()
		{
			return string.Format("Nombre:{0} Dni:{1} Legajo:{2} Promedio: {3} Calificacion: {4}", nombre, dni,legajo,promedio,calificacion);
		}
		public void setEstrategia(EstrategiaDeComparacion est){
			estrategia=est;	
		}
		public void setCalificacion(int calificacion){
			this.calificacion=calificacion;
		}
		public override bool sosIgual(Comparable c){
			return estrategia.sosIgual(this,(IAlumno)c);
		}
		public override bool sosMenor(Comparable c){
			return estrategia.sosMenor(this,(IAlumno)c);
		}
		public override bool sosMayor(Comparable c){
			return estrategia.sosMayor(this,(IAlumno)c);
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
		public virtual int responderPregunta(int pregunta)
        {
            Random rdm = new Random();
            return rdm.Next(1,3);

        }
		public string mostrarCalificacion(){
			return "Nombre: "+ getNombreAlumno() +"	Calificacion: " + getCalificacion();
		}

	}
}
