namespace ATMSimulator.Models
{
    public class ATMResult(bool isSuccess, string message, List<Banknote>? issuedBanknotes = null)
    {
        public bool IsSuccess { get; set; } = isSuccess;
        public string Message { get; set; } = message;
        public List<Banknote> IssuedBanknotes { get; set; } = issuedBanknotes ?? [];

        public static ATMResult Success(List<Banknote> issuedBanknotes)
        {
            return new ATMResult(true, "Успешно выдано", issuedBanknotes);
        }

        public static ATMResult Failure(string message)
        {
            return new ATMResult(false, message);
        }
    }
} 