using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciNotTakipSistemi.Entities
{
    public abstract class User
    {
        public abstract void ShowPanel();

        // FIELDS
        private int id;
        private string username;
        private string password;

        // PROPERTIES (GET / SET)
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        // CONSTRUCTOR
        public User()
        {
            id = 0;
            username = string.Empty;
            password = string.Empty;
        }

        // METOTLAR (SADECE GÖVDE)
        public bool Login(string username, string password)
        {
            return Username == username && Password == password;
        }


        public void Logout()
        {
            // çıkış işlemleri burada yapılacak
        }
        public virtual void LoginMessage()
        {
            // giriş mesajı
        }
    }
}

