using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tfms12.Models
{
    public class JournalHeader
    {
        public int JournalId { get; set; }

        public int? JournalMasterId { get; set; }

        public string JournalHeaderDisplay { get; set; }

        public DateTime? EntryDate { get; set; }

        public string Currency { get; set; }

        public string Description { get; set; }

        public bool? PostingStatus { get; set; }

        public decimal? TotalDebit { get; set; }

        public decimal? TotalCredit { get; set; }

        public int? CreatedBy { get; set; }
    }
}