using System;
using System.Text;

public static class RotationalCipher
{
    public static string Rotate(string input, int key)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        key = key % 26; // ensure key wraps around

        var sb = new StringBuilder();

        foreach (var c in input)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                char rotated = (char)(((c - offset + key) % 26) + offset);
                sb.Append(rotated);
            }
            else
            {
                sb.Append(c); // keep punctuation, spaces, digits
            }
        }

        return sb.ToString();
    }
}