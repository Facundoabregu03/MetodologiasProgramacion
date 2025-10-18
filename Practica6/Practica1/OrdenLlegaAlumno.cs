/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 31/5/2025
 * Time: 01:36
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of OrdenLlegaAlumno.
	/// </summary>
	public class OrdenLlegaAlumno : OrdenAula2
	{
		private Aula aula;
		public OrdenLlegaAlumno(Aula aula)
		{
			this.aula=aula;
		}
		public void ejecutar(Comparable c){
			aula.nuevoAlumno((IAlumno)c);
		}
	}
}
