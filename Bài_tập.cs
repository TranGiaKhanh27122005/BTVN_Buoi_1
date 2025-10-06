// Author: Trần Gia Khánh

using System;

public class Bài_tập
{
    public static void Main(string[] args)
    {
        // Bài tập

        Console.WriteLine("Đây là công cụ hỗ trợ tính chỉ số BMI.\nVui lòng nhập số cân nặng (đơn vị: kg): ");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Vui lòng nhập chiều cao(đơn vị: m): ");
        double height = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($@"Chỉ số BMI của bạn là {weight / (height * height)}");
    }
}