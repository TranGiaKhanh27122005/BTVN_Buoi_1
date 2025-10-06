// Author: Trần Gia Khánh

using System;

public class Bài_8
{
    public static void Main(string[] args)
    {
        // Bài 8

        Console.WriteLine("Nhập một số: ");
        int num = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Nhập tổng số: ");
        int sum = Convert.ToInt32(Console.ReadLine());
        Console.Write($@"Số {num} là {num / sum * 100}% của số {sum}");
    }
}