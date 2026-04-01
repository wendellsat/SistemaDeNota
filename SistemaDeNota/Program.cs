using System;

namespace SistemaDeNota
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            double[] notas;
            string[] nomes;
            // adiciona nomes dos alunos 

            Console.Write("Quantos alunos: ");
            n = int.Parse(Console.ReadLine());

            if (n == 0)
            {
                Console.WriteLine("Nenhum aluno informado.");
                return;
            }


            notas = new double[n];
            nomes = new string[n];// Array para guardar os nomes

            // Entrada de dados com nomes
            for (int i = 0; i < n; i++)
            {

                Console.Write($"Nome do aluno {i + 1}: ");
                nomes[i] = Console.ReadLine();
                Console.Write($"Nota do aluno {i + 1}: ");
                notas[i] = double.Parse(Console.ReadLine());
                notas[i] = double.Parse(Console.ReadLine());
            }
            // calcular soma e média
            double soma = 0;

            for (int i = 0; i < n; i++)
            {
                soma = soma + notas[i];
            }

            double media = soma / n;

            //mostrar resultados
            Console.WriteLine("\n=== RESULTADOS ===");
            Console.WriteLine($"Média da turma: {media:F2}");
            Console.WriteLine("\nSituação dos alunos");

            // mostrar quem passou ou reprovou

            int aprovados = 0;
            int recuperacao = 0;
            int reprovados = 0;

            for (int i = 0; i < n; i++)
            {
                string situacao;
                if (notas[i] >= 7.0)
                {
                    situacao = "APROVADO";
                    aprovados++;
                }
                else if (notas[i] >= 5.0)
                {
                    situacao = "RECUPERAÇÃO";
                    recuperacao++;
                }
                else
                {
                    situacao = "REPROVADO";
                    reprovados++;
                }

                Console.WriteLine($"{nomes[i]}: {notas[i]:F2} - {situacao}");
            }

            Console.WriteLine("\nResumo:");
            Console.WriteLine($"Aprovados: {aprovados}");
            Console.WriteLine($"Recuperação: {recuperacao}");
            Console.WriteLine($"Reprovados: {reprovados}");

            // mostrar maior e menor nota
            double maiorNota = notas[0];
            double menorNota = notas[0];
            string maiorAluno = nomes[0];
            string menorAluno = nomes[0];

            for (int j = 1; j < n; j++)
            {
                if (notas[j] > maiorNota)
                {
                    maiorNota = notas[j];
                    maiorAluno = nomes[j];
                }
                if (notas[j] < menorNota)
                {
                    menorNota = notas[j];
                    menorAluno = nomes[j];
                }

            }
            Console.WriteLine($"Maior nota: {maiorAluno} - {maiorNota:F2}");
            Console.WriteLine($"Menor nota: {menorAluno} - {menorNota:F2}");

        }
    }
}

