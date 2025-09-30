using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto._1_intento3_
{
    internal class Estudiante
    {
        
        /// Representamos a los estudiantes con Id, Nombre, Edad y Calificación.
        
        public int Id { get; set; } //propiedades
        public string Nombre { get; set; } //propiedades
        public int Edad { get; set; } //propiedades
        public double Calificacion { get; set; } //propiedades 


        public Estudiante(int id, string nombre, int edad, double calificacion)//constructor de la clase estudiante
        {
            Id = id; 
            Nombre = nombre;
            Edad = edad;
            Calificacion = calificacion; 
        }

        public override string ToString()  //metodo para mostrar la informacion del estudiante
        {
            return $"{Id} - {Nombre} - {Edad} años - Calificación: {Calificacion:F2}";//f2 usado para limitar a 2 decimales
        }
    }
}

