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
			
			//Cola cola =new Cola();
			Pila pila = new Pila();
			//Conjunto conjunto = new Conjunto();
			//ColeccionableMultiple coleccionMul = new ColeccionableMultiple(pila,cola);
			LlenarAlumnos(pila);
			cambiarEstrategia(pila,new ComparacionPorLegajo());
			imprimiElementos(pila);
			Informar(pila);
			cambiarEstrategia(pila,new ComparacionPorDNI());
			Informar(pila);
			cambiarEstrategia(pila,new ComparacionPorPromedio());
			Informar(pila);
			cambiarEstrategia(pila,new ComparacionPorNombre());
			Informar(pila);
			//cambiarEstrategia(pila,new ComparacionPorDNI());
			//cambiarEstrategia(pila,new ComparacionPorLegajo());
			//LlenarAlumnos(cola);
			//LlenarAlumnos(conjunto);
			//Console.WriteLine("conjunto: ");
			//imprimiElementos(conjunto);
			//Console.WriteLine("cola: ");
			//imprimiElementos(cola);
			//Console.WriteLine("pila: ");
			//imprimiElementos(pila);
			//Informar(coleccionMul);
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
		public static void Llenar(Coleccionable c){
			Random random = new Random();
			for(int n=0;n<20;n++){
				c.Agregar(new Numero(random.Next(0,100)));
				
			}
		}
		public static void Informar(Coleccionable c){
			Console.WriteLine(c.Cuanto());
			Console.WriteLine(c.Minimo());
			Console.WriteLine(c.Maximo());
			Comparable contiene= new Numero(int.Parse(Console.ReadLine()));
			if(c.Contiene(contiene)){
				Console.WriteLine("el numero esta dentro de la coleccion");
			}
			else{
				Console.WriteLine("el numero no esta dentro de la coleccion");
			}
		}
		public static void LlenarAlumnos(Coleccionable c){
			Random random = new Random();
       		string[] nombres = { "Juan", "Mariana", "Carlos", "Laura", "Pedro", "Ana", "Luis", "Sofia", "Andres", "Clara" };
       		for (int i = 0; i < 20; i++){
       			string nombreAzar = nombres[random.Next(nombres.Length)];
       			int randomDni=random.Next(10000,90000);
       			int randomLegajo=random.Next(100,999);
       			double randomPro=random.Next(0,10);
       			
       			c.Agregar(new Alumno(nombreAzar,randomDni,randomLegajo,randomPro,new ComparacionPorLegajo()));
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
	}
}