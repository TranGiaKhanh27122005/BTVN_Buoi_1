// Author: Trần Gia Khánh

using System;

public class Bài_3
{
    public static void Main(string[] args)
    {
        // Bài 3

        Conssole.WriteLine("Ứng dụng đổi số phút sang giờ.\nVui lồng nhập số phút: ");
        int min = Convert.ToInt32(Console.ReadLine());
        int hour = min / 60;
        if (min < 60) Console.WriteLine($@"{min} phút");
        else Console.WriteLine($@"{hour} giờ {min % 60} phút");
    }
}