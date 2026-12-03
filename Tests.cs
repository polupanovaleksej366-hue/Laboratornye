using System;
namespace GeneticSearch
{
    class Tests
    {
        public static void RunTests()
        {
            Console.WriteLine("=== ТЕСТ: Coding.Decoding ===\n");
            var cases = new (string input, string expected, string description)[]
            {
                ("SIIK",  "SIIK",  "Без цифр — строка без изменений"),
                ("A",     "A",     "Одна буква"),
                ("",      "",      "Пустая строка"),
                ("3A",    "AAA",   "3A — три буквы A"),
                ("8A",    "AAAAAAAA", "8A — восемь букв A"),
                ("9A",    "AAAAAAAAA", "9A — максимальная серия"),
                ("3TCGC4TC", "TTTCGCTTTTC", "Серии и одиночные буквы между ними"),
                ("8ATA3TCGC4TC5ATTGTCAGATGAGAG6AT4A",
                 "AAAAAAAATATTTCGCTTTTCAAAAATTGTCAGATGAGAGAAAAAATAAAA",
                 "Пример из задания целиком")
            };
            int passed = 0;
            foreach (var (input, expected, description) in cases)
            {
                string actual = Coding.Decoding(input);
                bool ok = actual == expected;
                Console.WriteLine($"Тест: {description}");
                Console.WriteLine($"  Вход:      \"{input}\"");
                Console.WriteLine($"  Ожидалось: \"{expected}\"");
                Console.WriteLine($"  Получено:  \"{actual}\"");
                Console.WriteLine($"  Результат: {(ok ? "ВЕРНО" : "НЕВЕРНО")}");
                Console.WriteLine();
                if (ok) passed++;
            }
            Console.WriteLine($"--- Итого: {passed} из {cases.Length} тестов пройдено ---");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}