/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 19/4/2025
 * Time: 12:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Text;

namespace Practica1
{
	/// <summary>
	/// Description of GeneradorDeDatosAleatorios.
	/// </summary>
	public class GeneradorDeDatosAleatorios
	{
		Random random = new Random();
		public int numeroAleatorio(int max){
			return this.random.Next(0,max);
		}
		public string stringAleatorio(int cant=5){
			const string alfabeto = "abcdefghijklmnñopqrstuvwxyz";
			StringBuilder token = new StringBuilder();
			for( int n=0;n < cant;n++){
				int indice = random.Next(alfabeto.Length);
				token.Append(alfabeto[indice]);
			}
			return token.ToString();
		}
	}
}
