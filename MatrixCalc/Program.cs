using System;
using System.Linq;

namespace MatrixCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            MatrixCalculator calculator = new MatrixCalculator();
            calculator.Run();
        }
    }

    public class MatrixCalculator
    {
        private double[,] matrixA;
        private double[,] matrixB;
        private readonly Random random = new Random();

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("======= КАЛЬКУЛЯТОР МАТРИЦ =======");
                Console.WriteLine("1. Создать матрицы");
                Console.WriteLine("2. Заполнить матрицы вручную");
                Console.WriteLine("3. Заполнить матрицы случайными числами");
                Console.WriteLine("4. Сложение матриц");
                Console.WriteLine("5. Умножение матриц");
                Console.WriteLine("6. Найти определитель матрицы");
                Console.WriteLine("7. Найти обратную матрицу");
                Console.WriteLine("8. Транспонировать матрицу");
                Console.WriteLine("9. Решить систему уравнений");
                Console.WriteLine("10. Показать матрицы");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateMatrices();
                            break;
                        case "2":
                            if (CheckMatricesExist()) FillMatricesManually();
                            break;
                        case "3":
                            if (CheckMatricesExist()) FillMatricesRandomly();
                            break;
                        case "4":
                            if (CheckMatricesExist()) AddMatrices();
                            break;
                        case "5":
                            if (CheckMatricesExist()) MultiplyMatrices();
                            break;
                        case "6":
                            if (CheckMatrixAExists()) CalculateDeterminant();
                            break;
                        case "7":
                            if (CheckMatrixAExists()) CalculateInverseMatrix();
                            break;
                        case "8":
                            if (CheckMatrixAExists()) TransposeMatrix();
                            break;
                        case "9":
                            if (CheckMatrixAExists()) SolveEquationSystem();
                            break;
                        case "10":
                            if (CheckMatricesExist()) ShowMatrices();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неверный выбор!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        private void CreateMatrices()
        {
            Console.Write("Введите количество строк (n): ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Введите количество столбцов (m): ");
            int cols = int.Parse(Console.ReadLine());

            matrixA = new double[rows, cols];
            matrixB = new double[rows, cols];

            Console.WriteLine($"Матрицы A и B созданы размером {rows}x{cols}");
        }

        private void FillMatricesManually()
        {
            Console.WriteLine("\nЗаполнение матрицы A:");
            FillMatrix(ref matrixA, "A");

            Console.WriteLine("\nЗаполнение матрицы B:");
            FillMatrix(ref matrixB, "B");

            ShowMatrices();
        }

        private void FillMatrix(ref double[,] matrix, string name)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Введите элемент [{i},{j}] матрицы {name}: ");
                    matrix[i, j] = double.Parse(Console.ReadLine());
                }
            }
        }

        private void FillMatricesRandomly()
        {
            Console.Write("Введите минимальное значение a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введите максимальное значение b: ");
            double b = double.Parse(Console.ReadLine());

            FillMatrixRandomly(ref matrixA, a, b);
            FillMatrixRandomly(ref matrixB, a, b);

            Console.WriteLine("\nМатрицы заполнены случайными числами:");
            ShowMatrices();
        }

        private void FillMatrixRandomly(ref double[,] matrix, double min, double max)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Math.Round(random.NextDouble() * (max - min) + min, 2);
                }
            }
        }

        private void AddMatrices()
        {
            if (matrixA.GetLength(0) != matrixB.GetLength(0) || matrixA.GetLength(1) != matrixB.GetLength(1))
            {
                Console.WriteLine("Ошибка: Матрицы должны быть одинакового размера для сложения!");
                return;
            }

            double[,] result = new double[matrixA.GetLength(0), matrixA.GetLength(1)];

            for (int i = 0; i < matrixA.GetLength(0); i++)
            {
                for (int j = 0; j < matrixA.GetLength(1); j++)
                {
                    result[i, j] = matrixA[i, j] + matrixB[i, j];
                }
            }

            Console.WriteLine("\nРезультат сложения матриц A + B:");
            PrintMatrix(result);
        }

        private void MultiplyMatrices()
        {
            if (matrixA.GetLength(1) != matrixB.GetLength(0))
            {
                Console.WriteLine("Ошибка: Количество столбцов матрицы A должно равняться количеству строк матрицы B!");
                return;
            }

            double[,] result = new double[matrixA.GetLength(0), matrixB.GetLength(1)];

            for (int i = 0; i < matrixA.GetLength(0); i++)
            {
                for (int j = 0; j < matrixB.GetLength(1); j++)
                {
                    for (int k = 0; k < matrixA.GetLength(1); k++)
                    {
                        result[i, j] += matrixA[i, k] * matrixB[k, j];
                    }
                }
            }

            Console.WriteLine("\nРезультат умножения матриц A * B:");
            PrintMatrix(result);
        }

        private void CalculateDeterminant()
        {
            if (matrixA.GetLength(0) != matrixA.GetLength(1))
            {
                Console.WriteLine("Ошибка: Матрица должна быть квадратной для вычисления определителя!");
                return;
            }

            double determinant = CalculateDeterminant(matrixA);
            Console.WriteLine($"\nОпределитель матрицы A: {determinant:F2}");
        }

        private double CalculateDeterminant(double[,] matrix)
        {
            int n = matrix.GetLength(0);

            if (n == 1) return matrix[0, 0];
            if (n == 2) return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

            double det = 0;
            for (int j = 0; j < n; j++)
            {
                det += matrix[0, j] * Math.Pow(-1, j) * CalculateDeterminant(GetMinor(matrix, 0, j));
            }
            return det;
        }

        private double[,] GetMinor(double[,] matrix, int row, int col)
        {
            int n = matrix.GetLength(0);
            double[,] minor = new double[n - 1, n - 1];

            int r = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == row) continue;
                int c = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j == col) continue;
                    minor[r, c] = matrix[i, j];
                    c++;
                }
                r++;
            }
            return minor;
        }

        private void CalculateInverseMatrix()
        {
            if (matrixA.GetLength(0) != matrixA.GetLength(1))
            {
                Console.WriteLine("Ошибка: Матрица должна быть квадратной для вычисления обратной матрицы!");
                return;
            }

            double det = CalculateDeterminant(matrixA);
            if (Math.Abs(det) < 1e-10)
            {
                Console.WriteLine("Ошибка: Матрица вырождена (определитель = 0), обратной матрицы не существует!");
                return;
            }

            int n = matrixA.GetLength(0);
            double[,] inverse = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double[,] minor = GetMinor(matrixA, j, i);
                    inverse[i, j] = Math.Pow(-1, i + j) * CalculateDeterminant(minor) / det;
                }
            }

            Console.WriteLine("\nОбратная матрица A⁻¹:");
            PrintMatrix(inverse);
        }

        private void TransposeMatrix()
        {
            Console.WriteLine("Какую матрицу транспонировать? (1 - A, 2 - B)");
            string choice = Console.ReadLine();

            double[,] matrixToTranspose = choice == "2" ? matrixB : matrixA;
            double[,] transposed = Transpose(matrixToTranspose);

            Console.WriteLine($"\nТранспонированная матрица {(choice == "2" ? "B" : "A")}:");
            PrintMatrix(transposed);
        }

        private double[,] Transpose(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] result = new double[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[j, i] = matrix[i, j];
                }
            }
            return result;
        }

        private void SolveEquationSystem()
        {
            Console.WriteLine("Введите расширенную матрицу системы (коэффициенты + свободные члены):");
            Console.Write("Количество уравнений: ");
            int n = int.Parse(Console.ReadLine());

            double[,] augmentedMatrix = new double[n, n + 1];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Уравнение {i + 1}:");
                for (int j = 0; j <= n; j++)
                {
                    Console.Write(j < n ? $"Коэффициент x{j + 1}: " : "Свободный член: ");
                    augmentedMatrix[i, j] = double.Parse(Console.ReadLine());
                }
            }

            double[] solution = SolveLinearSystem(augmentedMatrix);

            Console.WriteLine("\nРешение системы:");
            for (int i = 0; i < solution.Length; i++)
            {
                Console.WriteLine($"x{i + 1} = {solution[i]:F4}");
            }
        }

        private double[] SolveLinearSystem(double[,] augmentedMatrix)
        {
            int n = augmentedMatrix.GetLength(0);

            // Прямой ход метода Гаусса
            for (int i = 0; i < n; i++)
            {
                // Поиск главного элемента
                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(augmentedMatrix[k, i]) > Math.Abs(augmentedMatrix[maxRow, i]))
                        maxRow = k;
                }

                // Перестановка строк
                for (int k = i; k <= n; k++)
                {
                    double temp = augmentedMatrix[i, k];
                    augmentedMatrix[i, k] = augmentedMatrix[maxRow, k];
                    augmentedMatrix[maxRow, k] = temp;
                }

                // Приведение к треугольному виду
                for (int k = i + 1; k < n; k++)
                {
                    double factor = augmentedMatrix[k, i] / augmentedMatrix[i, i];
                    for (int j = i; j <= n; j++)
                    {
                        augmentedMatrix[k, j] -= factor * augmentedMatrix[i, j];
                    }
                }
            }

            // Обратный ход
            double[] solution = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                solution[i] = augmentedMatrix[i, n];
                for (int j = i + 1; j < n; j++)
                {
                    solution[i] -= augmentedMatrix[i, j] * solution[j];
                }
                solution[i] /= augmentedMatrix[i, i];
            }

            return solution;
        }

        private void ShowMatrices()
        {
            Console.WriteLine("\nМатрица A:");
            PrintMatrix(matrixA);

            Console.WriteLine("\nМатрица B:");
            PrintMatrix(matrixB);
        }

        private void PrintMatrix(double[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j],8:F2} ");
                }
                Console.WriteLine();
            }
        }

        private bool CheckMatricesExist()
        {
            if (matrixA == null || matrixB == null)
            {
                Console.WriteLine("Ошибка: Матрицы не созданы! Сначала создайте матрицы.");
                return false;
            }
            return true;
        }

        private bool CheckMatrixAExists()
        {
            if (matrixA == null)
            {
                Console.WriteLine("Ошибка: Матрица A не создана! Сначала создайте матрицы.");
                return false;
            }
            return true;
        }
    }
}