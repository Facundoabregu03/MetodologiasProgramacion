/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 27/5/2025
 * Time: 12:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of IAlumno.
	/// </summary>
	public interface IAlumno:Comparable
	{
		 int getLegajo();
		 double getPromedio();
		 int getDniAlumno();		
		 void setNombre(string nom);
		 string getNombreAlumno();
		 int getCalificacion();
		 void setEstrategia(EstrategiaDeComparacion est);	
		 void setCalificacion(int calificacion);
		 int responderPregunta(int pregunta);
		 string mostrarCalificacion();
	}
}
