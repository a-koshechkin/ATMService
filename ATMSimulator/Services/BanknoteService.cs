using ATMSimulator.Models;

namespace ATMSimulator.Services
{
    public class BanknoteService(string filePath)
    {
        private readonly List<Banknote> _availableBanknotes = LoadBanknotes(filePath);
        private const int MaxFileSizeMB = 1;
        private const int MaxLines = 10000;

        private static List<Banknote> LoadBanknotes(string filePath)
        {
            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length > MaxFileSizeMB * 1024 * 1024)
            {
                return [];
            }

            var lines = File.ReadAllLines(filePath);

            if (lines.Length > MaxLines)
            {
                return [];
            }

            var banknotes = new List<Banknote>();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split('-');
                if (parts.Length == 2)
                {
                    if (long.TryParse(parts[0].Trim(), out long denomination) &&
                        long.TryParse(parts[1].Trim(), out long quantity))
                    {
                        banknotes.Add(new Banknote(denomination, quantity));
                    }
                }
            }

            return [.. banknotes.OrderByDescending(b => b.Denomination)];
        }

        public List<Banknote> GetAvailableBanknotes()
        {
            return _availableBanknotes;
        }
    }
}
