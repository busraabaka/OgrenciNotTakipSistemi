using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciNotTakipSistemi.Entities
{
    public class Course
    {
        // FIELDS
        private int courseId;
        private string courseName;
        private int credit;
        private int studentId ;
        private int midterm;
        private int final;


        // PROPERTIES (GET / SET)
        public int CourseId
        {
            get { return courseId; }
            set { courseId = value; }
        }

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        public int Credit
        {
            get { return credit; }
            set { credit = value; }
        }
        public int StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        public int Midterm
        {
            get { return midterm; }
            set { midterm = value; }
        }

        public int Final
        {
            get { return final; }
            set { final = value; }
        }
        public double Average
        {
            get
            {
                return midterm * 0.4 + final * 0.6;
            }
        }

        public string Status
        {
            get
            {
                return Average >= 60 ? "Geçti" : "Kaldı";
            }
        }


        // CONSTRUCTOR

        public Course()
        {
            courseId = 0;
            courseName = string.Empty;
            credit = 0;
            studentId = 0;
            midterm = 0;
            final = 0;

        }

        // METOTLAR (SADECE GÖVDE)
        public void AddCourse()
        {
            // ders ekleme işlemi
        }

        public void UpdateCourse()
        {
            // ders güncelleme işlemi
        }

        public void DeleteCourse()
        {
            // ders silme işlemi
        }


    }
}

