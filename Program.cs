using System;
using System.Data.SqlTypes;
class Program
{
    static void Main()
    {
     //1)
        string nombre = "Felipe";
        int edad = 18;
        double altura = 1.72;
        string ciudad = "Santa Fe";

        Console.WriteLine("nombre: " + nombre + "-tipo:" + nombre.GetType());
        Console.WriteLine("edad:" + edad + "-tipo:" + edad.GetType());
        Console.WriteLine("altura:" + altura + "-tipo:" + altura.GetType());
        Console.WriteLine("ciudad:" + ciudad + "-tipo:" + ciudad.GetType());
        
     //2)   
        bool esMayorDeEdad = true;
        int edadFutura = edad + 10;
        Console.WriteLine("¿Es mayor de edad?:" + esMayorDeEdad);
        Console.WriteLine("En 10 años tendre:" + edadFutura);

     //3)
        char inicial ='F';
        Console.WriteLine("Mi inicial es: " + inicial);
        Console.WriteLine("Hola soy " + nombre + "de" + ciudad);

      //4)  
     Console.WriteLine(nombre);
      Console.WriteLine(edad);
      Console.WriteLine(altura);
      Console.WriteLine(ciudad);
      Console.WriteLine(esMayorDeEdad);
      Console.WriteLine(inicial);

      //5)
      string frase = $"Hola, mi nombre es {nombre}, vivo en {ciudad} y mi inicial es la {inicial}.";
      Console.WriteLine(frase);

      //6)
      string EdadError = 20;
      string NombreError;
      Console.WriteLine(NombreError);

     // 7. Intentar asignar un string a un int (ver error del compilador) 
      // Se comenta con // para que el programa pueda ejecutarse. 
      // int numeroError = "20"; 
      // // Nota: Esto daría error CS0029 porque no se puede convertir texto a número. 
     
       // 8. Declarar una variable sin asignar e intentar usarla (ver error) 
      // Se comenta con // para que el programa pueda ejecutarse. 
      // int puntaje; 
      // Console.WriteLine(puntaje); 
      // Nota: Esto daría error CS0165 porque la variable no tiene valor inicial.

    }
}