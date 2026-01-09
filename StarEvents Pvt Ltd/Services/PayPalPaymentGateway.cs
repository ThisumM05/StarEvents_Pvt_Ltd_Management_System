using StarEvents_Pvt_Ltd.Interfaces;

namespace StarEvents_Pvt_Ltd.Services
{
    /// <summary>
    /// PayPal Payment Gateway Implementation
    /// Demonstrates ABSTRACTION - implements IPaymentGateway interface
    /// Shows LOOSE COUPLING - can be swapped with other payment gateways
    /// </summary>
    public class PayPalPaymentGateway : IPaymentGateway
    {
        public string GetGatewayName()
        {
            return "PayPal Gateway";
        }

        public async Task<bool> ProcessPayment(decimal amount, string email, string password, string securityToken)
        {
            // Simulate PayPal payment processing
            await Task.Delay(1200); // Simulate API call delay

            // Basic validation
            if (!ValidatePaymentDetails(email, password, securityToken))
            {
                return false;
            }

            if (amount <= 0)
            {
                return false;
            }

            // Simulate 93% success rate
            var random = new Random();
            return random.Next(100) < 93;
        }

        public bool ValidatePaymentDetails(string email, string password, string securityToken)
        {
            // Simple validation for PayPal credentials
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> RefundPayment(string transactionId, decimal amount)
        {
            // Simulate refund processing
            await Task.Delay(800);

            if (string.IsNullOrWhiteSpace(transactionId) || amount <= 0)
            {
                return false;
            }

            // Simulate 92% success rate for refunds
            var random = new Random();
            return random.Next(100) < 92;
        }

        public async Task<string> GetTransactionStatus(string transactionId)
        {
            // Simulate status check
            await Task.Delay(300);

            if (string.IsNullOrWhiteSpace(transactionId))
            {
                return "Invalid";
            }

            // Simulate different statuses
            var statuses = new[] { "Completed", "Completed", "Pending", "Failed" };
            var random = new Random();
            return statuses[random.Next(statuses.Length)];
        }
    }
}
