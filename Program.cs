
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using var login = new LoginForm();

                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(
                        new frmTaskManager(login.SignedInUser));
                }
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR", "Database startup failed.");

                MessageBox.Show(
                    "Unable to connect to the database.");
            }
        }
    }
}
