/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 29/3/2025
 * Time: 00:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace Practica1
{
	/// <summary>
	/// Description of Cola.
	/// </summary>
	public class Cola:Coleccionable,Iterable
	{
		List<Comparable> listaComparable;
		public Cola()
		{
			listaComparable=new List<Comparable>();
		}
		public void Encolar(Comparable c){
			listaComparable.Add(c);
		}
		public Comparable Desencolar(){
			Comparable cola = listaComparable[0];
			listaComparable.RemoveAt(0);
			return cola;
		}
		public int Cuanto(){
			return listaComparable.Count;
		}
		public Comparable Minimo(){
			Comparable minimo = listaComparable[0];
			for(int n=0;n<listaComparable.Count;n++){
				if(listaComparable[n].sosMenor(minimo)){
					minimo=listaComparable[n];
				}
			}
			return minimo;
		}
		public Comparable Maximo(){
			Comparable maximo = listaComparable[0];
			for(int n=0;n<listaComparable.Count;n++){
				if(listaComparable[n].sosMayor(maximo)){
					maximo=listaComparable[n];
				}
			}
			return maximo;
		}
		public void Agregar(Comparable c){
			this.Encolar(c);
		}
		public bool Contiene(Comparable c){
			Comparable igual = listaComparable[0];
			for(int n=1;n<listaComparable.Count;n++){
				if(listaComparable[n].sosIgual(igual)){
					return true;
				}
			}
			return false;
		}
		public Comparable Devolver(int i){
			return listaComparable[i];
		}
		public Iterador crearIterador(){
			return new IteradorDeCola(this);
		}
	}
}
