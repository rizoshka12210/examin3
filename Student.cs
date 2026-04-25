public class Student : Person
{
    public string Program{get;set;}
    public int Year{get;set;}
    public double Fee{get;set;}

    public Student(string name, string address, string program, int year, double fee)
        : base(name, address)
    {
        Program = program;
        Year = year;
        Fee = fee;
    }

    public string GetProgram()
    {
        return Program;
    }

    public void SetProgram(string program)
    {
        Program = program;
    }

    public int GetYear()
    {
        return Year;
    }

    public void SetYear(int year)
    {
        Year = year;
    }

    public double GetFee()
    {
        return Fee;
    }

    public void SetFee(double fee)
    {
        Fee = fee;
    }

    public override string ToString()
    {
        return $"Student[{base.ToString()}, program={Program}, year={Year}, fee={Fee}]";
    }
}