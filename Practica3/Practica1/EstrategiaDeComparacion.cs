/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 13/4/2025
 * Time: 18:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of EstrategiaDeComparacion.
	/// </summary>
	public interface EstrategiaDeComparacion
	{
		 bool sosIgual(Comparable c,Comparable c2);
		 bool sosMenor(Comparable c,Comparable c2);
		 bool sosMayor(Comparable c,Comparable c2);
	}
}
