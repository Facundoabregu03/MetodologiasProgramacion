/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 27/5/2025
 * Time: 01:27
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of fabricaDeAlumnosEstudiosos.
	/// </summary>
		public class fabricaDeAlumnosEstudiosos:FabricaDeComparables
	{
		LectorDeDatos lector = new LectorDeDatos();
		GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
		public override Comparable crearAleatorio(){
			return new AlumnoMuyEstudioso(generador.stringAleatorio(),generador.numeroAleatorio(450),generador.numeroAleatorio(200),generador.numeroAleatorio(10),new ComparacionPorDNI(),generador.numeroAleatorio(10));
		}
		public override Comparable crearPorTeclado(){
			return new AlumnoMuyEstudioso(lector.stringPorTeclado(),lector.numeroPorTeclado(),lector.numeroPorTeclado(),lector.numeroPorTeclado(),new ComparacionPorDNI(),lector.numeroPorTeclado());
		}
	}
}
