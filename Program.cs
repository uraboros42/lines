using System;
using System.Collections.Generic;
using System.Text;

// Задание 1: Метод конкатенации двух строк
string ConcatenateStrings(string firstString, string secondString)
{
    return firstString + secondString;
}

// Задание 2: Метод приветствия с использованием $ string и escape последовательности
string GreetUser(string name, int age)
{
    return $"Hello, {name}! You are {age} years old.\nNice to meet you!";
}

// Задание 3: Метод анализа строки (количество символов, верхний и нижний регистр)
string AnalyzeString(string inputString)
{
    int charCount = inputString.Length;
    string upperCase = inputString.ToUpper();
    string lowerCase = inputString.ToLower();
    
    return $"Character count: {charCount}\nUpper case: {upperCase}\nLower case: {lowerCase}";
}

// Задание 4: Метод получения первых 5 символов строки
string GetFirstFiveCharacters(string inputString)
{
    if (inputString.Length >= 5)
    {
        return inputString.Substring(0, 5);
    }
    return inputString;
}

// Задание 5: Метод объединения массива строк в StringBuilder
StringBuilder CombineStringsToBuilder(string[] words)
{
    StringBuilder builder = new StringBuilder();
    
    for (int i = 0; i < words.Length; i++)
    {
        builder.Append(words[i]);
        if (i < words.Length - 1)
        {
            builder.Append(" ");
        }
    }
    
    return builder;
}

// Задание 6: Метод замены слов в строке
string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
{
    return inputString.Replace(wordToReplace, replacementWord);
}

// ================================
// Примеры проверки для каждого метода
// ================================

Console.WriteLine("=== ЗАДАНИЕ 1: Конкатенация строк ===");
string concat1 = ConcatenateStrings("Hello, ", "World!");
Console.WriteLine($"Результат: {concat1}");
Console.WriteLine($"Ожидается: Hello, World!");
Console.WriteLine($"Пройдено: {concat1 == "Hello, World!"}\n");

Console.WriteLine("=== ЗАДАНИЕ 2: Приветствие пользователя ===");
string greeting = GreetUser("Alice", 25);
Console.WriteLine("Результат:");
Console.WriteLine(greeting);
Console.WriteLine("\nОжидается:");
Console.WriteLine("Hello, Alice! You are 25 years old.\nNice to meet you!");
Console.WriteLine($"Пройдено: {greeting == "Hello, Alice! You are 25 years old.\nNice to meet you!"}\n");

Console.WriteLine("=== ЗАДАНИЕ 3: Анализ строки ===");
string analysis = AnalyzeString("CSharp");
Console.WriteLine("Результат:");
Console.WriteLine(analysis);
Console.WriteLine("\nОжидается содержать:");
Console.WriteLine("- Character count: 6");
Console.WriteLine("- Upper case: CSHARP");
Console.WriteLine("- Lower case: csharp\n");

Console.WriteLine("=== ЗАДАНИЕ 4: Первые 5 символов ===");
string firstFive = GetFirstFiveCharacters("Programming");
Console.WriteLine($"Результат: {firstFive}");
Console.WriteLine($"Ожидается: Progr");
Console.WriteLine($"Пройдено: {firstFive == "Progr"}\n");

Console.WriteLine("=== ЗАДАНИЕ 5: StringBuilder ===");
string[] words = { "The", "quick", "brown", "fox" };
StringBuilder result = CombineStringsToBuilder(words);
Console.WriteLine($"Результат: {result}");
Console.WriteLine($"Ожидается: The quick brown fox");
Console.WriteLine($"Пройдено: {result.ToString() == "The quick brown fox"}\n");

Console.WriteLine("=== ЗАДАНИЕ 6: Замена слов ===");
string replaceResult = ReplaceWords("Hello world", "world", "universe");
Console.WriteLine($"Результат: {replaceResult}");
Console.WriteLine($"Ожидается: Hello universe");
Console.WriteLine($"Пройдено: {replaceResult == "Hello universe"}\n");

// Дополнительные примеры для проверки
Console.WriteLine("=== ДОПОЛНИТЕЛЬНЫЕ ПРИМЕРЫ ===");

Console.WriteLine("\n--- Задание 1 (доп. пример) ---");
string concat2 = ConcatenateStrings("Good ", "morning!");
Console.WriteLine($"Результат: {concat2}");

Console.WriteLine("\n--- Задание 2 (доп. пример) ---");
string greeting2 = GreetUser("Bob", 30);
Console.WriteLine(greeting2);

Console.WriteLine("\n--- Задание 3 (доп. пример) ---");
string analysis2 = AnalyzeString("Test");
Console.WriteLine(analysis2);

Console.WriteLine("\n--- Задание 4 (доп. пример) ---");
string firstFive2 = GetFirstFiveCharacters("Coding");
Console.WriteLine($"Результат: {firstFive2}");

Console.WriteLine("\n--- Задание 5 (доп. пример) ---");
string[] words2 = { "I", "love", "C#" };
StringBuilder result2 = CombineStringsToBuilder(words2);
Console.WriteLine($"Результат: {result2}");

Console.WriteLine("\n--- Задание 6 (доп. пример) ---");
string replaceResult2 = ReplaceWords("The cat and the dog are here", "the", "a");
Console.WriteLine($"Результат: {replaceResult2}");
