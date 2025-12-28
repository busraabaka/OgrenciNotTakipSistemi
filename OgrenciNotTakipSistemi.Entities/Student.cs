using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciNotTakipSistemi.Entities
{
    public class Student : User 
    {
        // FIELDS
        private int studentNumber;
        private string department;

        // PROPERTIES (GET / SET)
        public int StudentNumber
        {
            get { return studentNumber; }
            set { studentNumber = value; }
        }

        public string Department
        {
            get { return department; }
            set { department = value; }
        }

        // CONSTRUCTOR
        public Student()
        {
            studentNumber = 0;
            department = string.Empty;
        }
        public override void ShowPanel()
        {
            // öğrenci paneli açılacak
        }


        // METOTLAR (SADECE GÖVDE)
        public void ViewGrades()
        {
            // öğrencinin notlarını görüntüleme işlemi
        }

        public void CalculateAverage()
        {
            // öğrencinin not ortalaması hesaplanacak
        }
        public override void LoginMessage()
        {
            
                {
                // öğrenciye özel giriş mesajı
            }
        }
    }
}

