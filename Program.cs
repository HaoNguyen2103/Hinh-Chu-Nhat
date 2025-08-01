public class Program 
{
    static void Main(string[] args)
    {
        Console.WriteLine("Nhap vao chieu rong: ");
        int width = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Nhap vao chieu cao: ");
        int height = Convert.ToInt32(Console.ReadLine());
        float area = width * height;
        Console.WriteLine("Dien tich hinh chu nhat la: " + area);
    }
}