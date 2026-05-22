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
        Console.WriteLine("===================================================================");
        var alumnos= casoList.ObtenerAlumnos();
        Console.WriteLine("Lista de Alumnos:");
        foreach(var alumno in alumnos)
        {
            Console.WriteLine($"\nId: {alumno.Id}, Nombre: {alumno.Nombre}, Promedio: {alumno.Promedio}");
        }
        Console.WriteLine("===================================================================");

        //Buscar por nombre un alumno que exista y mostrar por consola
        Console.WriteLine("\n===================================================================");
        var AlumnoBuscado = casoList.BuscarAlumnoPorNombre("Maria Gomez");
        if (AlumnoBuscado != null) 
        { 
            Console.WriteLine($"\nAlumno encontrado: Id: {AlumnoBuscado.Id}, Nombre: {AlumnoBuscado.Nombre}, Promedio: {AlumnoBuscado.Promedio}");
        } else 
        { 
            Console.WriteLine("\nAlumno inexistente"); 
        }
        Console.WriteLine("===================================================================");

        //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
        Console.WriteLine("\n===================================================================");
        var alumnoInexistente = casoList.BuscarAlumnoPorNombre("Ana Torres");
        if(alumnoInexistente == null)
             {
            Console.WriteLine("\nAlumno inexistente");
             }
        Console.WriteLine("===================================================================");

        //Eliminar un alumno y listar por consola los alumnos
        Console.WriteLine("\n===================================================================");
        casoList.EliminarAlumno(alumno3);
        alumnos = casoList.ObtenerAlumnos();
        Console.WriteLine("\nLista de Alumnos después de eliminar:");
        foreach(var alumno in alumnos)
        {
            Console.WriteLine($"\nId: {alumno.Id}, Nombre: {alumno.Nombre}, Promedio: {alumno.Promedio}");
        }
        Console.WriteLine("===================================================================");

        //Eliminar el primer elemento de la lista y listar por consola los alumnos
        Console.WriteLine("\n===================================================================");
        casoList.EliminarAlumnoEnPosicion(0);
        Console.WriteLine("Lista de alumnos después de eliminar el primer elemento:");
        foreach (var a in casoList.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {a.Id} - Nombre: {a.Nombre} - Promedio: {a.Promedio}");
        }
        Console.WriteLine("===================================================================");
    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        var CasoDictionary = new CasoDictionary();
        //Agregar 3 alumnos al diccionario
        var Alumno1 = new Alumno(1, "Juan Perez", 7.5);
        var Alumno2 = new Alumno(2, "Maria Gomez", 8.0);
        var Alumno3 = new Alumno(3, "Carlos Lopez", 5.5);

        CasoDictionary.AgregarAlumno(Alumno1);
        CasoDictionary.AgregarAlumno(Alumno2);
        CasoDictionary.AgregarAlumno(Alumno3);

        //Listar por consola los alumnos
        Console.WriteLine("===================================================================");
        Console.WriteLine("Lista de Alumnos en el Diccionario:");
        var ListarAlumnos= CasoDictionary.ObtenerAlumnos();
        foreach (var alumno in ListarAlumnos.Values)
        {
            Console.WriteLine($"\nAlumno:{alumno}");
        }
        Console.WriteLine("===================================================================");

        //Buscar un alumno por clave y mostrar por consola
        Console.WriteLine("\n===================================================================");
        var BuscarAlumno = CasoDictionary.BuscarAlumno(2);
        Console.WriteLine("===================================================================");

        //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
        Console.WriteLine("\n===================================================================");
        var BuscarAlumnoInexistente = CasoDictionary.BuscarAlumno(4);
        Console.WriteLine("===================================================================");

        //Eliminar un alumno por clave y listar por consola los alumnos
        CasoDictionary.EliminarAlumnoPorClave(1);
        Console.WriteLine("\n===================================================================");
        Console.WriteLine("\nLista de Alumnos después de eliminar:");
        var ListaNueva = CasoDictionary.ObtenerAlumnos();
                    foreach (var alumno in ListaNueva.Values)
                    {
                        Console.WriteLine($"\nAlumno:{alumno}");
                    }
        Console.WriteLine("===================================================================");

    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        var CasoLinq = new CasoLinq();

        //Mostrar el primer libro
        var PrimerLibro= CasoLinq.GetPrimero();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine($"PRIMER LIBRO: \nTitulo:{PrimerLibro.Titulo} - ID: {PrimerLibro.Id}");
        Console.WriteLine("===================================================================");

        //Mostrar el ultimo libro
        var UltimoLibro = CasoLinq.GetUltimo();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine($"ULTIMO LIBRO: \nTitulo:{UltimoLibro.Titulo} - ID: {UltimoLibro.Id}");
        Console.WriteLine("===================================================================");

        //Mostrar la suma de los precios de los libros
        var SumaPrecios = CasoLinq.GetTotalPrecios();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine($"SUMA DE LOS PRECIOS DE LOS LIBROS: {SumaPrecios}");
        Console.WriteLine("===================================================================");

        //Mostrar el promedio de los precios de los libros
        var PromedioPrecios= CasoLinq.GetPromedioPrecios();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine($"PROMEDIO DEL PRECIO DE LOS LIBROS: {PromedioPrecios}");
        Console.WriteLine("===================================================================");

        //Mostrar la lista de libros con Id mayor a 15
        var LibrosMayorId = CasoLinq.GetListById();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine("LIBROS CON ID SUPERIOR A 15:");
        foreach(var libros in LibrosMayorId)
        {
            Console.WriteLine(libros);
        }
        Console.WriteLine("===================================================================");

        //Mostrar una lista de cada libro con su título y precio en formato moneda
        var Libros=CasoLinq.GetLibros();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine("LISTA DE LIBROS CON SU TITULO Y PRECIO:");
        foreach (var libro in Libros)
        {
            Console.WriteLine(libro);
        }
        Console.WriteLine("===================================================================");

        //Mostrar el libro con el precio más alto
        var libroMayorPrecio = CasoLinq.GetMayorPrecio();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine($"LIBRO CON EL PRECIO MAS ALTO: {libroMayorPrecio.Titulo}");
        Console.WriteLine("===================================================================");

        //Mostrar el libro con el precio más bajo
        var libroMenorPrecio = CasoLinq.GetMenorPrecio();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine($"LIBRO CON EL PRECIO MAS BAJO: {libroMenorPrecio.Titulo}");
        Console.WriteLine("===================================================================");

        //Mostrar libros con precio mayor al promedio
        var librosMayorPrecioProm=CasoLinq.GetMayorPromedio();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine("LIBROS CON PRECIO MAYOR AL PROMEDIO:");
        foreach(var libro in librosMayorPrecioProm)
        {
            Console.WriteLine($"Libro: {libro.Titulo} - Precio: {libro.Precio:C}");
        }
        Console.WriteLine("===================================================================");

        //Mostrar libros ordenadas por su titulo en forma descendente
        var librosOrdenadosDesc = CasoLinq.GetLibrosOrdenados();
        Console.WriteLine("\n===================================================================");
        Console.WriteLine("LIBROS ORDENADOS DE FORMA DESCENDENTE POR TITULO:");
        foreach(var libro in librosOrdenadosDesc)
        {
            Console.WriteLine($"Libro: {libro.Titulo} - Precio: {libro.Precio:C}");
        }
        Console.WriteLine("===================================================================");
    }

}
