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
	public class Cola:Coleccionable,Iterable,Ordenable
	{
		List<Comparable> listaComparable;
		OrdenAula1 ordenInicio, ordenAulaLLena;
		OrdenAula2 ordenLlegaAlumno;
		public Cola()
		{
			listaComparable=new List<Comparable>();
		}
		public void Encolar(Comparable c){
			listaComparable.Add(c);
			if (this.listaComparable.Count==1 && this.ordenInicio!=null){
				ordenInicio.ejecutar();
			}
			if(this.ordenLlegaAlumno!=null){
				ordenLlegaAlumno.ejecutar(c);
			}
			if(this.listaComparable.Count>=40 && this.ordenAulaLLena!=null){
				ordenAulaLLena.ejecutar();
			}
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
			for(int n=1;n<listaComparable.Count;n++){
				if(listaComparable[n].sosIgual(c)){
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
		public void setOrdenInicio(OrdenInicio ord1){
			this.ordenInicio=ord1;
		}
		public void setOrdenLlegaAlumno(OrdenLlegaAlumno ord2){
			this.ordenLlegaAlumno=ord2;
		}
		public void setOrdenAulaLlena(OrdenAulaLlena ord3){
			this.ordenAulaLLena=ord3;	
		}
	}
}
