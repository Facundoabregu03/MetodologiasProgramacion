/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/3/2025
 * Time: 22:54
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Coleccionable.
	/// </summary>
	public interface Coleccionable
	{
		int Cuanto();
		Comparable Minimo();
		Comparable Maximo();
		void Agregar(Comparable c);
		bool Contiene(Comparable c);
	}
}
