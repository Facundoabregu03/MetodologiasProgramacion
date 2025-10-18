/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 20/4/2025
 * Time: 02:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of fabricaDeProfesores.
	/// </summary>
	public class fabricaDeProfesores:FabricaDeComparables
	{
			LectorDeDatos lector = new LectorDeDatos();
			GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
			public override Comparable crearAleatorio(){
				return new Profesor(generador.stringAleatorio(),generador.numeroAleatorio(4999),generador.numeroAleatorio(10),new ComparacionPorAntiguedad());
			}
			public override Comparable crearPorTeclado(){
				return new Profesor(lector.stringPorTeclado(),lector.numeroPorTeclado(),lector.numeroPorTeclado(),new ComparacionPorAntiguedad());
			}
	}
}
