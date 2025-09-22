using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestingOnPlace.Entities;

namespace TestingOnPlace.Lab2Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private void buttonLogin_Click(object sender, EventArgs e)
    {
        if (textBoxLogin.Text.Length > 0 && textBoxPassword.Text.Length > 0)
        {
            UserData userData = new UserData(textBoxLogin.Text, textBoxPassword.Text);

            Lab2Form mainForm = new Lab2Form(userData);
            mainForm.FormClosed += (s, args) => Close();
            mainForm.Show();
            Hide();
        }
        else
        {
            MessageBox.Show("Введите логин и пароль", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
        

    private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        Application.Exit();
    }

}

