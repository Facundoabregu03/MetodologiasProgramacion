/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 13/4/2025
 * Time: 19:04
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of ComparacionPorDNI.
	/// </summary>
	public class ComparacionPorDNI : EstrategiaDeComparacion
	{
		public bool sosIgual(Comparable c,Comparable c2){
			return ((IAlumno)c).getDniAlumno()==((IAlumno)c2).getDniAlumno();
		}
		public bool sosMenor(Comparable c,Comparable c2){
			return ((IAlumno)c).getDniAlumno()<((IAlumno)c2).getDniAlumno();
		}
		public bool sosMayor(Comparable c, Comparable c2){
			return ((IAlumno)c).getDniAlumno()>((IAlumno)c2).getDniAlumno();
		}

	}
}
