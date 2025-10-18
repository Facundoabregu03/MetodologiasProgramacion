/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 15/4/2025
 * Time: 00:45
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of IteradorDeCola.
	/// </summary>
	public class IteradorDeCola:Iterador
	{
		private Cola col;
		private int indice;
		public IteradorDeCola(Cola col)
		{
			this.col=col;
			indice=0;
		}
		public void primero(){
			this.indice=0;
		}
		public void siguiente(){
			this.indice++;
		}
		public bool fin(){
			return indice>=col.Cuanto();
		}
		public Comparable actual(){
			return col.Devolver(this.indice);
		}
	}
}
