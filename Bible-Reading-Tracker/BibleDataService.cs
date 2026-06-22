using Bible_Reading_Tracker.Models;
using System.Text.Json;

namespace Bible_Reading_Tracker
{
    public class BibleDataService
    {
        public List<BibleDataModel> Load(string path)
        {
            var data = File.ReadAllText(path);

            var result = JsonSerializer.Deserialize<List<BibleDataModel>>(data);

            return result ?? new List<BibleDataModel>();
        }
    }
}
