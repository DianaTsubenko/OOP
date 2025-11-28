using System;

public static class Bob
{
    public static string Response(string statement)
    {
        // Обробляємо null або тільки пробіли як тишу
        if (string.IsNullOrWhiteSpace(statement))
            return "Fine. Be that way!";

        // Обрізаємо пробіли з початку та кінця
        statement = statement.Trim();

        bool isQuestion = statement.EndsWith("?");
        bool isYelling = statement.ToUpper() == statement && ContainsLetter(statement);

        if (isYelling && isQuestion)
            return "Calm down, I know what I'm doing!";
        if (isYelling)
            return "Whoa, chill out!";
        if (isQuestion)
            return "Sure.";

        return "Whatever.";
    }

    // Допоміжний метод перевірки, чи є хоча б одна літера
    private static bool ContainsLetter(string s)
    {
        foreach (char c in s)
        {
            if (char.IsLetter(c))
                return true;
        }
        return false;
    }
}