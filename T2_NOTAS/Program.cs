using System; 

namespace T2_NOTAS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ingrese cantidad de notas :");
            int Cnt_NOTAS = int.Parse(Console.ReadLine());
            double[] NOTAS = new double[Cnt_NOTAS];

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
                NOTAS[i] = nota;
            }


        }
    
    }
}
