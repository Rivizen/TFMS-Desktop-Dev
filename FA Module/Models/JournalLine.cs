using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tfms12.Models
{
    public class JournalLine
    {
        public int LineNumber { get; set; }
        public Account SelectedAccount { get; set; }
        public string Memo { get; set; }
        public string AccountDisplay { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
