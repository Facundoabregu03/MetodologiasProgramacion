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
	/// Description of ComparacionPorNombre.
	/// </summary>
	public class ComparacionPorNombre : EstrategiaDeComparacion
	{
		public bool sosIgual(Comparable c,Comparable c2){
			return ((IAlumno)c).getNombreAlumno()==((IAlumno)c2).getNombreAlumno();
		}
		public bool sosMenor(Comparable c,Comparable c2){
			return ((IAlumno)c).getNombreAlumno().Length<((IAlumno)c2).getNombreAlumno().Length;
		}
		public bool sosMayor(Comparable c, Comparable c2){
			return ((IAlumno)c).getNombreAlumno().Length>((IAlumno)c2).getNombreAlumno().Length;
		}
	}
}
