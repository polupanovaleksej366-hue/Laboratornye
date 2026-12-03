using System;
using System.Collections.Generic;
namespace GeneticSearch
{
    class Program
    {
        static void Main(string[] args)
        {
           // Tests.RunTests();
            Console.WriteLine("=== ГЕНЕТИЧЕСКИЙ ПОИСК ===");
            Console.WriteLine();
            Console.Write("Введите имя файла с последовательностями (белки): ");
            string sequencesFile = Console.ReadLine();
            Console.Write("Введите имя файла с командами: ");
            string commandsFile = Console.ReadLine();
            Console.Write("Введите имя выходного файла: ");
            string outputFile = Console.ReadLine();
            Console.Write("Введите имя автора (Enter — по умолчанию): ");
            string inputAuthor = Console.ReadLine();
            string authorName = string.IsNullOrWhiteSpace(inputAuthor) ? "Неизвестный автор" : inputAuthor;
            Console.WriteLine();
            Console.WriteLine("=== ГЕНЕТИЧЕСКИЙ ПОИСК ===");
            Console.WriteLine($"Файл последовательностей: {sequencesFile}");
            Console.WriteLine($"Файл команд: {commandsFile}");
            Console.WriteLine($"Выходной файл: {outputFile}");
            Console.WriteLine($"Автор: {authorName}");
            Console.WriteLine();
            List<Protein> data = FileIO.ReadData(sequencesFile);
            Console.WriteLine($"Загружено белков: {data.Count}");
            List<Command> commands = FileIO.ReadCommands(commandsFile);
            Console.WriteLine($"Загружено команд: {commands.Count}");
            Console.WriteLine();
            CommandProcessor.Process(data, commands, outputFile, authorName);
            Console.WriteLine($"Готово! Результат записан в файл: {outputFile}");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}