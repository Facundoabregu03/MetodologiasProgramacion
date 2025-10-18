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
		private static Random random = new Random(); 
		private string[] nombres = { "Ana", "Luis", "Carlos", "María", "Jorge", "Lucía", "Pedro", "Camila","Facundo","Selena" };
		private string[] apellidos = { "Gómez", "Pérez", "López", "Martínez", "Rodríguez", "Fernández","Reynoso" };
		public string stringAleatorio(){
			string nombre = nombres[random.Next(nombres.Length)];
		    string apellido = apellidos[random.Next(apellidos.Length)];
		    return nombre + " " + apellido;
		}
		
		public int numeroAleatorio(int max){
			return random.Next(max);
		}
		public int numeroAleatorio(int min, int max){
			return random.Next(min, max);
		}
	}
}
