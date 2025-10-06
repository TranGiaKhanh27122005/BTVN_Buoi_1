// Author: Trần Gia Khánh

using System;

public class Bài_7
{
    public static void Main(string[] args)
    {
        // Bài 7

        Console.WriteLine("Hệ thống tính vận tốc trung bình.\nVui lòng nhập quãng đường đã đi: ");
        double distance = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Nhập thời gian di chuyển: ");
        double time = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($@"Vận tốc trung bình cả quãng đường là: {distance / time}");
    }
}