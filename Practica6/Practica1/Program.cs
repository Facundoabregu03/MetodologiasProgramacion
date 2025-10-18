/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/3/2025
 * Time: 20:48
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace Practica1
{
	class Program
	{
		public static void Main(string[] args)
		{
			Pila p = new Pila();
			Aula a = new Aula();
			p.setOrdenInicio(new OrdenInicio(a));
			p.setOrdenLlegaAlumno(new OrdenLlegaAlumno(a));
			p.setOrdenAulaLlena(new OrdenAulaLlena(a));
			LlenarAlumnos(p,2);
			LlenarAlumnos(p,3);
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
		public static void Llenar(Coleccionable c){
			Random random = new Random();
			for(int n=0;n<20;n++){
				c.Agregar(new Numero(random.Next(0,100)));
				
			}
		}
		public static void Informar(Coleccionable c,int opcion){
			Console.WriteLine(c.Cuanto());
			Console.WriteLine(c.Minimo());
			Console.WriteLine(c.Maximo());
			Comparable contiene= FabricaDeComparables.crearPorTeclado(2);
			if(c.Contiene(contiene)){
				Console.WriteLine("el numero esta dentro de la coleccion");
			}
			else{
				Console.WriteLine("el numero no esta dentro de la coleccion");
			}
		}
		public static void LlenarAlumnos(Coleccionable c,int opcion ){
       		for (int i = 0; i < 20; i++){
       			Comparable alumnos = FabricaDeComparables.crearAleatorio(opcion);
       			c.Agregar(alumnos);
       		}
            
	}
		public static void  imprimiElementos(Iterable col){
			Iterador it = col.crearIterador();
			it.primero();
			while(!it.fin()){
				Console.WriteLine(it.actual());
				it.siguiente();
			}
		}
		public static void cambiarEstrategia(Coleccionable c, EstrategiaDeComparacion estrategia){
			Iterador ite= ((Iterable)c).crearIterador();
			ite.primero();
			while(!ite.fin()){
				((Alumno)ite.actual()).setEstrategia(estrategia);
				ite.siguiente();
			}
			
		}
		public static void  dictadoDeClases(Profesor p){
			for(int i=0; i<5;i++){
				p.hablarALaClase();
				p.escribirEnElPizarron();
			}
		}
	}
}