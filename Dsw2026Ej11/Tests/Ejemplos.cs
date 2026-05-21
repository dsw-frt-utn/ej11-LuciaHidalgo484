namespace Dsw2026Ej11.Tests;

using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        //Definimos CasoLis
        var casoList = new CasoList();

        //Crear 3 alumnos y agregar a la lista
        var alumno1 = new Alumno(1, "Juan Perez", 7.5);
        var alumno2= new Alumno(2, "Maria Gomez", 8.0);
        var alumno3= new Alumno(3, "Carlos Lopez", 5.5);
        casoList.AgregarAlumno(alumno1);
        casoList.AgregarAlumno(alumno2);
        casoList.AgregarAlumno(alumno3);

        //Listar por consola los alumnos
        var alumnos= casoList.ObtenerAlumnos();
        Console.WriteLine("Lista de Alumnos:");
        foreach(var alumno in alumnos)
        {
            Console.WriteLine($"\nId: {alumno.Id}, Nombre: {alumno.Nombre}, Promedio: {alumno.Promedio}");
        }

        //Buscar por nombre un alumno que exista y mostrar por consola
        var AlumnoBuscado = casoList.BuscarAlumnoPorNombre("Maria Gomez");
        if (AlumnoBuscado != null) 
        { 
            Console.WriteLine($"\nAlumno encontrado: Id: {AlumnoBuscado.Id}, Nombre: {AlumnoBuscado.Nombre}, Promedio: {AlumnoBuscado.Promedio}");
        } else 
        { 
            Console.WriteLine("\nAlumno inexistente"); 
        }

        //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
        var alumnoInexistente = casoList.BuscarAlumnoPorNombre("Ana Torres");
        if(alumnoInexistente == null)
             {
            Console.WriteLine("\nAlumno inexistente");
             }

        //Eliminar un alumno y listar por consola los alumnos
        casoList.EliminarAlumno(alumno3);
        alumnos = casoList.ObtenerAlumnos();
        Console.WriteLine("\nLista de Alumnos después de eliminar:");
        foreach(var alumno in alumnos)
        {
            Console.WriteLine($"\nId: {alumno.Id}, Nombre: {alumno.Nombre}, Promedio: {alumno.Promedio}");
        }

        //Eliminar el primer elemento de la lista y listar por consola los alumnos
        casoList.EliminarAlumnoEnPosicion(0);
        Console.WriteLine("\nLista de alumnos después de eliminar el primer elemento:");
        foreach (var a in casoList.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {a.Id} - Nombre: {a.Nombre} - Promedio: {a.Promedio}");
        }

    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {

    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {

    }
}
