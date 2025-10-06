// Author: Trần Gia Khánh

using System;

public class Bài_2
{
    public static void Main(string[] args)
    {
        // Bài 2

        Console.WriteLine("Phần mềm tính giá trị đơn hàng sau khi giảm giá.\nNhập tổng giá trị đơn hàng: ");
        double price = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Nhập giá trị voucher giảm giá (đơn vị %): ");
        double discount = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($@"Giá phải trả sau khi giảm: {price * (100 - discount) / 100}");
    }
}