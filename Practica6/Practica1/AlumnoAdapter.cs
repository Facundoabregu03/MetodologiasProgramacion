/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 26/5/2025
 * Time: 23:38
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of AlumnoAdapter.
	/// </summary>
	public class AlumnoAdapter : Student
	{
		private IAlumno alumno;
		public AlumnoAdapter(IAlumno a)
		{
			this.alumno=a;
		}
		public string getName(){
			return alumno.getNombreAlumno();
		}
		public int yourAnswerIs(int question){
			return alumno.responderPregunta(question);
		}
		public void setScore(int score){
			alumno.setCalificacion(score);
		}
		public string showResult(){
			return alumno.mostrarCalificacion();
		}
		public bool equals(Student student){
			return alumno.sosIgual((Comparable)((AlumnoAdapter)student).alumno);
		}
		public bool lessThan(Student student){
			return alumno.sosMenor((Comparable)((AlumnoAdapter)student).alumno);
		}
		public bool greaterThan(Student student){
			return alumno.sosMayor((Comparable)((AlumnoAdapter)student).alumno);
		}
	}
}
