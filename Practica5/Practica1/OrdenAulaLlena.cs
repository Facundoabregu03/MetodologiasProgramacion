/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 31/5/2025
 * Time: 01:31
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of OrdenAulaLlena.
	/// </summary>
	public class OrdenAulaLlena : OrdenAula1
	{
		private Aula aula;
		public OrdenAulaLlena(Aula aula)
		{
			this.aula=aula;
		}
		public void ejecutar(){
			aula.claseLista();
		}
	}
}
