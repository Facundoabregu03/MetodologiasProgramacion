/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 13/4/2025
 * Time: 18:43
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	
	/// </summary>
	public class ComparacionPorPromedio : EstrategiaDeComparacion
	{
		public bool sosIgual(Comparable c,Comparable c2){
			return ((IAlumno)c).getPromedio()==((IAlumno)c2).getPromedio();
		}
		public bool sosMenor(Comparable c,Comparable c2){
			return ((IAlumno)c).getPromedio()<((IAlumno)c2).getPromedio();
		}
		public bool sosMayor(Comparable c, Comparable c2){
			return ((IAlumno)c).getPromedio()>((IAlumno)c2).getPromedio();
		}
		
	}
}
