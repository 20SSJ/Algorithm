using System;

public class Codetree
{  
    public static void Main()
    {
        int N = int.Parse(Console.ReadLine());
        for(int i = 0; i < N - 1; i++){
            for(int k = 0; k < N - 1 - i; k++)
                Console.Write(" ");
            for(int j = 0; j < 2*i + 1; j++)
                Console.Write("*");
            Console.WriteLine();
        }
        for(int i = 0; i < N; i++){
            for(int k = 0; k < i; k++){
                Console.Write(" ");
            }
            for(int j = 0; j < 2 * N - 2 * i - 1; j++){
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
