using System.Collections.Generic;
using tfms12.Models;

namespace TFMS

{
    public static class RuntimeValues

    {

        public static company CurrentCompany { get; set; }

        public static sys_users CurrentUser { get; set; }

        //public static List<Applications> applictions { get; set; }

        public static List<sys_applications> Applications { get; set; }

        public static sys_user_roles UserRole { get; set; }

        public static account_master RetainedEarning { get; set; }

        internal static string GetRetainedEarningAccountId()

        {

            RetainedEarning = new account_master();

            RetainedEarning.account_code = System.Configuration.ConfigurationManager.AppSettings["AccumulatedProfit"].ToString();

            return RetainedEarning.account_code;

        }



        internal static object GetUserName(int? createdBy)

        {

            return CurrentUser != null && createdBy.HasValue

                ? CurrentUser.user_name

                : "Unknown User";

        }

        public enum APPID : int

        {

            FIN = 1,

            INV = 2,

            BL = 3,

            PAY = 4,

            CHK = 5,

            GEN = 8,

            AB = 9,

            AP = 10,

            AR = 11,

            TAX = 14,

            CPAY = 15,

            FA = 16,

        }

        public static string GetAppNameById(int appId)

        {

            switch (appId)

            {

                case (int)APPID.FIN:

                    return "Financial";

                case (int)APPID.INV:

                    return "Inventory";

                case (int)APPID.BL:

                    return "Bought Leaf Sub System";

                case (int)APPID.PAY:

                    return "Payroll";

                case (int)APPID.CHK:

                    return "Checkroll";

                case (int)APPID.GEN:

                    return "General";

                case (int)APPID.AB:

                    return "Address Book";

                case (int)APPID.AP:

                    return "Accounts Payable";

                case (int)APPID.AR:

                    return "Accounts Receivable";

                case (int)APPID.TAX:

                    return "Tax";

                case (int)APPID.FA:

                    return "Fixed Asset";

                default:

                    return "Unknown Application";

            }

        }

        public static string GetAppNameById(string appId)

        {

            if (int.TryParse(appId, out int id))

            {

                return GetAppNameById(id);

            }

            return "Invalid Application ID";

        }



        internal static void SetSeqNo(string TableName, string refColName, int id)

        {

            string sql = $" DELETE FROM {TableName} WHERE {refColName} = {id} ;";

            Npgsql.NpgsqlConnection con = null;

            Npgsql.NpgsqlCommand cmd = null;

            tfmsEntities db = new tfmsEntities();

            //DataTable dt = null;

            con = (Npgsql.NpgsqlConnection)db.Database.Connection;

            con.Open();

            cmd = new Npgsql.NpgsqlCommand(sql, con);

            cmd.ExecuteNonQuery();

            sql = $"Select id From {TableName} Order By id Desc Limit 1";

            cmd.CommandText = sql;

            int Lid = (int)cmd.ExecuteScalar();

            Lid = Lid == 0 ? 0 : Lid + 1;

            sql = $"SELECT * FROM setval('{TableName}_id_seq',{Lid}, false);";

            cmd.CommandText = sql;

            cmd.ExecuteNonQuery();

            con.Close();

            cmd = null;

            //throw new NotImplementedException();

        }



        public static int CurrentFiscalYear { get; set; }

        public static fiscal_year LoggedFiscalYear { get; set; }

        public static period_master LoggedPeriod { get; set; }

    }
}