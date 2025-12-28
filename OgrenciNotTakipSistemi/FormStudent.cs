using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OgrenciNotTakipSistemi.Entities;
namespace OgrenciNotTakipSistemi
{
    public partial class FormStudent : Form

    {
        public FormStudent()
        {
            InitializeComponent();
            LoadCourses();
        }
        public int LoggedStudentId { get; set; }

        private void LoadCourses()
        {
            int studentId = 1; // şimdilik sabit öğrenci

            var courseList = DataStore.Courses
                .Where(c => c.StudentId == studentId)
                .Select(c => new
                {
                    Ders = c.CourseName,
                    Vize = c.Midterm,
                    Final = c.Final,
                    Ortalama = (c.Midterm * 0.4) + (c.Final * 0.6)
                })
                .ToList();

            dgvCourses.DataSource = courseList;
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormStudent_Load(object sender, EventArgs e)
        {
            var courses = DataStore.Courses
    .Where(c => c.StudentId == LoggedStudentId)
    .Select(c => new
    {
        Ders = c.CourseName,
        Kredi = c.Credit,
        Vize = c.Midterm,
        Final = c.Final,
        Ortalama = (c.Midterm * 0.4) + (c.Final * 0.6)
    })
    .ToList();

            dgvCourses.DataSource = courses;

        }
    }
}
