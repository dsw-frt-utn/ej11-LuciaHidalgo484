namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

/*
 * Para cada punto crear un método que permita:
 * 1. Obtener el primer libro (GetPrimero)
 * 2. Obtener el último libro (GetUltimo)
 * 3. Obtener la suma de precios (GetTotalPrecios)
 * 4. Obtener el promedio de precios (GetPromedioPrecios)
 * 5. Obtener la lista de libros con Id mayor a 15 (GetListById)
 * 6. Obtener una lista de cada libro con su título y precio en formato moneda (GetLibros) (debe retornar una lista de string)
 * 7. Obtener el libro con el precio más alto (GetMayorPrecio)
 * 8. Obtener el libro con el precio más bajo (GetMenorPrecio)
 * 9. Obtener los libros cuyo precio sea mayor al promedio (GetMayorPromedio)
 * 10. Obtener los libros ordenados por título de forma descendente
 * En todos los casos debe aplicarse LINQ
 */
public class CasoLinq
{
    private List<Libro> libros = Libro.CrearLista();

    //Metodo para obtener el primer libro utilizando LINQ
    public Libro? GetPrimero() => libros.First();

    //Metodo para obtener el ultimo libro utilizando LINQ
    public Libro? GetUltimo() => libros.Last();

    //Metodo para obtener la suma de precios utilizando LINQ
    public double GetTotalPrecios() =>(double) libros.Sum(l => l.Precio);

    //Metodo para obtener el promedio de precios utilizando LINQ
    public double GetPromedioPrecios() => (double)libros.Average(l => l.Precio);
       
    //Metodo para obtener la lista de libros con Id mayor a 15 
    public List<Libro> GetListById() => libros.Where(l => l.Id > 15).ToList();

    //Metodo para obtener una lista de cada libro con su título y precio en formato moneda
    public List<string> GetLibros() =>libros.Select(l => $"{l.Titulo} - {l.Precio:C}").ToList();
    
    //Metodo para obtener el libro con el precio más alto
    public Libro GetMayorPrecio() => libros.OrderByDescending(l => l.Precio).First();

    //Metodo para obtener el libro con el precio mas bajo
    public Libro GetMenorPrecio() => libros.OrderByDescending(l => l.Precio).Last();

    //Metodo para obtener el precio mayor al promedio
    public List<Libro> GetMayorPromedio()
    {
        var promedio =  GetPromedioPrecios();
        return libros.Where(l => l.Precio > (decimal) promedio).ToList();
    }

    //Metodo para obtener los libros ordenados por titulo de forma descendente
    public List<Libro> GetLibrosOrdenados() => libros.OrderByDescending(l => l.Titulo).ToList();





}
