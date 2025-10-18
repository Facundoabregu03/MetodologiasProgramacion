/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 20/4/2025
 * Time: 02:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace Practica1
{
	/// <summary>
	/// Description of Profesor.
	/// </summary>
	public class Profesor:Persona,Observado
	{
		private int antiguedad;
		private EstrategiaDeComparacion estrategia;
		private List<Observador> Observadores;
		private bool hablando;
		public Profesor(string nombre, int dni,int antiguedad,EstrategiaDeComparacion estrategia):base(nombre,dni)
		{
			this.nombre=nombre;
			this.dni=dni;
			this.antiguedad=antiguedad;
			this.estrategia=estrategia;
			this.Observadores = new List<Observador>();
			this.hablando=false;
		}
		public int getAntiguedad(){
			return this.antiguedad;
		}
		public void hablarALaClase(){
			Console.WriteLine("Hablando a la clase");
			this.hablando=true;
			this.notificar();
		}
		public void escribirEnElPizarron(){
			Console.WriteLine("Escribiendo en el pizzarron");
			this.hablando=false;
			this.notificar();
		}
		public bool getHablando()
		{
			return this.hablando;
		}
		public bool sosIgual(Comparable c){
			return estrategia.sosIgual(this,(Profesor)c);
		}
		public bool sosMenor(Comparable c){
			return estrategia.sosMenor(this,(Profesor)c);
		}
		public bool sosMayor(Comparable c){
			return estrategia.sosMayor(this,(Profesor)c);
		}
		public override string ToString()
		{
			return string.Format("Nombre: {0}, Dni: {1}, Antiguedad:{2}", nombre, dni,antiguedad);
		}
		public void agregarObservador(Observador o){
			this.Observadores.Add(o);
		}
		public void quitarObsevador(Observador o){
			this.Observadores.Remove(o);
		}
		public void notificar(){
			foreach(Observador ob in Observadores){
				ob.actualizar(this);
			}
		}

		
	}
}
