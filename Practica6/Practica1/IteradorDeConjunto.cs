/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 15/4/2025
 * Time: 00:49
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of IteradorDeConjunto.
	/// </summary>
	public class IteradorDeConjunto:Iterador
	{
		private Conjunto con;
		private int indice;
		public IteradorDeConjunto(Conjunto con)
		{
			this.con=con;
			indice=0;
		}
		public void primero(){
			this.indice=0;
		}
		public void siguiente(){
			this.indice++;
		}
		public bool fin(){
			return indice>=con.Cuanto();
		}
		public Comparable actual(){
			return con.Devolver(this.indice);
		}
	}
}
