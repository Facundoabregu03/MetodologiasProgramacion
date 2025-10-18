/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 29/3/2025
 * Time: 23:29
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of ColeccionableMultiple.
	/// </summary>
	public class ColeccionableMultiple:Coleccionable
	{
		Pila pila;
		Cola cola;
		public ColeccionableMultiple(Pila p, Cola c)
		{
			pila=p;
			cola=c;
		}
		public int Cuanto(){
			return this.cola.Cuanto()+this.pila.Cuanto();
		}
		public Comparable Minimo(){
			Comparable c2 = cola.Minimo();
			Comparable p2 = pila.Minimo();
			return (c2.sosMenor(p2))? c2:p2;
		}
		public Comparable Maximo(){
			Comparable c2 = cola.Maximo();
			Comparable p2 = pila.Maximo();
			return (c2.sosMayor(p2))? c2:p2;
		}
		public void Agregar(Comparable c){
				
		}
		public bool Contiene(Comparable c){
			return (pila.Contiene(c)||cola.Contiene(c))? true:false;
		}
	}
}
