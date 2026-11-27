using System;

public class Codetree
{  
    public static void Main()
    {
        int N = int.Parse(Console.ReadLine());
        for(int i = 3; i <= N; i+=3){
            Console.Write(i + " ");
        }
    }
}
