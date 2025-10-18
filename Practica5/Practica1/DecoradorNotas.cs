/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/5/2025
 * Time: 00:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of DecoradorNotas.
	/// </summary>
	public class DecoradorNotas:DecoradorAlumno
	{
		public DecoradorNotas(IAlumno alumno):base(alumno){}
		public override string mostrarCalificacion()
        {
            string [] notas= new string [] {" (CERO) ", " (UNO) ", " (DOS) "," (TRES) "," (CUATRO) "," (CINCO) "," (SEIS) "," (SIETE) "," (OCHO) "," (NUEVE) "," (DIEZ) "};
            string resultado = base.mostrarCalificacion();
            resultado+= " " + notas[getCalificacion()];
            return resultado;

        }
		
	}
}
