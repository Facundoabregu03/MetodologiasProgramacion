/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 15/4/2025
 * Time: 00:10
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of IteradorDePila.
	/// </summary>
	public class IteradorDePila: Iterador
	{
		private Pila p;
		private int indice;
		public IteradorDePila(Pila p)
		{
			this.p=p;
			indice=0;
		}
		public void primero(){
			this.indice=0;
		}
		public void siguiente(){
			this.indice++;
		}
		public bool fin(){
			return indice>=p.Cuanto();
		}
		public Comparable actual(){
			return p.Devolver(this.indice);
		}
	}
}
