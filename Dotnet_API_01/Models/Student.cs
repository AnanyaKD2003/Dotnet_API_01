namespace Dotnet_API_01.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Section { get; set; }= string.Empty;

        public int Marks { get; set; }= int.MaxValue;
    }
}
