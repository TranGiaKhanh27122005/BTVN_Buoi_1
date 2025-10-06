// Author: Trần Gia Khánh

using System;

public class Bài_5
{
    public static void Main(string[] args)
    {
        // Bài 5

        Console.WriteLine("Úng dụng chuyển đổi đon vị tiền tệ.\n Nhập số tiền (đơn vị USD): ");
        double usd = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhập tỷ giá chuyển đổi (sang đơn vị VND): $1 -> ");
        double rate = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($@"${usd} = {usd * rate} đồng");
    }
}