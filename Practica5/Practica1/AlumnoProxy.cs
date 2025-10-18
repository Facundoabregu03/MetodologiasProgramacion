/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/5/2025
 * Time: 01:58
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of AlumnoProxy.
	/// </summary>
	public class AlumnoProxy: IAlumno
	{
		private IAlumno AlumnoReal;
		private string nombre;
		private int opcion;
		public AlumnoProxy(string nombre, int opcion)
		{
			this.nombre=nombre;
			this.opcion=opcion;
		}
		public void setNombre(string nombre){
			this.nombre = nombre;
		}
		public int getLegajo(){
			if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.getLegajo();
		}
	 	public double getPromedio(){
	 	 	if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.getPromedio();
	 	 }
		public int getDniAlumno(){
		 	if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.getDniAlumno();
		 }
		public string getNombreAlumno(){
		 	return "Soy un Almuno Proxy "+ this.nombre;
		 }
		public int getCalificacion(){
		 	if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
		 	return this.AlumnoReal.getCalificacion();
		 }
		public void setEstrategia(EstrategiaDeComparacion est){
		 	if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
		 this.AlumnoReal.setEstrategia(est);
		 }
		public void setCalificacion(int calificacion){
		 	if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
		  this.AlumnoReal.setCalificacion(calificacion);
		 }
		public int responderPregunta(int pregunta){
		 	if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
		 	return this.AlumnoReal.responderPregunta(pregunta);
		 	
		 	
		 }
		public string mostrarCalificacion(){
			if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.mostrarCalificacion();
		}
		public bool sosIgual(Comparable c){
			if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.sosIgual(c);
		}
		public bool sosMayor(Comparable c){
			if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.sosMayor(c);
		}
		public bool sosMenor(Comparable c){
			if(this.AlumnoReal==null){
		 		AlumnoReal = (Alumno)FabricaDeComparables.crearAleatorio(this.opcion);
		 		AlumnoReal.setNombre(this.nombre);
		 	}
			return this.AlumnoReal.sosMenor(c);
		}
	}
}
