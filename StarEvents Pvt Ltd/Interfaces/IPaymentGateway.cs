namespace StarEvents_Pvt_Ltd.Interfaces
{
    /// <summary>
    /// Payment Gateway Interface - demonstrates ABSTRACTION
    /// Different payment providers can implement this interface
    /// Promotes LOOSE COUPLING - controllers don't depend on specific payment implementations
    /// </summary>
    public interface IPaymentGateway
    {
        /// <summary>
        /// Processes a payment with the provided payment details. Implementations will call external gateways
        /// and return true when payment is successful.
        /// </summary>
        Task<bool> ProcessPayment(decimal amount, string cardNumber, string cvv, string expiryDate);

        /// <summary>
        /// Performs basic validation of payment details before attempting to process the payment.
        /// This may include length checks and Luhn checks for card numbers.
        /// </summary>
        bool ValidatePaymentDetails(string cardNumber, string cvv, string expiryDate);

        /// <summary>
        /// Requests a refund for a completed transaction. Returns true if refund was accepted by the gateway.
        /// </summary>
        Task<bool> RefundPayment(string transactionId, decimal amount);

        /// <summary>
        /// Queries the payment gateway for the status of a transaction and returns a status string.
        /// </summary>
        Task<string> GetTransactionStatus(string transactionId);

        /// <summary>
        /// Returns the human-friendly name of the gateway implementation (eg. PayPal, Stripe).
        /// </summary>
        string GetGatewayName();
    }
}
