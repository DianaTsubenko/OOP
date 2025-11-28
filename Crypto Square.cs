using System;
using System.Linq;
using System.Text;
public static class CryptoSquare
{
    public static string Ciphertext(string input)
    {
        string normalized = Normalize(input);
        if (normalized.Length == 0)
            return "";
        int length = normalized.Length;
        (int r, int c) = GetRectangleSize(length);
        // Формуємо масив рядків (висота = r, ширина = c)
        string[] rows = new string[r];
        for (int i = 0; i < r; i++)
        {
            int start = i * c;
            int end = Math.Min(start + c, length);
            rows[i] = normalized.Substring(start, end - start);
        }
        // Кодуємо: читаємо по стовпцях
        string[] encodedColumns = new string[c];
        for (int col = 0; col < c; col++)
        {
            StringBuilder sb = new StringBuilder();
            for (int row = 0; row < r; row++)
            {
                if (col < rows[row].Length)
                    sb.Append(rows[row][col]);
                else
                    sb.Append(' ');
            }
            encodedColumns[col] = sb.ToString();
        }
        return string.Join(" ", encodedColumns);
    }
    // Нормалізація: лише a–z, нижній регістр
    private static string Normalize(string text)
    {
        return new string(text
            .ToLower()
            .Where(char.IsLetterOrDigit)    // можна змінити на IsLetter, якщо у задачі виключно літери
            .ToArray());
    }
    // Обчислення найменшого прямокутника r×c
    private static (int r, int c) GetRectangleSize(int length)
    {
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Floor(Math.Sqrt(length));
        if (r * c < length) r++;
        return (r, c);
    }
}