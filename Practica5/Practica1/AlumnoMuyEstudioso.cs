/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 26/5/2025
 * Time: 22:55
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of AlumnoMuyEstudioso.
	/// </summary>
	public class AlumnoMuyEstudioso:Alumno
	{
		public AlumnoMuyEstudioso(string nombre, int dni, int legajo, double promedio, EstrategiaDeComparacion estrategia, int calificacion):base(nombre,dni,legajo,promedio,estrategia,calificacion)
		{
			
		}
		public override int responderPregunta(int pregunta)
        {
            return pregunta % 3;
        }

	}
}
