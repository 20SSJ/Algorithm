using System;

class Program
{
    public static void Main(string[] args)
    {
        var fruits = new Dictionary<string, int>
        {
            ["BANANA"] = 0,
            ["STRAWBERRY"] = 0,
            ["LIME"] = 0,
            ["PLUM"] = 0
        };

        bool bflg = false;
        int N = int.Parse(Console.ReadLine());
        for(int i = 0; i < N; i++)
        {
            string[]inputs = Console.ReadLine().Split();
            string id = inputs[0];
            int value = int.Parse(inputs[1]);
            fruits[id] += value;
        }
        if(fruits["BANANA"] == 5) bflg = true;
        if(fruits["PLUM"] == 5) bflg = true;
        if(fruits["LIME"] == 5) bflg = true;
        if(fruits["STRAWBERRY"] == 5) bflg = true;
        if(bflg) Console.WriteLine("YES");
        else Console.WriteLine("NO");
    } 
}