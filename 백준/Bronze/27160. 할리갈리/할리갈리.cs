using System;

class Program
{
    public static void Main(string[] args)
    {
        Dictionary<string, int> fruits = new Dictionary<string, int>();
        fruits["BANANA"] = 0;
        fruits["STRAWBERRY"] = 0;
        fruits["LIME"] = 0;
        fruits["PLUM"] = 0;
        bool bflg = false;
        int N;
        N = int.Parse(Console.ReadLine());
        for(int i = 0; i < N; i++)
        {
            string[]inputs = Console.ReadLine().Split();
            string id = inputs[0];
            int value = int.Parse(inputs[1]);
            if(fruits[id] < 0)
            {
                fruits[id] = value;
            }
            else
            {
                fruits[id] = value + fruits[id];
            }
        }
        if(fruits["BANANA"] == 5) bflg = true;
        if(fruits["PLUM"] == 5) bflg = true;
        if(fruits["LIME"] == 5) bflg = true;
        if(fruits["STRAWBERRY"] == 5) bflg = true;
        if(bflg) Console.WriteLine("YES");
        else Console.WriteLine("NO");
    } 
}