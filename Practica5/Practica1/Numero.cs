/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/3/2025
 * Time: 20:54
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Numero.
	/// </summary>
	public class Numero : Comparable
	{
		protected int valor;
		public Numero(int valor)
		{
			this.valor=valor;
		}
		public int getValor(){
			return valor;
		}
		public bool sosIgual(Comparable c){
			return ((Numero)c).getValor()==this.getValor();
		}
		public bool sosMenor(Comparable c){
			return this.getValor()<((Numero)c).getValor();
		}
		public bool sosMayor(Comparable c){
			return this.getValor()>((Numero)c).getValor();
		}
		public override string ToString()
		{
			return valor.ToString();
		}

	}
}
