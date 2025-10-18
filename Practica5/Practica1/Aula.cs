/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 30/5/2025
 * Time: 00:43
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of Aula.
	/// </summary>
	public class Aula
	{
		private Teacher teacher;
		public Aula()
		{
		}
		public void Comenzar(){
			Console.WriteLine("comenzando---");
			this.teacher=new Teacher();
		}
		public void nuevoAlumno(IAlumno alumno){
			this.teacher.goToClass(new AlumnoAdapter(alumno));
		}
		public void claseLista(){
			this.teacher.teachingAClass();
		}
	}
}
