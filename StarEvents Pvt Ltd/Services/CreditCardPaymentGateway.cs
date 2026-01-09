using StarEvents_Pvt_Ltd.Interfaces;

namespace StarEvents_Pvt_Ltd.Services
{
    /// <summary>
    /// Credit Card Payment Gateway Implementation
    /// Demonstrates ABSTRACTION - implements IPaymentGateway interface
    /// High cohesion - only handles credit card payments
    /// </summary>
    public class CreditCardPaymentGateway : IPaymentGateway
    {
        public string GetGatewayName()
        {
            return "Credit Card Gateway";
        }

        public async Task<bool> ProcessPayment(decimal amount, string cardNumber, string cvv, string expiryDate)
        {
            // Simulate payment processing
            // In production, this would call actual payment API
            await Task.Delay(1000); // Simulate API call delay

            // Basic validation
            if (!ValidatePaymentDetails(cardNumber, cvv, expiryDate))
            {
                return false;
            }

            if (amount <= 0)
            {
                return false;
            }

            // Simulate 95% success rate
            var random = new Random();
            return random.Next(100) < 95;
        }

        public bool ValidatePaymentDetails(string cardNumber, string cvv, string expiryDate)
        {
            // Simple validation logic
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 13 || cardNumber.Length > 19)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(cvv) || cvv.Length < 3 || cvv.Length > 4)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(expiryDate))
            {
                return false;
            }

            // Check if card number contains only digits
            if (!cardNumber.All(char.IsDigit))
            {
                return false;
            }

            return true;
        }

        public async Task<bool> RefundPayment(string transactionId, decimal amount)
        {
            // Simulate refund processing
            await Task.Delay(500);

            if (string.IsNullOrWhiteSpace(transactionId) || amount <= 0)
            {
                return false;
            }

            // Simulate 90% success rate for refunds
            var random = new Random();
            return random.Next(100) < 90;
        }

        public async Task<string> GetTransactionStatus(string transactionId)
        {
            // Simulate status check
            await Task.Delay(200);

            if (string.IsNullOrWhiteSpace(transactionId))
            {
                return "Invalid";
            }

            // Simulate different statuses
            var statuses = new[] { "Completed", "Completed", "Completed", "Pending", "Failed" };
            var random = new Random();
            return statuses[random.Next(statuses.Length)];
        }
    }
}
