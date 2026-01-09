using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Customer model - inherits from User and holds customer-specific fields like loyalty points and total spent.
    /// Methods here should relate only to customer behavior (ENCAPSULATION & HIGH COHESION).
    /// </summary>
    public class Customer : User
    {
        public int LoyaltyPoints { get; set; } = 0;

        public decimal TotalSpent { get; set; } = 0m;

        /// <summary>
        /// Adds loyalty points to the customer's balance. Called after successful payments.
        /// </summary>
        /// <param name="points">Number of points to add</param>
        public void AddLoyaltyPoints(int points)
        {
            LoyaltyPoints += points;
        }

        /// <summary>
        /// Records a purchase amount to the customer's total spent and optionally awards points.
        /// </summary>
        /// <param name="amount">Amount spent</param>
        public void RecordPurchase(decimal amount)
        {
            TotalSpent += amount;
            // Simple rewards: 1 point per 100 units spent (example rule)
            int points = (int)(amount / 100);
            AddLoyaltyPoints(points);
        }
    }
}
