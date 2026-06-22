using System;
using System.Collections.Generic;
using System.Text;

namespace Bible_Reading_Tracker.Models
{
    public class BibleDataModel
    {
        public int VerseId { get; set; }
        public int BookId { get; set; }
        public string BookName { get; set; } = string.Empty;
        public int Chapter { get; set; }
        public int VerseNumInChapter { get; set; }
        public string Summary { get; set; } = string.Empty;
    }
}
