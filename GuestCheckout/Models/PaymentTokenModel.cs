namespace GuestCheckout.Models
{
    public class PaymentTokenModel
    {
        public string Token { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountWithTax { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Validity { get; set; }
        public string ValidityAr { get; set; }
        public string Lang { get; set; }
    }
}