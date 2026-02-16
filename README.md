# Домашнее задание: Работа со строками в C#

## Описание
Проект содержит решение всех 6 заданий по работе со строками в C#. Реализованы методы с использованием операторов верхнего уровня (top-level statements).

## Структура проекта
- `Program.cs` - основной файл с методами и примерами использования
- `HomeWork.csproj` - файл конфигурации проекта

## Реализованные методы

### Задание 1: ConcatenateStrings
**Описание:** Метод конкатенирует две строки.
```csharp
string ConcatenateStrings(string firstString, string secondString)
```
**Пример:** `ConcatenateStrings("Hello, ", "World!")` → `"Hello, World!"`

### Задание 2: GreetUser
**Описание:** Метод приветствия пользователя с использованием интерполяции строк и escape-последовательности для новой строки.
```csharp
string GreetUser(string name, int age)
```
**Пример:** `GreetUser("Alice", 25)` → `"Hello, Alice! You are 25 years old.\nNice to meet you!"`

### Задание 3: AnalyzeString
**Описание:** Анализирует строку и возвращает информацию о количестве символов, версии в верхнем и нижнем регистре.
```csharp
string AnalyzeString(string inputString)
```
**Методы используются:** `Length`, `ToUpper()`, `ToLower()`

### Задание 4: GetFirstFiveCharacters
**Описание:** Возвращает первые 5 символов строки, используя метод `Substring`.
```csharp
string GetFirstFiveCharacters(string inputString)
```
**Пример:** `GetFirstFiveCharacters("Programming")` → `"Progr"`

### Задание 5: CombineStringsToBuilder
**Описание:** Объединяет массив строк в один `StringBuilder` с разделением элементов пробелами. Использует метод `Append` (а не `AppendLine`, так как нужны элементы в одном предложении).
```csharp
StringBuilder CombineStringsToBuilder(string[] words)
```
**Пример:** `CombineStringsToBuilder(new[] { "The", "quick", "brown", "fox" })` → `"The quick brown fox"`

### Задание 6: ReplaceWords
**Описание:** Заменяет все вхождения одного слова на другое в строке.
```csharp
string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
```
**Пример:** `ReplaceWords("Hello world", "world", "universe")` → `"Hello universe"`

## Результаты выполнения
Все 6 заданий выполнены и протестированы:
- ✓ Задание 1 - Конкатенация строк
- ✓ Задание 2 - Приветствие пользователя с форматированием
- ✓ Задание 3 - Анализ строки (длина, верхний/нижний регистр)
- ✓ Задание 4 - Получение первых 5 символов
- ✓ Задание 5 - Объединение массива строк в StringBuilder
- ✓ Задание 6 - Замена слов в строке

## Дополнительные примеры
В коде также реализованы дополнительные примеры использования каждого метода для демонстрации работы.
