using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
namespace Tyuiu.KonevkaAS.Sprint7.Project.V4.Lib
{
    public class DataService
    {
        // 1. ЧТЕНИЕ CSV В ДВУМЕРНЫЙ МАССИВ
        public string[,] LoadFromCsv(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            int rows = lines.Length - 1; // Первую строку с заголовками пропускаем
            int cols = lines[0].Split(';').Length;

            string[,] matrix = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] parts = lines[r + 1].Split(';');
                for (int c = 0; c < cols; c++)
                {
                    matrix[r, c] = parts[c].Trim();
                }
            }

            return matrix;
        }
        // 2. СОХРАНЕНИЕ ДВУМЕРНОГО МАССИВА В CSV
        public void SaveToCsv(string path, string[,] matrix, string headerLine)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            string[] lines = new string[rows + 1];
            lines[0] = headerLine;

            for (int r = 0; r < rows; r++)
            {
                string rowText = "";
                for (int c = 0; c < cols; c++)
                {
                    rowText += matrix[r, c];
                    if (c < cols - 1)
                    {
                        rowText += ";";
                    }
                }
                lines[r + 1] = rowText;
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        // 3. ПОИСК И ФИЛЬТРАЦИЯ КНИГ
        public string[,] FilterBooks(string[,] matrix, string query, bool onlyNew)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string search = query.Trim().ToLower();

            // Считаем, сколько строк подходит под условия
            int count = 0;
            for (int r = 0; r < rows; r++)
            {
                bool isNewOk = true;
                if (onlyNew && matrix[r, 5].ToLower() != "да")
                {
                    isNewOk = false;
                }

                bool isTextOk = false;
                if (matrix[r, 1].ToLower().Contains(search) ||
                    matrix[r, 2].ToLower().Contains(search) ||
                    matrix[r, 6].ToLower().Contains(search))
                {
                    isTextOk = true;
                }

                if (isNewOk && isTextOk)
                {
                    count++;
                }
            }

            // Создаём новый массив нужного размера и копируем туда подходящие строки
            string[,] result = new string[count, cols];
            int index = 0;

            for (int r = 0; r < rows; r++)
            {
                bool isNewOk = true;
                if (onlyNew && matrix[r, 5].ToLower() != "да")
                {
                    isNewOk = false;
                }

                bool isTextOk = false;
                if (matrix[r, 1].ToLower().Contains(search) ||
                    matrix[r, 2].ToLower().Contains(search) ||
                    matrix[r, 6].ToLower().Contains(search))
                {
                    isTextOk = true;
                }

                if (isNewOk && isTextOk)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        result[index, c] = matrix[r, c];
                    }
                    index++;
                }
            }

            return result;
        }
        // 4. СОРТИРОВКА ПО ЧИСЛОВОМУ СТОЛБЦУ (3 - год, 4 - цена)
        public string[,] SortBooksByNumericColumn(string[,] matrix, int columnIndex, bool ascending)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string[,] sorted = (string[,])matrix.Clone();

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    double val1 = Convert.ToDouble(sorted[j, columnIndex]);
                    double val2 = Convert.ToDouble(sorted[j + 1, columnIndex]);

                    bool swap = false;
                    if (ascending && val1 > val2) swap = true;
                    if (!ascending && val1 < val2) swap = true;

                    if (swap)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            string temp = sorted[j, c];
                            sorted[j, c] = sorted[j + 1, c];
                            sorted[j + 1, c] = temp;
                        }
                    }
                }
            }

            return sorted;
        }
        // 5. СТАТИСТИКА ПО КНИГАМ (столбец 4 - Цена, столбец 5 - Новое издание)
        public int GetBooksCount(string[,] matrix)
        {
            return matrix.GetLength(0);
        }

        public double GetTotalCost(string[,] matrix)
        {
            double sum = 0;
            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                sum += Convert.ToDouble(matrix[r, 4]);
            }
            return Math.Round(sum, 2);
        }

        public double GetAveragePrice(string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            if (rows == 0) return 0;
            return Math.Round(GetTotalCost(matrix) / rows, 2);
        }

        public double GetMinPrice(string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            if (rows == 0) return 0;

            double min = Convert.ToDouble(matrix[0, 4]);
            for (int r = 1; r < rows; r++)
            {
                double price = Convert.ToDouble(matrix[r, 4]);
                if (price < min) min = price;
            }
            return min;
        }

        public double GetMaxPrice(string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            if (rows == 0) return 0;

            double max = Convert.ToDouble(matrix[0, 4]);
            for (int r = 1; r < rows; r++)
            {
                double price = Convert.ToDouble(matrix[r, 4]);
                if (price > max) max = price;
            }
            return max;
        }

        public int GetNewEditionsCount(string[,] matrix)
        {
            int count = 0;
            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                if (matrix[r, 5].ToLower() == "да")
                {
                    count++;
                }
            }
            return count;
        }

        // 6. ПОИСК И ФИЛЬТРАЦИЯ ЧИТАТЕЛЕЙ
        public string[,] FilterReaders(string[,] matrix, string query, bool onlyActiveLoans)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string search = query.Trim().ToLower();

            int count = 0;
            for (int r = 0; r < rows; r++)
            {
                bool isLoanOk = true;
                if (onlyActiveLoans && matrix[r, 6] != "-" && matrix[r, 6] != "")
                {
                    isLoanOk = false;
                }

                bool isTextOk = false;
                if (matrix[r, 0].ToLower().Contains(search) ||
                    matrix[r, 1].ToLower().Contains(search))
                {
                    isTextOk = true;
                }

                if (isLoanOk && isTextOk) count++;
            }

            string[,] result = new string[count, cols];
            int index = 0;

            for (int r = 0; r < rows; r++)
            {
                bool isLoanOk = true;
                if (onlyActiveLoans && matrix[r, 6] != "-" && matrix[r, 6] != "")
                {
                    isLoanOk = false;
                }

                bool isTextOk = false;
                if (matrix[r, 0].ToLower().Contains(search) ||
                    matrix[r, 1].ToLower().Contains(search))
                {
                    isTextOk = true;
                }

                if (isLoanOk && isTextOk)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        result[index, c] = matrix[r, c];
                    }
                    index++;
                }
            }

            return result;
        }
    }
}

