// Author: Trần Gia Khánh

using System;

public class Bài_1
{
    public static void Main(string[] args)
    {
        // Bài 1

        Console.WriteLine("Công cụ tính số tuần và ngày lẻ.\nNhập số ngày: ");
        int day = Convert.ToInt32(Console.ReadLine());
        if (day < 7 && day >= 0) Console.Write($@"{day} ngày");
        else
        {
            int week = day / 7;
            Console.WriteLine($@"{week} tuần và {day % 7} ngày");
        }
    }
}