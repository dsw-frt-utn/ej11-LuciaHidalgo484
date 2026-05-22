namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;
using System.Data;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    //Diccionario que representa la colección de alumnos, donde la clave es el legajo y el valor es el alumno
    public Dictionary<int, Alumno> Alumnos { get; private set; }

    public CasoDictionary()
    {
        Alumnos = new Dictionary<int, Alumno>();
    }

    //Metodo para agregar un alumno al diccionario, verificando si el legajo ya existe
    public void AgregarAlumno(Alumno alumno)
    {
        if (!Alumnos.ContainsKey(alumno.Id))
        {
            Alumnos.Add(alumno.Id, alumno);
            Console.WriteLine($"Alumno: {alumno.Nombre} agregado correctamente.");
        }
        else
        {
            Console.WriteLine($"El alumno con legajo {alumno.Id} ya existe en el diccionario.");
        }
    }

    //Metodo para agregar un alumno al diccionario utilizando la clave directamente
    public Alumno? BuscarAlumno(int id)
    {
        if(Alumnos.TryGetValue(id, out Alumno? alumno))
        {
            Console.WriteLine("\nAlumno encontrado: {0}", alumno.Nombre);
            return alumno;
        }
        else
        {
            Console.WriteLine($"No existe: {id}.");
            return null;
        }
    }
    //Metodo para retornar el diccionario
    public Dictionary<int, Alumno> ObtenerAlumnos() => Alumnos;

    //Metodo para eliminar un alumno utilizando la clave, verificando si el legajo existe
    public void EliminarAlumnoPorClave(int id)
    {
        if(!Alumnos.ContainsKey(id))
        {
            Console.WriteLine("No se encontró un alumno con legajo {0}.", id);
        }
        else
        {
            Alumnos.Remove(id);
            Console.WriteLine("Alumno con legajo {0} eliminado correctamente.", id);
        }
    }










}