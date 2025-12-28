using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciNotTakipSistemi.Entities
{
    public class Teacher : User 
    {
        // FIELDS
        private string branch;
        private string title;

        // PROPERTIES (GET / SET)
        public string Branch
        {
            get { return branch; }
            set { branch = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        // CONSTRUCTOR
        public Teacher()
        {
            branch = string.Empty;
            title = string.Empty;
        }

        public override void ShowPanel()
        {
            // öğretmen paneli açılacak
        }


        // METOTLAR (SADECE GÖVDE)
        public void AddGrade()
        {
            // öğrenciye not ekleme işlemi
        }

        public void UpdateGrade()
        {
            // öğrenci not güncelleme işlemi
        }

        public void ListStudents()
        {
            // öğrenci listeleme işlemi
        }
        public override void LoginMessage()
        {
            // öğretmene özel mesaj girişte
        }
        
            
        }
    }


