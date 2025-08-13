using System;
 class Class1
{
	public static void variable()
	{

        int x = 10;
        int y = x;  // y gets a copy of x
        y = 20;     // only y changes
        Console.WriteLine(x); // 10
    }
}
