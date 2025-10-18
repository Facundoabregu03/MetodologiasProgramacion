/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 20/4/2025
 * Time: 03:27
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of ComparablePorAntiguedad.
	/// </summary>
	public class ComparacionPorAntiguedad: EstrategiaDeComparacion
	{
		public bool sosIgual(Comparable c,Comparable c2){
			return ((Profesor)c).getAntiguedad()==((Profesor)c2).getAntiguedad();
		}
		public bool sosMenor(Comparable c,Comparable c2){
			return ((Profesor)c).getAntiguedad()<((Profesor)c2).getAntiguedad();
		}
		public bool sosMayor(Comparable c, Comparable c2){
			return ((Profesor)c).getAntiguedad()>((Profesor)c2).getAntiguedad();
		}
		
	}
}
