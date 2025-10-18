/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 14/4/2025
 * Time: 22:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace Practica1
{
	/// <summary>
	/// Description of Conjunto.
	/// </summary>
	public class Conjunto:Coleccionable,Iterable
	{
		List<Comparable> listaConjunto;
		public Conjunto(){
			listaConjunto=new List<Comparable>();
		}
		public int Cuanto(){
			return listaConjunto.Count;
		}
		public Comparable Minimo(){
			Comparable minimo = listaConjunto[0];
			for(int n=0;n<listaConjunto.Count;n++){
				if(listaConjunto[n].sosMenor(minimo)){
					minimo=listaConjunto[n];
				}
			}
			return minimo;
		}
		public Comparable Maximo(){
			Comparable maximo = listaConjunto[0];
			for(int n=0;n<listaConjunto.Count;n++){
				if(listaConjunto[n].sosMayor(maximo)){
					maximo=listaConjunto[n];
				}
			}
			return maximo;
		}
		public void Agregar(Comparable c){
			if(!this.Contiene(c))
				listaConjunto.Add(c);
		}
		public bool Contiene(Comparable c){
			
			for(int n=0;n<this.Cuanto();n++){
				if(listaConjunto[n].sosIgual(c)){
					
					return true;
				}
			}
			return false;
		}
		public Comparable Devolver(int i){
			return listaConjunto[i];
		}
		public Iterador crearIterador(){
			return new IteradorDeConjunto(this);
		}
	}
}
