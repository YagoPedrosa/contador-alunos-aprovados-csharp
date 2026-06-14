using System.Globalization;

namespace ex002
{
    class Program
    {
        static void Main(string[] args)
        {
            const int totalAlunos = 2;
            const int totalNotas = 4;
            double[] medias = new double[totalAlunos];
            int alunosAprovados = 0;

            Console.WriteLine("Contador de alunos com media igual ou maior que 7");
            Console.WriteLine();

            for (int aluno = 0; aluno < totalAlunos; aluno++)
            {
                double soma = 0.0;

                Console.WriteLine($"Aluno {aluno + 1}");

                for (int nota = 0; nota < totalNotas; nota++)
                {
                    soma += LerNota(nota + 1);
                }

                medias[aluno] = soma / totalNotas;
                Console.WriteLine($"Media do aluno {aluno + 1}: {medias[aluno]:F1}");
                Console.WriteLine();

                if (medias[aluno] >= 7)
                {
                    alunosAprovados++;
                }
            }

            string textoAluno = alunosAprovados == 1 ? "aluno" : "alunos";
            Console.WriteLine($"{alunosAprovados} {textoAluno} com media igual ou maior que 7.");
        }

        static double LerNota(int numeroNota)
        {
            while (true)
            {
                Console.Write($"Digite a {numeroNota}a nota: ");
                string? entrada = Console.ReadLine();

                bool notaValida = double.TryParse(
                    entrada?.Replace(',', '.'),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out double nota
                );

                if (notaValida && nota >= 0 && nota <= 10)
                {
                    return nota;
                }

                Console.WriteLine("Informe uma nota valida entre 0 e 10.");
            }
        }
    }
}
