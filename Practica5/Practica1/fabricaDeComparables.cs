/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 19/4/2025
 * Time: 12:15
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of fabricaDeComparables.
	/// </summary>
	public abstract class FabricaDeComparables
	{
		protected GeneradorDeDatosAleatorios gen = new GeneradorDeDatosAleatorios();
		protected LectorDeDatos lec = new LectorDeDatos();
		
		public static Comparable crearAleatorio(int opcion){
			FabricaDeComparables fabrica=null;
			
			switch(opcion){
					case 1: fabrica = new fabricaDeNumeros(); break;
					case 2: fabrica = new fabricaDeAlumnos(); break;
					case 3: fabrica = new fabricaDeAlumnosEstudiosos();break;
					case 4: fabrica = new fabricaDeProfesores(); break;
			}
			return fabrica.crearAleatorio();
		}
		public static Comparable crearPorTeclado(int opcion){
			FabricaDeComparables fabrica=null;
			
			switch(opcion){
					case 1: fabrica = new fabricaDeNumeros(); break;
					case 2: fabrica = new fabricaDeAlumnos(); break;
					case 4: fabrica = new fabricaDeAlumnosEstudiosos();break;
					case 3: fabrica = new fabricaDeProfesores(); break;
			}
			return fabrica.crearPorTeclado();
		}
		public abstract Comparable crearAleatorio();//la subclase sabe que dato retornar
		public abstract Comparable crearPorTeclado();
		
			
	}
}
