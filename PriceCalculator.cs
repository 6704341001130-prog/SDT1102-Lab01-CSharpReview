namespace Lab01_CSharpReview;

/// <summary>
/// งานที่ 2 และ 3 — คำนวณส่วนลดตามยอดซื้อรวม และราคาสุทธิ
/// </summary>
public static class PriceCalculator
{
    /// <summary>
    /// คืนค่า "จำนวนเงินส่วนลด" (บาท) จากยอดซื้อรวม
    /// ต่ำกว่า 500 = 0%, 500 ถึงต่ำกว่า 1,000 = 5%, ตั้งแต่ 1,000 ขึ้นไป = 10%
    /// </summary>
    public static decimal CalculateDiscount(decimal total)
    {
        decimal rate;
        if (total >= 1000m)
            rate = 0.10m;
        else if (total >= 500m)
            rate = 0.05m;
        else
            rate = 0m;

        return Math.Round(total * rate, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>ราคาสุทธิ = ยอดซื้อรวม − ส่วนลด</summary>
    public static decimal CalculateNetPrice(decimal total, decimal discount) => total - discount;
}
