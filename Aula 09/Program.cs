using System;

class Program
{
    static void Main()
    {
        // ========================================
        // ATIVIDADE 1: Lista de Compras
        // ========================================
        Console.WriteLine("=== ATIVIDADE 1: Lista de Compras ===");

        string[] listaDeCompras = { "Arroz", "Feijão", "Batata", "Carne" };

        for (int i = 0; i < listaDeCompras.Length; i++)
        {
            Console.WriteLine(listaDeCompras[i]);
        }

        Console.WriteLine(); // Linha em branco para separar

        // ========================================
        // ATIVIDADE 2: Exibindo Cores
        // ========================================
        Console.WriteLine("=== ATIVIDADE 2: Exibindo Cores ===");

        string[] cores = { "Azul", "Verde", "Vermelho" };

        foreach (string cor in cores)
        {
            Console.WriteLine($"Eu gosto da cor: {cor}");
        }

        Console.WriteLine(); // Linha em branco para separar

        // ========================================
        // ATIVIDADE 3: Tabela de Multiplicação Simples
        // ========================================
        Console.WriteLine("=== ATIVIDADE 3: Tabela de Multiplicação Simples ===");

        int[,] tabela = new int[2, 2];

        // Preenchendo a matriz
        tabela[0, 0] = 2;
        tabela[0, 1] = 4;
        tabela[1, 0] = 3;
        tabela[1, 1] = 6;

        // Exibindo valores específicos
        Console.WriteLine($"Valor na linha 0, coluna 1: {tabela[0, 1]}");
        Console.WriteLine($"Valor na linha 1, coluna 0: {tabela[1, 0]}");

        Console.WriteLine(); // Linha em branco para separar

        // ========================================
        // ATIVIDADE 4: Exibindo um Desenho Simples
        // ========================================
        Console.WriteLine("=== ATIVIDADE 4: Exibindo um Desenho Simples ===");

        char[,] desenho = new char[3, 3];

        // Preenchendo a matriz para formar um 'X'
        desenho[0, 0] = '#';
        desenho[0, 1] = ' ';
        desenho[0, 2] = '#';

        desenho[1, 0] = ' ';
        desenho[1, 1] = '#';
        desenho[1, 2] = ' ';

        desenho[2, 0] = '#';
        desenho[2, 1] = ' ';
        desenho[2, 2] = '#';

        // Exibindo a matriz com laços for aninhados
        for (int linha = 0; linha < 3; linha++)
        {
            for (int coluna = 0; coluna < 3; coluna++)
            {
                Console.Write(desenho[linha, coluna]);
            }
            Console.WriteLine(); // Nova linha após cada linha da matriz
        }
    }
}