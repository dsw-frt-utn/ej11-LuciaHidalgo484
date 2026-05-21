
namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    private List<Alumno> alumnos = new List<Alumno>();

   
    public CasoList()
    {
        alumnos = new List<Alumno>();
    }
    //Metodo para agregar un alumno a la lista
    public void AgregarAlumno(Alumno alumno) => alumnos.Add(alumno);
    //Metodo para retornar la lista de alumnos
    public List<Alumno> ObtenerAlumnos() => alumnos;
    
   // Metodo para buscar un alumno por nombre 
   public Alumno? BuscarAlumnoPorNombre(string nombre)
    {
        //Utilizamos expresion lambda para buscar el alumno por nombre, ignorando mayusculas y minusculas
        return alumnos.FirstOrDefault(a => a.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    }
    //Metodo para eliminar un alumno de la lista, recibe un objeto Alumno
    public bool EliminarAlumno(Alumno alumno)
    {
        return alumnos.Remove(alumno);
    }
    //Metodo para eliminar un alumno en una determinada posición de la lista, recibe un entero que representa la posición
    public bool EliminarAlumnoEnPosicion(int posicion)
    {
        if (posicion >= 0 && posicion < alumnos.Count)
        {
            alumnos.RemoveAt(posicion);
            return true;
        }
        return false;
    }
}




