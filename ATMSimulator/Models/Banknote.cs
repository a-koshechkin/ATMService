namespace ATMSimulator.Models
{
    public record Banknote(long Denomination, long Quantity)
    {
        public long Denomination { get; set; } = Denomination;
        public long Quantity { get; set; } = Quantity;
    }
}
