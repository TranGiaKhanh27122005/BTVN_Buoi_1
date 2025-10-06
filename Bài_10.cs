// Author: Trần Gia Khánh

using System;

public class Bài_10
{
    public static void Main(string[] args)
    {
        // Bài 10

        Console.WriteLine("Nhập thời gian tập thể dục (đơn vị: phút): ");
        double time = Convert.ToDouble(Console.ReadLine());
        Console.Write("Bạn đã tập loại hình thể thao nào:\n1. Chạy\n2. Xe đạp\n3. Bơi lội");
        int choice = Convert.ToInt32(Console.ReadLine());
        double calories = choice switch
        {
            1 => 12 * time,
            2 => 9 * time,      // Số liệu: Chat GPT
            3 => 11 * time
        };
        Console.WriteLine($@"Số calo đã đốt cho {time} phút là {calories} calo");
    }
}