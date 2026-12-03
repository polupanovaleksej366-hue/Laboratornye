using System;
using System.Collections.Generic;
using System.IO;
namespace GeneticSearch
{
    class FileIO
    {
        public static List<Command> ReadCommands(string filename)
        {
            StreamReader reader = new StreamReader(filename);
            List<Command> commands = new List<Command>();
            Command command;
            command.name = string.Empty;
            command.parameter1 = string.Empty;
            command.parameter2 = string.Empty;
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                string[] parts = line.Split('\t');
                if (parts.Length <= 3)
                {
                    if (parts.Length == 2)
                    {
                        command.name = parts[0];
                        command.parameter1 = parts[1];
                        command.parameter2 = string.Empty;
                    }
                    else  
                    {
                        command.name = parts[0];
                        command.parameter1 = parts[1];
                        command.parameter2 = parts[2];
                    }
                    commands.Add(command);
                }
                else
                {
                    Console.WriteLine($"Некорректный ввод ");
                }
            }
            reader.Close();
            return commands;
        }
        public static List<Protein> ReadData(string filename)
        {
            StreamReader reader = new StreamReader(filename);
            List<Protein> data = new List<Protein>();
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                string[] parts = line.Split('\t');
                Protein protein;
                protein.name = parts[0];
                protein.organism = parts[1];
                protein.amino_acids = Coding.Decoding(parts[2]);
                data.Add(protein);
            }
            reader.Close();
            return data;
        }
    }
}