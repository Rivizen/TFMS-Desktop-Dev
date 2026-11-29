using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FA_Module.Forms;
using TFMS;

namespace FA_Module
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                using (var db = new tfmsEntities())
                {
                    db.Database.Connection.Open();

                    var curPeriod = db.period_master.FirstOrDefault(p => p.id == 67);
                    RuntimeValues.LoggedPeriod = curPeriod;

                    RuntimeValues.CurrentCompany = new tfms12.Models.company
                    {
                        id = 1,
                        company_name = "Sample Company",
                        company_code = "SC001",
                        created_by = 1,
                        created_date = DateTime.Now,
                        updated_by = 1,
                        updated_date = DateTime.Now
                    };

                    RuntimeValues.CurrentUser = new tfms12.Models.sys_users
                    {
                        id = 1,
                        user_name = "admin",
                        role_id = 1,
                    };

                    RuntimeValues.UserRole = new tfms12.Models.sys_user_roles
                    {
                        id = 1,
                        role_name = "Administrator",
                    };

                    db.Database.Connection.Close();
                }

                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed!\n\n" + ex.ToString(),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
