/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 15/4/2025
 * Time: 00:09
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Iterador.
	/// </summary>
	public interface Iterador
	{
		void primero();
		void siguiente();
		bool fin();
		Comparable actual();
	}
}
