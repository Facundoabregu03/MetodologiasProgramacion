/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 20/4/2025
 * Time: 00:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Practica1
{
	/// <summary>
	/// Description of fabricaDeNumeros.
	/// </summary>
	public class fabricaDeNumeros:FabricaDeComparables
	{
			LectorDeDatos lector = new LectorDeDatos();
			GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
		
			public override Comparable crearAleatorio(){
				return new Numero(generador.numeroAleatorio(45));
			}
			public override Comparable crearPorTeclado(){
				return new Numero(lector.numeroPorTeclado());
			}
		}
	}

