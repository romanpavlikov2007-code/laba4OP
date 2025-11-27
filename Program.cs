// ---ЛАБАРАТОРНАЯ РАБОТА ПО ОСНОВАМ ПРОГРАММИРОВАНИЯ НОМЕР 4---
using System;
using System.ComponentModel.Design;
using System.Diagnostics;

class Program
{
    static char[,] field = new char[5, 5];
    static bool[,] mines = new bool[5, 5];
    static bool[,] opened = new bool[5, 5];
    static int totalMines = 5;
    static int safeCells = 20;

    static void Main()
    {
        bool exitProgram = false;
        while (!exitProgram)
        {
            Console.WriteLine("1: Игра отгадай ответ");
            Console.WriteLine("2: Об авторе");
            Console.WriteLine("3: Сортировка массива");
            Console.WriteLine("4: Игра");
            Console.WriteLine("5: Выход");
            Console.Write("Выберите пункт меню: ");

            string menuChoice = Console.ReadLine();

            switch (menuChoice)
            {
                case "1":
                    GuessAnswerGame();
                    break;
                case "2":
                    AuthorInfo();
                    break;
                case "3":
                    MassivMetod();
                    break;
                case "4":
                    PlayGame();
                    break;
                case "5":
                    exitProgram = ConfirmExit();
                    break;

                default:
                    Console.WriteLine("Ошибка! Введите число от 1 до 5");
                    Console.ReadKey();
                    break;

            }


        }
    }

    static void PlayGame()
    {
        InitializeGame();

        while (true)
        {
            Console.Clear();
            DisplayField();

            if (safeCells == 0)
            {
                Console.WriteLine("Поздравляем! Вы выиграли!");
                break;
            }

            Console.Write("Введите координаты (например А1): ");
            string input = Console.ReadLine().ToUpper();

            if (!IsValidInput(input))
            {
                Console.WriteLine("Неверный ввод! Нажмите любую клавишу");
                Console.ReadKey();
                continue;
            }

            int row = input[0] - 'A';
            int col = input[1] - '1';

            if (opened[row, col])
            {
                Console.WriteLine("Эта клетка уже открыта! Нажмите любую клавишу");
                Console.ReadKey();
                continue;
            }

            if (mines[row, col])
            {
                Console.Clear();
                RevealAllMines();
                DisplayField();
                Console.WriteLine("Вы проиграли! Найдена мина!");
                break;
            }
            else
            {
                OpenCell(row, col);
            }
        }

        Console.WriteLine("Нажмите любую клавишу для возврата в меню");
        Console.ReadKey();
    }

    static void InitializeGame()
    {
        // Очищаем поля
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                field[i, j] = '?';
                mines[i, j] = false;
                opened[i, j] = false;
            }
        }

        // Размещаем мины
        Random random = new Random();
        int placedMines = 0;

        while (placedMines < totalMines)
        {
            int row = random.Next(0, 5);
            int col = random.Next(0, 5);

            if (!mines[row, col])
            {
                mines[row, col] = true;
                placedMines++;
            }
        }

        safeCells = 20;
    }

    static void DisplayField()
    {
        Console.WriteLine("  1 2 3 4 5");

        for (int i = 0; i < 5; i++)
        {
            Console.Write((char)('A' + i) + " ");

            for (int j = 0; j < 5; j++)
            {
                Console.Write(field[i, j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    static bool IsValidInput(string input)
    {
        if (input.Length != 2)
            return false;

        char letter = input[0];
        char number = input[1];

        return letter >= 'A' && letter <= 'E' && number >= '1' && number <= '5';
    }

    static void OpenCell(int row, int col)
    {
        opened[row, col] = true;
        safeCells--;

        // Считаем мины вокруг
        int mineCount = 0;

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                int newRow = row + i;
                int newCol = col + j;

                if (newRow >= 0 && newRow < 5 && newCol >= 0 && newCol < 5)
                {
                    if (mines[newRow, newCol])
                    {
                        mineCount++;
                    }
                }
            }
        }

        field[row, col] = mineCount == 0 ? 'X' : (char)(mineCount + '0');
    }

    static void RevealAllMines()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (mines[i, j])
                {
                    field[i, j] = '*';
                }
            }
        }
    }
    static void GuessAnswerGame()
    {
        Console.Clear();
        double a, b;
        a = DoubleParse("Введите число a: ");
        b = DoubleParse("Введите число b: ");

        double result = CalculateFunction(a, b);

        Guess(result);

        Console.WriteLine($"Ответ: {result}");
        Console.ReadKey();
    }

    static void Guess(double result)
    {
        for (int i = 3; i > 0; i--)
        {
            Console.WriteLine($"Кол-во попыток: {i}");
            double guess = DoubleParse("Ваш ответ: ");
            if (guess == result)
            {
                Console.WriteLine("Верно");
                i = 0;
            }
            else
            {
                Console.WriteLine("Неверно");
            }

        }
    }
    static double CalculateFunction(double a, double b)
    {
        double result =  (-4 * Math.Pow(Math.Sin(3 * a), 3) + Math.Sqrt(b) / Math.Log(b + 2));
        return Math.Round(result, 2);

    }
    static void AuthorInfo()
    {
        Console.WriteLine("ФИО: Павликов Роман Павлович");
        Console.WriteLine("Группа: 6105-090301D");
        Console.ReadKey();

    }

    static int IntegerParse(string message)
    {
        int result;
        Console.WriteLine(message);
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine(message);
        }
        return result;
    }
    static double DoubleParse(string message)
    {
        double result;
        Console.WriteLine(message);
        while (!double.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine(message);
        }
        return result;
    }


    static int ArrayInput()
    {
        int n;
        do
        {
            n = IntegerParse("Введите размер массива: ");
            if (n < 1)
            {
                Console.WriteLine("Размер должен быть больше нуля");
            }
            else if (n > 10)
            {
                Console.WriteLine("Размер не должен быть больше 10");
            }
        }
        while (n < 1 || n > 10);
        return n;
    }


    static void MassivMetod()
    {
        int arraySize = ArrayInput();
        int[] originalArray = ArrayInitialization(arraySize);

        Console.WriteLine("Исходный массив:");
        PrintArray(originalArray);

        int[] arrayForGnome = ArrayClone(originalArray);
        int[] arrayForSelection = ArrayClone(originalArray);

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        int[] SelectionResult = SelectionSort(arrayForSelection);
        stopwatch.Stop();
        long SelectionTime = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        int[] GnomeResult = GnomeSort(arrayForGnome);
        stopwatch.Stop();
        long GnomeTime = stopwatch.ElapsedMilliseconds;

        Console.WriteLine("Массив после сортировки выбором: ");
        PrintArray(arrayForSelection);

        Console.WriteLine("Массив после гномьей сортировки: ");
        PrintArray(arrayForGnome);

        Console.WriteLine($"Время выполнения сортировки выбором - {SelectionTime} миллисекунд");
        Console.WriteLine($"Время выполнения сортировки гномьей - {GnomeTime} миллисекунд");
        if (SelectionTime < GnomeTime)
        {
            Console.WriteLine($"Сортировка Шелла быстрее сортировки пузырьком на {GnomeTime - SelectionTime} миллисекунд");
        }
        else
        {
            Console.WriteLine($"Сортировка Пузырьком быстрее сортировки Шелла на {SelectionTime - GnomeTime} миллисекунд");
        }
        Console.ReadKey();
    }

    static int[] FillArray(int[] array)
    {
        Random rnd = new Random();
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = rnd.Next(-10, 10);
        }
        return array;
    }

    static int[] SelectionSort(int[] array)
    {
        int n = array.Length;
      
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < n; j++)
            {
                if (array[j] < array[minIndex])
                {
                    minIndex = j;
                }
               
            }

     
            if (minIndex != i)
            {
                int temp = array[i];
                array[i] = array[minIndex];
                array[minIndex] = temp;
            }
        }
        return array;
    }

    static int[] GnomeSort(int[] array)
    {
        int index = 0;
        int n = array.Length;

        while (index < n)
        {
            if (index == 0)
            {
                index++;
            }

            if (array[index] >= array[index - 1])
            {
                index++;
            }
            else
            {
                int temp = array[index];
                array[index] = array[index - 1];
                array[index - 1] = temp;
                index--;
            }
        }
        return array;
    }

static void PrintArray(int[] array)
{
    if (array.Length > 10)
    {
        Console.WriteLine("Размер массива не может быть более 10");

    }
    else
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i] + " ");
        }
    }
    Console.WriteLine();
}
        static int[] ArrayInitialization(int size)
        {
            int[] array = new int[size];
            FillArray(array);

            return array;
        }
        static int[] ArrayClone(int[] array)
        {
            int[] arrayClone = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                arrayClone[i] = array[i];
            }
            return arrayClone;
        }



static bool ConfirmExit()
    {
        while (true)
        {
            Console.Write("Вы хотите выйти? (д/н): ");
            string answer = Console.ReadLine().ToLower();

            if (answer == "д")
            {
                return true;
            }
            else if (answer == "н") 
            {
                return false;
            }
            else
            {
                Console.WriteLine("Введите 'д' или 'н'");
            }
        }
    }

}
