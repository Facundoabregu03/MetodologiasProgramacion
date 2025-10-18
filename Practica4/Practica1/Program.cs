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
			/*Teacher teacher = new Teacher();
			for (int i = 0; i < 10; i++){
				Student student = new AlumnoAdapter((Alumno)FabricaDeComparables.crearAleatorio(2));
				teacher.goToClass(student);
			}
			for (int i = 0; i < 10; i++){
				Student student = new AlumnoAdapter((Alumno)FabricaDeComparables.crearAleatorio(3));
				teacher.goToClass(student);
			}
			teacher.teachingAClass();*/
			Teacher teacher = new Teacher();
			for (int i = 0; i < 10; i++){
				IAlumno alumno = (IAlumno)FabricaDeComparables.crearAleatorio(2);
				IAlumno decorado = new DecoradorNotas(alumno);
				IAlumno decorado2 = new DecoradorAprobado(decorado);
				IAlumno decorado3= new DecoradorPorLegajo(decorado2);
				IAlumno decorado4= new DecordadorAstericos(decorado3);
				Student student = new AlumnoAdapter(decorado4);
				teacher.goToClass(student);
			}
			for (int i = 0; i < 10; i++){
				IAlumno alumno = (IAlumno)FabricaDeComparables.crearAleatorio(3);
				IAlumno decorado = new DecoradorNotas(alumno);
				IAlumno decorado2 = new DecoradorAprobado(decorado);
				IAlumno decorado3= new DecoradorPorLegajo(decorado2);
				IAlumno decorado4= new DecordadorAstericos(decorado3);
				Student student = new AlumnoAdapter(decorado4);
				teacher.goToClass(student);
			}
			teacher.teachingAClass();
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
       		for (int i = 0; i < 10; i++){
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