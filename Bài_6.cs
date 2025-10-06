// Author: Trần Gia Khánh

using System;

public class Bài_6
{
    public static void Main(string[] args)
    {
        // Bài 6

        Console.WriteLine("Phần mềm tính số dư trong tài khoản.\nVui lòng nhập số tiền hiện có: ");
        double money = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Nhập số tiền bạn muốn rút: ");
        double money2 = Convert.ToDouble(Console.ReadLine());
        if (money > money2) Console.WriteLine($@"Số tiền rút: {money2}, số dư còn lại: {money - money2}");
        else Console.WriteLine("Số dư không đủ, không thể rút.");
    }
}