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
    public partial class FormTeacher : Form
    {
        public FormTeacher()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            dgvNotes.DataSource = null;
            dgvNotes.DataSource = DataStore.Courses;

        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            int newId = DataStore.Students.Count + 1;

            Student newStudent = new Student
            {
                Id = newId,
                Username = "ogrenci" + newId,
                Password = "123",
                StudentNumber = 1000 + newId,
                Department = "Yeni Bölüm"
            };

            DataStore.Students.Add(newStudent);

            MessageBox.Show("Yeni öğrenci eklendi:\n" + newStudent.Username);
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir ders seçiniz");
                return;
            }

            Course selectedCourse = dgvNotes.CurrentRow.DataBoundItem as Course;

            if (selectedCourse == null)
            {
                MessageBox.Show("Seçilen kayıt geçersiz");
                return;
            }

            dgvNotes.Refresh();
            MessageBox.Show("Not ekleme / güncelleme işlemi başarılı");
        }
    }
}
