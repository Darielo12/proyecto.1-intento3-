using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto._1_intento3_
{
  
    internal class Repositorio<T> /// Clase genérica Repositorio para manejar objetos de tipo T.
    {
        private T[] elementos; 
        private int contador; 

        public int Capacidad => elementos.Length; //propiedades de la clase repositorio y tamaño del arreglo
        public int Count => contador; //propiedades de la clase repositorio

        public Repositorio(int capacidad = 10) //constructor de la clase repositorio
        {
            elementos = new T[capacidad]; //inicio del arreglo
            contador = 0;
        }

       
        public void Agregar(T item)
        {
            if (contador >= elementos.Length)
                throw new InvalidOperationException("El repositorio está lleno."); //uso de excepcion para cuando el repositorio esta lleno
            elementos[contador++] = item;
        }

       
        public void Eliminar(int indice)
        {
            if (indice < 0 || indice >= contador)
                throw new ArgumentOutOfRangeException("Índice fuera de rango."); //uso de excepcion para los indices fuera de rango

            for (int i = indice; i < contador - 1; i++)
            {
                elementos[i] = elementos[i + 1];
            }
            elementos[--contador] = default(T); // default para limpiar la ultima posicion
        }

        
        public T[] Listar()
        {
            T[] copia = new T[contador];    /// Listar todos los elementos actuales que retorna un arreglo con los elementos
            Array.Copy(elementos, copia, contador);
            return copia; //retorna el arreglo copia
        }

       
        public int BuscarPorIdRecursivo(int id)  /// Buscar estudiante por Id con recursividad (solo si T es Estudiante).
        {
            return BuscarPorIdRecursivo(id, 0);
        }

        private int BuscarPorIdRecursivo(int id, int indice)
        {
            if (indice >= contador) return -1;

            Estudiante est = elementos[indice] as Estudiante;
            if (est != null && est.Id == id) return indice;

            return BuscarPorIdRecursivo(id, indice + 1);
        }

        
       
       
        public double CalcularPromedioRecursivo()
        /// Calcular promedio de calificaciones recursivamente (solo si T es Estudiante).
        {
            if (contador == 0) return 0.0;
            return CalcularPromedioRecursivo(0, 0.0);
        }

        private double CalcularPromedioRecursivo(int indice, double suma)
        {
            if (indice == contador) return suma / contador;

            Estudiante est = elementos[indice] as Estudiante;
            return CalcularPromedioRecursivo(indice + 1, suma + est.Calificacion);
        }

    }

}

