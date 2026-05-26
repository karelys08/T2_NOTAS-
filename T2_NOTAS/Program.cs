using System; 

namespace T2_NOTAS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ingrese cantidad de notas :");
            int Cnt_NOTAS = int.Parse(Console.ReadLine());
            double[] notas = new double[Cnt_NOTAS];

            for (int i = 0; i < Cnt_NOTAS; i++)
            {
                double nota;
                do
                {
                    Console.WriteLine($"ingrese nota {i + 1} :");
                    nota = double.Parse(Console.ReadLine());
                    if (nota < 0 || nota > 20)
                    {
                        Console.WriteLine("nota invalida, ingrese una nota entre 0 y 20.");
                    }
                }
                 while (nota < 0 || nota > 20);
                notas[i] = nota;
            }
            double promedio = 0;
            double mayor = 0;
            double menor = 0;

            CalcularPromedio(notas, ref promedio, ref mayor, ref menor); 

            Console.WriteLine("---Reporte de notas---"); 
            Console.WriteLine(" notas ingresadas"); 
            for (int i = 0; i < notas.Length ; i++ )
            {
                Console.WriteLine(notas[i]+ " ");
            }
           Console.WriteLine($"el promedio es : {promedio}");
            Console.WriteLine($"la nota mayor es : {mayor}");  
            Console.WriteLine($"la nota menor es : {menor}");
            int aprobados = ContarAprob(notas);
            double porcentajeAprobados = (double)aprobados / Cnt_NOTAS * 100;
            Console.WriteLine($"cantidad de aprobados : {aprobados},{porcentajeAprobados}%");
            int desaprobados = Cnt_NOTAS - aprobados;
            double porcentajeDesaprobados = (double)desaprobados / Cnt_NOTAS * 100;
            Console.WriteLine($"cantidad de desaprobados : {desaprobados},{porcentajeDesaprobados}%");
            if(porcentajeDesaprobados > 75 )
            {
                Console.WriteLine("ALERTA: MAS DEL 75% DE LOS ESTUDIANTES ESTAN DESAPROBANDO ESTE CURSO");; 

            }
           
        }
        static void CalcularPromedio(double[] notas, ref double promedio , ref double mayor , ref double menor)
        {
            double suma = 0 ;
            mayor = notas[0];
            menor = notas[0];
            for (int i = 0; i < notas.Length; i++)
            {
               suma = suma + notas[i];
               if (notas[i] > mayor)
               {
                   mayor = notas[i];
               }
               if (notas[i] < menor)
               {
                   menor = notas[i];
               }
            }
            promedio = suma / notas.Length;
        }
        static int ContarAprob(double[] notas)
        {
            int aprobados = 0 ;
            for (int i = 0; i < notas.Length; i++)
            {
                if (notas[i] >= 12 )
                {
                    aprobados++;
                }
            }
            return aprobados;
        }
    
    }
}
