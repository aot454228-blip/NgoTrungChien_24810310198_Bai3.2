using System;
using System.Text;

class Program
{
    static void Main()
    {
        // Hỗ trợ hiển thị tiếng Việt
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            Console.WriteLine("===== GIẢI PHƯƠNG TRÌNH BẬC 2 =====");
            Console.WriteLine("Dạng: ax² + bx + c = 0\n");

            Console.Write("Nhập hệ số a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập hệ số b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập hệ số c: ");
            double c = Convert.ToDouble(Console.ReadLine());

            // Trường hợp a = 0: phương trình bậc nhất
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        Console.WriteLine("Phương trình có vô số nghiệm.");
                    }
                    else
                    {
                        Console.WriteLine("Phương trình vô nghiệm.");
                    }
                }
                else
                {
                    double x = -c / b;
                    Console.WriteLine($"Phương trình bậc nhất có nghiệm: x = {x:F2}");
                }
            }
            else
            {
                // Tính Delta
                double delta = b * b - 4 * a * c;

                Console.WriteLine($"Delta = {delta:F2}");

                if (delta < 0)
                {
                    Console.WriteLine("Phương trình vô nghiệm.");
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);

                    Console.WriteLine($"Phương trình có nghiệm kép: x = {x:F2}");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                    Console.WriteLine("Phương trình có hai nghiệm phân biệt:");
                    Console.WriteLine($"x1 = {x1:F2}");
                    Console.WriteLine($"x2 = {x2:F2}");
                }
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Lỗi: Dữ liệu nhập không hợp lệ!");
        }

        Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
        Console.ReadKey();
    }
}