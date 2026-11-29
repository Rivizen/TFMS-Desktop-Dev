using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tfms12.Models
{
    /// <summary>
    /// This class represents an account in the ledger system, containing properties such as Id, AccountCode, Description, AccountType, and Status. 
    /// It also provides a computed property for displaying the account information in a user-friendly format.
    /// But the actual models has the 
    /// </summary>
    public class Account
    {
        public int Id { get; set; }

        public string AccountCode { get; set; }

        public string Description { get; set; }

        public int AccountType { get; set; }

        public bool Status { get; set; } = true;

        //public string AccountName { get; set; }

        public string AccountDisplay => $"{AccountCode} - {Description}";
    }
}
