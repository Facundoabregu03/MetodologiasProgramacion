/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 30/3/2025
 * Time: 00:23
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Persona.
	/// </summary>
	public abstract class Persona:Comparable
	{
		protected string nombre;
		protected int dni;
		public Persona(string nombre, int dni)
		{
			this.nombre=nombre;
			this.dni=dni;
		}
		public int getDni(){
			return this.dni;
		}
		public string getNombre(){
			return this.nombre;
		}
		public virtual bool sosIgual(Comparable c){
			return this.dni==((Persona)c).dni;
		}
		public virtual bool sosMenor(Comparable c){
			return this.dni<((Persona)c).dni;
		}
		public virtual bool sosMayor(Comparable c){
			return this.dni>((Persona)c).dni;
		}
	}
}
