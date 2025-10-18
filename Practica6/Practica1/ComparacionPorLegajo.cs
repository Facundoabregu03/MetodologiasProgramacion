/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 13/4/2025
 * Time: 18:55
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of ComparacionPorLegajo.
	/// </summary>
	public class ComparacionPorLegajo: EstrategiaDeComparacion
	{
		public bool sosIgual(Comparable c,Comparable c2){
			return ((IAlumno)c).getLegajo()==((IAlumno)c2).getLegajo();
		}
		public bool sosMenor(Comparable c,Comparable c2){
			return ((IAlumno)c).getLegajo()<((IAlumno)c2).getLegajo();
		}
		public bool sosMayor(Comparable c, Comparable c2){
			return ((IAlumno)c).getLegajo()>((IAlumno)c2).getLegajo();
		}
		
	}
}
