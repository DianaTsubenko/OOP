using System;
using System.Text;
using System.Text.RegularExpressions;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        if (string.IsNullOrWhiteSpace(phrase))
            return string.Empty;

        // Замінюємо дефіси на пробіли, щоб їх врахувати як роздільники слів
        string cleaned = phrase.Replace("-", " ");

        // Видаляємо всі символи, крім букв і пробілів
        cleaned = Regex.Replace(cleaned, @"[^A-Za-z\s]", "");

        // Розділяємо по пробілах та видаляємо порожні елементи
        string[] words = cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        StringBuilder acronym = new StringBuilder();

        foreach (var word in words)
        {
            acronym.Append(char.ToUpper(word[0]));
        }

        return acronym.ToString();
    }
}