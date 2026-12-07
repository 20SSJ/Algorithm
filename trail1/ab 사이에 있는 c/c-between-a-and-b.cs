using System;

public class Codetree
{  
    public static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int a = int.Parse(inputs[0]);
        int b = int.Parse(inputs[1]);
        int c = int.Parse(inputs[2]);
        bool bflg = false;
        for(int i = a; i <= b; i++){
            if(i % c == 0){
                bflg = true;
                break;
            }
        }
        if(bflg) Console.WriteLine("YES");
        else Console.WriteLine("NO");
    }
}
