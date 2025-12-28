using System.Collections.Generic;

namespace OgrenciNotTakipSistemi.Entities
{
    public static class DataStore
    {
        public static List<Student> Students = new List<Student>()
        {
            new Student
            {
                Id = 1,
                Username = "ogrenci1",
                Password = "123",
                StudentNumber = 1001,
                Department = "Bilgisayar"
            },
            new Student
            {
                Id = 2,
                Username = "ogrenci2",
                Password = "123",
                StudentNumber = 1002,
                Department = "Yazılım"
            }
        };

        public static Teacher Teacher = new Teacher
        {
            Id = 1,
            Username = "ogretmen",
            Password = "123",
            Branch = "Programlama"

        };
        public static List<Course> Courses = new List<Course>()
{
    new Course
    {
        CourseId = 1,
        CourseName = "Programlama",
        Credit = 4,
        StudentId = 1,
        Midterm = 70,
        Final = 80
    },
    new Course
    {
        CourseId = 2,
        CourseName = "Veritabanı",
        Credit = 3,
        StudentId = 1,
        Midterm = 60,
        Final = 75
    }
};

    }
}
