using Bible_Reading_Tracker.Models;

namespace Bible_Reading_Tracker
{
    public partial class frmBibleTracker : Form
    {
        private readonly List<BibleDataModel> _bibleDataModels;

        private List<string> BibleBooks { get; set; }

        private int _startingPoint;
        private int _bookEndPoint;

        public frmBibleTracker(string path)
        {
            InitializeComponent();

            _bibleDataModels = new BibleDataService().Load(path);

            BibleBooks = _bibleDataModels
                .GroupBy(x => x.BookName)
                .Select(x => x.Key)
                .ToList();

            cmbStartingBook.DataSource = BibleBooks;

            rngBibleRange.Maximum = 100;

            rngBibleRange.RangeChanged += (s, e) => UpdateLabels();
        }

        private void cmbStartingBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            var bookName = cmbStartingBook.Text;

            var first = _bibleDataModels.FirstOrDefault(x => x.BookName == bookName);
            var last = _bibleDataModels.LastOrDefault(x => x.BookName == bookName);

            if (first == null || last == null)
                return;

            _startingPoint = first.VerseId - 1;
            _bookEndPoint = last.VerseId - 1;

            var range = _bookEndPoint - _startingPoint;

            rngBibleRange.Maximum = Math.Max(1, range);
            rngBibleRange.LowerValue = 0;
            rngBibleRange.UpperValue = Math.Min(30, range);

            rngBibleRange.Invalidate();

            UpdateLabels();
        }

        private void UpdateLabels()
        {
            if (_bibleDataModels.Count == 0) return;

            var lowerIndex = _startingPoint + rngBibleRange.LowerValue;
            var upperIndex = _startingPoint + rngBibleRange.UpperValue;

            if (lowerIndex < 0 || upperIndex >= _bibleDataModels.Count)
                return;

            lblStart.Text = _bibleDataModels[lowerIndex].Summary;
            lblFinish.Text = _bibleDataModels[upperIndex].Summary;

            lblProgress.Text = $"{CalculatePercentOfBookRead()}%";
        }

        private int CalculatePercentOfBookRead()
        {
            if (_bookEndPoint <= _startingPoint)
                return 0;

            var total = _bookEndPoint - _startingPoint;
            var progress = rngBibleRange.UpperValue - rngBibleRange.LowerValue;

            return (int)(progress / (double)total * 100);
        }

        private void btnExportProgress_Click(object sender, EventArgs e)
        {
            var book = cmbStartingBook.Text;

            var progress = CalculatePercentOfBookRead();

            var output = $@"{{
                book: ""{book}"",
                progress: {progress},
                lastRead: ""{DateTime.Today:yyyy-MM-dd}""
            }}";

            Clipboard.SetText(output);
        }
    }
}