using PromedioEscolar;
using System;
class Program
{
    static void Main(string[] args)
    {
        double[] notasAlumno1 = { 8, 7, 9 };
        Estudiante estudiante1 = new Estudiante("Juan", notasAlumno1);
        Console.WriteLine("Alumno: " + estudiante1.Nombre);
        Console.WriteLine("Promedio: " + estudiante1.calcularPromedio());
        Console.WriteLine("Estado: " + estudiante1.estadoFinal());
        Console.WriteLine();
        double[] notasAlumno2 = { 4, 5, 3 };
        Estudiante estudiante2 = new Estudiante("Pablo", notasAlumno2);
        Console.WriteLine("Alumno: " + estudiante2.Nombre);
        Console.WriteLine("Promedio: " + estudiante2.calcularPromedio());
        Console.WriteLine("Estado: " + estudiante2.estadoFinal());
        Console.ReadLine();
    }
}