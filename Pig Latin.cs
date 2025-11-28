using System;
using System.Linq;
public static class PigLatin
{
    public static string Translate(string input)
    {
        return string.Join(" ", input.Split(' ').Select(TranslateWord));
    }
    private static string TranslateWord(string word)
    {
        // Rule 1: starts with vowel or "xr" or "yt"
        if (StartsWithVowel(word)  word.StartsWith("xr")  word.StartsWith("yt"))
            return word + "ay";
        // Rule 3: consonant(s) + "qu"
        if (word.StartsWith("qu"))
            return word.Substring(2) + "quay";
        int quPos = word.IndexOf("qu");
        int firstVowel = FirstVowelIndex(word);
        // apply "qu" rule only if "qu" is BEFORE the first vowel
        if (quPos > 0 && quPos == firstVowel - 1)
            return word.Substring(quPos + 2) + word.Substring(0, quPos + 2) + "ay";
        // Rule 4: consonant(s) + y (but only if y comes before any vowel)
        int yPos = word.IndexOf('y');
        if (yPos > 0 && (firstVowel == -1 || yPos < firstVowel))
            return word.Substring(yPos) + word.Substring(0, yPos) + "ay";
        // Rule 2: normal consonant rule
        return word.Substring(firstVowel) + word.Substring(0, firstVowel) + "ay";
    }
    private static bool StartsWithVowel(string word)
    {
        return "aeiou".Contains(word[0]);
    }
    private static int FirstVowelIndex(string word)
    {
        for (int i = 0; i < word.Length; i++)
            if ("aeiou".Contains(word[i]))
                return i;
        return -1;
    }
}