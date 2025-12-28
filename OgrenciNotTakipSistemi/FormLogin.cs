using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using OgrenciNotTakipSistemi.Entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OgrenciNotTakipSistemi
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtUsername.Text;
            string sifre = txtPassword.Text;
            string secilenRol = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secilenRol))
            {
                MessageBox.Show("Lütfen rol seçiniz!");
                return;
            }

            // Öğretmen girişi
            if (secilenRol == "Öğretmen")
            {
                if (kullaniciAdi == "ogretmen" && sifre == "123")
                {
                    FormTeacher frmTeacher = new FormTeacher();
                    frmTeacher.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Öğretmen kullanıcı adı veya şifre hatalı");
                }
            }

            // Öğrenci girişi
            else if (secilenRol == "Öğrenci")
            {
                if (kullaniciAdi == "ogrenci1" && sifre == "123")
                {
                    FormStudent frmStudent = new FormStudent();
                    frmStudent.LoggedStudentId = 1; // ogrenci1
                    frmStudent.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Öğrenci kullanıcı adı veya şifre hatalı");
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
