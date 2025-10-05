using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string patternNumbers = @"\d";
        ulong coolThresholder = 1;

        string input = Console.ReadLine();

        foreach (Match match in Regex.Matches(input, patternNumbers))
        {
            coolThresholder *= ulong.Parse(match.Value);
        }

        List<string> coolEmojis = new List<string>();

        string patternEmoji = @"(\:\:|\*\*)(?<Emoji>[A-Z][a-z]{2,})\1";

        foreach (Match match in Regex.Matches(input, patternEmoji))
        {
            string emojiFound = match.Groups["Emoji"].Value;
            uint emojiSum = 0;
            foreach (char symbol in emojiFound)
            {
                emojiSum += symbol;
            }
            if (coolThresholder <= emojiSum)
            {
                coolEmojis.Add(match.Value);
            }
        }
        int emojisFound = Regex.Matches(input, patternEmoji).Count;
        Console.WriteLine($"Cool threshold: {coolThresholder}");
        Console.WriteLine($"{emojisFound} emojis found in the text. The cool ones are:");
        foreach (string coolEmoji in coolEmojis)
        {
            Console.WriteLine(coolEmoji);
        }
    }
}