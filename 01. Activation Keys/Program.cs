class Program
{
    public static string ActivationKey { get; set; }

    static void Main()
    {

        ActivationKey = Console.ReadLine();

        string input = string.Empty;
        while ((input = Console.ReadLine()) != "Generate")
        {

            string[] arguements = input.Split(">>>");


            switch (arguements[0])
            {
                case "Contains":
                    Contains(arguements[1]);
                    break;
                case "Flip":
                    if (arguements[1] == "Upper")
                    {
                        FlipUpper(int.Parse(arguements[2]), int.Parse(arguements[3]));
                    }
                    else
                    {
                        FlipLower(int.Parse(arguements[2]), int.Parse(arguements[3]));

                    }
                    break;

                case "Slice":
                    Slice(int.Parse(arguements[1]), int.Parse(arguements[2]));

                    break;


            }
           
        }
        Console.WriteLine($"Your activation key is: {ActivationKey}");
    }
    public static void FlipUpper(int startIndex, int endIndex)
    {
        string prefix = ActivationKey.Substring(0, startIndex);
        string middle = ActivationKey.Substring(startIndex, endIndex - startIndex).ToUpper();
        string suffix = ActivationKey.Substring(endIndex);
        ActivationKey = $"{prefix}{middle}{suffix}";

        middle = middle.ToUpper();
        Console.WriteLine(ActivationKey);
    }
    public static void Contains(string substring)
    {
        if (ActivationKey.Contains(substring))
        {
            Console.WriteLine($"{ActivationKey} contains {substring}");
        }
        else
        {
            Console.WriteLine($"Substring not found!");
        }
    }
    private static void FlipLower(int startIndex, int endIndex)
    {
        string prefix = ActivationKey.Substring(0, startIndex);
        string middle = ActivationKey.Substring(startIndex, endIndex - startIndex).ToLower();
        string suffix = ActivationKey.Substring(endIndex);
        ActivationKey = $"{prefix}{middle}{suffix}";

        middle = middle.ToLower();
        Console.WriteLine(ActivationKey);
    }
    private static void Slice(int startIndex, int endIndex)
    {
        string firstPart = ActivationKey.Substring(0, startIndex);
        string secondPart = ActivationKey.Substring(endIndex);

        ActivationKey = ActivationKey.Remove(startIndex, endIndex - startIndex);
        Console.WriteLine(ActivationKey);
    }
}


