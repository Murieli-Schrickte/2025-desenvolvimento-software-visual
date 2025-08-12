using System;

class Program
{
    static void Main()
    {
        // 1 - Criar um array/vetor para receber 100 posições
        int[] vetor = new int[100];
        Random random = new Random();

        // 2 - Criar um laço de repetição para percorrer o vetor
        // 3 - Preencher cada posição com um valor aleatório
        for (int i = 0; i < vetor.Length; i++)
        {
            vetor[i] = random.Next(1000); // Valores aleatórios entre 0 e 999
        }

        // 4 - Imprimir o vetor com valores aleatórios
        Console.WriteLine("Vetor original:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write(vetor[i] + " ");
        }
        Console.WriteLine();

        // 5 - Percorrer o vetor com valores aleatórios
        // 6 - Comparar a posição atual com a próxima
        // 7 - Se a posição atual for maior, inverte os valores
        bool trocou;
        do
        {
            trocou = false;

            // 9 - Percorrer o vetor com valores aleatórios
            // 10 - Percorrer o vetor até ordenar ele todo
            for (int i = 0; i < vetor.Length - 1; i++)
            {
                int atual = vetor[i];      // Variável atual
                int proxima = vetor[i + 1]; // Variável próxima

                if (atual > proxima)
                {
                    int aux = atual;
                    vetor[i] = proxima;
                    vetor[i + 1] = aux;

                    // Marcar que houve troca
                    trocou = true;
                }
            }
        } while (trocou);
        
        // 8 - Imprime o vetor com valores ordenados
        Console.WriteLine("Vetor ordenado:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write(vetor[i] + " ");
        }
        Console.WriteLine();

        // 11 - Para ordenar de forma decrescente, basta inverter a comparação:
    }
}
