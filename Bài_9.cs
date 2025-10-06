// Author: Trần Gia Khánh

using System;

public class Bài_9
{
    public static void Main(string[] args)
    {
        // Bài 9

        Console.WriteLine("Nhập vận tốc (đơn vị km/h): ");
        double speed = Convert.ToDouble(Console.ReadLine());
        Console.Write($@"Vận tốc trên tương đương với {speed / 3.6} m/s");
    }
}