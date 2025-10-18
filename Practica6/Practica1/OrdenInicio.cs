/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 31/5/2025
 * Time: 01:26
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of OrdenInicio.
	/// </summary>
	public class OrdenInicio : OrdenAula1
	{
		private Aula aula;
		public OrdenInicio(Aula aula)
		{
			this.aula=aula;
		}
		public void ejecutar(){
			aula.Comenzar();
		}
	}
}
