/*
using System;

class Persona
{
    public string Nombre;
    public int Edad;
    public float Altura;
    public string Sexo;
    public float Peso;

    public void Saludar()
    {
      //  Console.WriteLine("Hola, soy " + Nombre + " tengo, " + Edad + " mido, " + Altura + " soy de sexo, " + Sexo + " y peso " + Peso+" libras.");
        Console.WriteLine($"Hola, soy {Nombre} tengo {Edad} años, mido {Altura}mts., soy de sexo {Sexo} y peso {Peso} libras");
    }
}

class Program
{
    static void Main()
    {
        Persona alumno = new Persona();
        alumno.Nombre = "Luis Pedro";
        alumno.Edad = 25;
        alumno.Altura = 1.70F;
        alumno.Sexo = "Masculino";
        alumno.Peso = 1.65F;
        alumno.Saludar();
    }
}
*/







/*
using System;

class Persona
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public void Saludar()
    {
        Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años.");
    }
}

class Program
{
    static void Main()
    {
        Persona alumno = new Persona();
        alumno.Nombre = "Juan Diego";
        alumno.Edad = 25;
        alumno.Saludar();
    }
}
*/


/*
using System;

class Vehiculo
{
    public string Marca;
    public int Año;
    public string Modelo;

    public void MostrarDatos()
    {
        Console.WriteLine("Marca: " + Marca + ", Año: " + Año + ", Modelo: " + Modelo);
    }
}

class Program
{
    static void Main()
    {
        Vehiculo carro1 = new Vehiculo();
        carro1.Marca = "Toyota";
        carro1.Año = 2020;
        carro1.Modelo = "Hilux";

        Vehiculo carro2 = new Vehiculo();
        carro2.Marca = "Honda";
        carro2.Año = 2022;
        carro2.Modelo = "CRV";

        carro1.MostrarDatos();
        carro2.MostrarDatos();
    }
}
*/



/*
using System;

class Libro
{
    public string? Titulo;
    public string? Autor;
    public int AnioPublicacion;

    public void MostrarInfo()
    {
        Console.WriteLine($"Título: {Titulo}, Autor: {Autor}, Año de Publicación: {AnioPublicacion}");
    }
}

class Program
{
    static void Main()
    {
        Libro libro1 = new Libro();
        libro1.Titulo = "Cien Años de Soledad";
        libro1.Autor = "Gabriel García Márquez";
        libro1.AnioPublicacion = 1967;

        Libro libro2 = new Libro();
        libro2.Titulo = "1984";
        libro2.Autor = "George Orwell";
        libro2.AnioPublicacion = 1949;

        libro1.MostrarInfo();
        libro2.MostrarInfo();
    }
}
*/

/*
using System;

class Libro
{
    public string? Titulo { get; set; }
    public string? Autor { get; set; }
    public int AnioPublicacion { get; set; }

    public void MostrarInfo()
    {
        Console.WriteLine(">>>>>>>>>>>INFORMACIÓN DEL LIBRO<<<<<<<<<<");
        Console.WriteLine($"Título:  {Titulo}\nAutor: {Autor} \nAño de Publicación: {AnioPublicacion}");
    }
}

class Program
{
    static void Main()
    {
        string opcion;
        do
        {
            Console.WriteLine("DATOS DE UN LIBRO");
            Libro libro1 = new Libro();
            Console.WriteLine("Ingrese el título del libro:");
            libro1.Titulo = Console.ReadLine();
            Console.WriteLine("Ingrese el autor del libro:");
            libro1.Autor = Console.ReadLine();
            Console.WriteLine("Ingrese el año de publicación del libro:");
            libro1.AnioPublicacion = int.Parse(Console.ReadLine() ?? "0");
            libro1.MostrarInfo();

            Console.WriteLine("¿Desea ingresar otro libro? (S/N)");
            opcion = Console.ReadLine()?.ToUpper() ?? "N";

        } while (opcion == "S");

        Console.WriteLine("Gracias por usar el programa.");
    }
     
    
}
*/


using System;

class Producto
{
    public string? Descripcion { get; set; }
    public double Precio { get; set; }
    public int Cantidad { get; set; }

    public double CalcularValorTotal()
    {
        return Precio * Cantidad;
    }
}

class Program
{
    static void Main()
    {
        Producto producto = new Producto();
        producto.Descripcion = "Laptop";
        producto.Precio = 10500.00;
        producto.Cantidad = 2;

        double valorTotal = producto.CalcularValorTotal();
        Console.WriteLine($"El valor total de {producto.Cantidad} {producto.Descripcion}(s) es: Q.{valorTotal}");
    }
}