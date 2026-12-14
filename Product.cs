namespace Lab01_CSharpReview;

/// <summary>
/// งานที่ 4 — OOP: สินค้า 1 รายการ เก็บชื่อ ราคาต่อหน่วย และจำนวน
/// </summary>
public class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }

    public Product(string name, decimal price, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be >= 0.");
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be > 0.");

        Name = name.Trim();
        Price = price;
        Quantity = quantity;
    }

    /// <summary>คำนวณยอดซื้อของสินค้ารายการนี้ (ราคาต่อหน่วย × จำนวน)</summary>
    public decimal GetTotal() => Price * Quantity;
}
