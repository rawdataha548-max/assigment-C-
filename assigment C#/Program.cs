using System;
internal class Program
{
    static void Main()
    {
        // Q1
        {
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
        }

        // Q2
        int[,] shelfCopies = new int[2, 2];
        shelfCopies[0, 0] = 3;
        shelfCopies[0, 1] = 5;
        shelfCopies[1, 0] = 1;
        shelfCopies[1, 1] = 4;
        Console.WriteLine(shelfCopies[1, 0]);

        // Q3
        PrintWelcomeMessage();

        // Q4
        PrintBookTitle("Clean Code");

        // Q5
        {
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
        }

        // Q6 to Q8 share the same array scope.
        {
            // Q6
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);
            // The value is 20.5 because the array element is modified.

            // Q7
            {
                int pages = 400;
                AddBonusPagesByRef(ref pages);
                Console.WriteLine(pages);
                // The value becomes 450 because ref changes the original variable.
            }

            // Q8
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
        }

        // Q9
        PrintBookInfo("Clean Code");
        PrintBookInfo("C# in Depth", 500);

        // Q10
        PrintBookInfo(pages: 500, title: "C# in Depth");
    }

    // User-Defined Functions

    // Q3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Q4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Q9
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Book title: {title}");
        Console.WriteLine($"Pages: {pages}");
    }

    // Value Type -- Passing By Value Vs Passing By Ref

    // Q5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    // Q7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // Q6
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    // Q8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }
}