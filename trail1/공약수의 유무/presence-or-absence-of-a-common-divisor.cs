using System;

public class Codetree
{  
    public static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int A = int.Parse(inputs[0]);
        int B = int.Parse(inputs[1]);
        bool bflg = false;
        for(int i = A; i <= B; i++){
            if(1920 % i == 0 && 2880 % i == 0){
                bflg = true;
                break;
            }
        }
        if(bflg) Console.WriteLine(1);
        else Console.WriteLine(0);
    }
}
