using Task_3._2;

class Program
{
    static void Main(string[] args)
    {
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Ram";
        nt.Teaching();
        nt.SalaryInfo();

        EnglishTeacher et = new EnglishTeacher();
        et.Name = "John";
        et.Teaching();
        et.SalaryInfo();

        Console.ReadLine();
    }
}
