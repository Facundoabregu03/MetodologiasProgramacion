/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 27/5/2025
 * Time: 13:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of DecoradorAlumno.
	/// </summary>
	public abstract class DecoradorAlumno: IAlumno
	{
		IAlumno alumnoDecorado;
		public DecoradorAlumno(IAlumno alumnoDecorado)
		{
			this.alumnoDecorado=alumnoDecorado;
		}
		public void setNombre(string nombre){
			alumnoDecorado.setNombre(nombre);
		}
		public int getLegajo(){
			return alumnoDecorado.getLegajo();
		}
		public double getPromedio(){
			return alumnoDecorado.getPromedio();
		}
		public int getDniAlumno(){
			return alumnoDecorado.getDniAlumno();
		}
		public string getNombreAlumno(){
			return alumnoDecorado.getNombreAlumno();
		}
		public int getCalificacion(){
			return alumnoDecorado.getCalificacion();
		}
		public void setEstrategia(EstrategiaDeComparacion est){
			alumnoDecorado.setEstrategia(est);
		}
		public void setCalificacion(int calificacion){
			alumnoDecorado.setCalificacion(calificacion);
		}
		public bool sosIgual(Comparable c){
			return alumnoDecorado.sosIgual(c);
		}
		public bool sosMenor(Comparable c){
			return alumnoDecorado.sosMenor(c);
		}
		public bool sosMayor(Comparable c){
			return alumnoDecorado.sosMenor(c);
		}
		public int responderPregunta(int pregunta){
			return alumnoDecorado.responderPregunta(pregunta);
		}
		public virtual string mostrarCalificacion(){
			return alumnoDecorado.mostrarCalificacion();
			
		}
	}
}
