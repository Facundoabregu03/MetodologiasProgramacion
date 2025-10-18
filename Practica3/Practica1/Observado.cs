/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 20/4/2025
 * Time: 18:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Observado.
	/// </summary>
	public interface Observado
	{
		void agregarObservador(Observador o);
		void quitarObsevador(Observador o);
		void notificar();
	}
}
