using Receptionists.Database;
using Receptionists.Models;
using Receptionists.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Receptionists
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void registerbutton_Click(object sender, EventArgs e)
        {
            string username = usernametext.Text.Trim();
            string password = passwordBox.Text;
            string confirmPassword = confirmtext.Text;
            string email = emailtext.Text.Trim();
            string address = Addresstext.Text.Trim();
            string mobile = mobiletext.Text.Trim();



            
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(mobile))
            {
                MessageBox.Show("Please fill in all required fields.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


           
            DatabaseHelper db = new DatabaseHelper();

            
            if (db.GetUserByname(username) != null)
            {
                MessageBox.Show($"The username '{username}' is already taken. Please choose another.",
                                "Registration Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }


            try
            {

                
                Receptionist newRe = new Receptionist
                {
                    Username = username,
                    Password = password,
                    Email = email,
                    Address = address,
                    Mobile = mobile

                };



                
                int newReId = db.Receptionistss(newRe);

                


                ReceptionistsProfile newProfile = new ReceptionistsProfile
                {
                    UserID = newReId,
                    Username = username, 
                    Email = email,
                    Address = address,
                    Mobile = mobile,
                };
                db.Profiles(newProfile);


                MessageBox.Show("Registration Successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                this.Hide();
                ReceptionistLogin lo = new ReceptionistLogin();
                lo.Show();
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627) 
                {
                    MessageBox.Show("Username or Email already exists. Please choose another.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("An error occurred during registration: " + sqlEx.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GoToLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceptionistLogin lo = new ReceptionistLogin();
            lo.Show();
        }
    }
}
