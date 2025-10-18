/*
 * Created by SharpDevelop.
 * User: Noxi-PC
 * Date: 28/3/2025
 * Time: 22:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System.Collections.Generic;

namespace Practica1
{
	/// <summary>
	/// Description of Pila.
	/// </summary>
	public class Pila:Coleccionable,Iterable
	{
		List<Comparable> listaComparable;
		public Pila()
		{
			listaComparable=new List<Comparable>();
		}
		public void Apilar(Comparable c){
			listaComparable.Add(c);
		}
		public Comparable Desapilar(){
			Comparable aux = listaComparable[listaComparable.Count-1];
			this.listaComparable.RemoveAt(listaComparable.Count-1);
			return aux;
		}
		public int Cuanto(){
			return this.listaComparable.Count;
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
			this.Apilar(c);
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
			return new IteradorDePila(this);
		}
		 
	}
}
