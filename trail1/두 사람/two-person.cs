using System;

public class Codetree
{  
    public static void Main()
    {
        string[] input = Console.ReadLine().Split();
        string[] input2 = Console.ReadLine().Split();
        int a = int.Parse(input[0]);
        int b = int.Parse(input2[0]);
        bool bflg = false;
        if(a > 18 && input[1] == "M"){
            bflg = true;
        }
        if(b > 18 && input2[1] == "M"){
            bflg = true;
        }
        if(bflg) Console.WriteLine(1);
        else Console.WriteLine(0);
    }
}
