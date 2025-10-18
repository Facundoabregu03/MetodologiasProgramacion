/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 20/4/2025
 * Time: 00:11
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of fabricaDeAlumnos.
	/// </summary>
	public class fabricaDeAlumnos:FabricaDeComparables
	{
		LectorDeDatos lector = new LectorDeDatos();
		GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
		public override Comparable crearAleatorio(){
			return new Alumno(generador.stringAleatorio(),generador.numeroAleatorio(450),generador.numeroAleatorio(200),generador.numeroAleatorio(10),new ComparacionPorDNI(),generador.numeroAleatorio(10));
		}
		public override Comparable crearPorTeclado(){
			return new Alumno(lector.stringPorTeclado(),lector.numeroPorTeclado(),lector.numeroPorTeclado(),lector.numeroPorTeclado(),new ComparacionPorDNI(),lector.numeroPorTeclado());
		}
	}
}
