using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[100];
        Random random = new Random();


        for (int i = 0; i < vetor.Length; i++)
        {
            vetor[i] = random.Next(1000);
        }

        Console.WriteLine("Vetor original:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write(vetor[i] + " ");
        }
        Console.WriteLine();

        Array.Sort(vetor);
        Console.WriteLine("Vetor ordenado:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write(vetor[i] + " ");
        }
        Console.WriteLine();
    }
    }