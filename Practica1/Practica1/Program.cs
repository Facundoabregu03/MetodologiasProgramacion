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
			
			Cola cola =new Cola();
			Pila pila = new Pila();
			ColeccionableMultiple coleccionMul = new ColeccionableMultiple(pila,cola);
			LlenarAlumnos(pila);
			LlenarAlumnos(cola);
			Informar(coleccionMul);
			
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
       		string[] nombres = { "Juan", "Maria", "Carlos", "Laura", "Pedro", "Ana", "Luis", "Sofia", "Andres", "Clara" };
       		for (int i = 0; i < 20; i++){
       			string nombreAzar = nombres[random.Next(nombres.Length)];
       			int randomDni=random.Next(10000,90000);
       			int randomLegajo=random.Next(100,999);
       			double randomPro=random.Next(0,10);
       			c.Agregar(new Alumno(nombreAzar,randomDni,randomLegajo,randomPro));
       		}
            
	}
	}}