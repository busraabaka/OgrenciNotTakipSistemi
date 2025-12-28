using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciNotTakipSistemi.Entities
{
    public class Grade
    {
        // FIELDS
        private int gradeId;
        private int studentId;
        private int courseId;
        private int examScore;

        // PROPERTIES (GET / SET)
        public int GradeId
        {
            get { return gradeId; }
            set { gradeId = value; }
        }

        public int StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        public int CourseId
        {
            get { return courseId; }
            set { courseId = value; }
        }

        public int ExamScore
        {
            get { return examScore; }
            set { examScore = value; }
        }

        // CONSTRUCTOR
        public Grade()
        {
            gradeId = 0;
            studentId = 0;
            courseId = 0;
            examScore = 0;
        }

        // METOTLAR (SADECE GÖVDE)
        public void AddGrade()
        {
            // not ekleme işlemi
        }

        public void UpdateGrade()
        {
            // not güncelleme işlemi
        }

        public void DeleteGrade()
        {
            // not silme işlemi
        }
    }
}

