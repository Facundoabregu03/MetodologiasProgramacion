/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 19/4/2025
 * Time: 12:02
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of LectorDeDatos.
	/// </summary>
	public class LectorDeDatos
	{
		public int numeroPorTeclado(){
			return int.Parse(Console.ReadLine());
		}
		public string stringPorTeclado(){
			return Console.ReadLine();
		}
	}
}
