// File: Discount.cs
// Description: Model representing discount/coupon details and validation logic.

using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Discount model for promotional offers
    /// Contains properties that define a discount and methods to validate and calculate discount amounts.
    /// </summary>
    public class Discount
    {
        [Key]
        public int DiscountId { get; set; }

        [Required]
        [StringLength(100)]
        public string DiscountCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        [StringLength(20)]
        public string DiscountType { get; set; } = "Percentage"; // Percentage or Fixed

        public decimal DiscountValue { get; set; } // Percentage (e.g., 10 for 10%) or Fixed amount (e.g., 500 LKR)

        public decimal? MinimumPurchase { get; set; }

        public decimal? MaximumDiscount { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo { get; set; }

        public int? UsageLimit { get; set; }

        public int UsedCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Determines whether this discount is currently valid and usable.
        /// Checks: active flag, validity date range, and usage limit (if any).
        /// Returns true when the discount can be applied.
        /// </summary>
        public bool IsValidDiscount()
        {
            if (!IsActive) return false; // Disabled discounts are invalid
            if (DateTime.Now < ValidFrom || DateTime.Now > ValidTo) return false; // Outside validity period
            if (UsageLimit.HasValue && UsedCount >= UsageLimit.Value) return false; // Usage exhausted
            return true;
        }

        /// <summary>
        /// Calculates the discount amount for a given total amount.
        /// Steps:
        /// 1. Verify discount is valid (IsValidDiscount)
        /// 2. Verify minimum purchase requirement (if any)
        /// 3. Calculate amount according to DiscountType (Percentage or Fixed)
        /// 4. Apply MaximumDiscount cap if configured
        /// </summary>
        /// <param name="totalAmount">The original total amount before discount</param>
        /// <returns>The monetary discount to apply (0 if invalid or not applicable)</returns>
        public decimal CalculateDiscountAmount(decimal totalAmount)
        {
            if (!IsValidDiscount()) return 0; // Invalid discounts don't apply
            if (MinimumPurchase.HasValue && totalAmount < MinimumPurchase.Value) return 0; // Does not meet minimum requirement

            decimal discountAmount = 0;

            if (DiscountType == "Percentage")
            {
                // Percentage discount: totalAmount * (percentage / 100)
                discountAmount = totalAmount * (DiscountValue / 100);
            }
            else // Fixed
            {
                // Fixed discount amount directly subtracted from total
                discountAmount = DiscountValue;
            }

            // If a maximum discount is set, cap the computed discount
            if (MaximumDiscount.HasValue && discountAmount > MaximumDiscount.Value)
            {
                discountAmount = MaximumDiscount.Value;
            }

            return discountAmount;
        }
    }
}
