// Author: Trần Gia Khánh

using System;

public class Bài_4
{
    public static void Main(string[] args)
    {
        // Bài 4

        Console.WriteLine("Phần mềm tính giá trị đơn hàng sau khi giảm giá.\nNhập tổng giá trị đơn hàng: ");
        double price = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Nhập giá trị thuế VAT (đơn vị %): ");
        double tax = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($@"Giá phải trả sau khi áp thuế: {price * (100 + tax) / 100}");
    }
}