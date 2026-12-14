using System.Globalization;
using System.Text;
using Lab01_CSharpReview;

// Lab 01: C# Programming Review — โปรแกรมคำนวณราคาสินค้าหลังหักส่วนลด
// Core Tasks 1–4 + Extension Task (List<Product> และเมนู)

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// โหมดทดสอบ: --input <ไฟล์> ให้อ่านข้อมูลนำเข้าจากไฟล์แทนการพิมพ์ (ใช้กับ launch profile ใน Visual Studio)
if (args.Length == 2 && args[0] == "--input")
{
    Console.SetIn(new StreamReader(args[1], Encoding.UTF8));
    AppState.EchoInput = true;
    Console.WriteLine($"[Test input: {args[1]}]");
}

Console.WriteLine("=== Price Calculator (Lab 01: C# Programming Review) ===");

// ---------- งานที่ 4: สร้าง Object จาก Class Product อย่างน้อย 2 รายการ ----------
Product product1 = new Product("Keyboard", 250m, 3);
Product product2 = new Product("Mouse", 150m, 2);
Console.WriteLine("--- Task 4: Product objects ---");
Console.WriteLine(FormatLine(product1));
Console.WriteLine(FormatLine(product2));

// ---------- Extension Task: รายการสินค้าที่ผู้ใช้เพิ่มเอง ----------
var products = new List<Product>();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Menu: (1) Add product  (2) Show products  (3) Calculate total  (0) Exit");
    string choice = ReadText("Select: ");

    switch (choice)
    {
        case "1":
            AddProduct(products);
            break;
        case "2":
            ShowProducts(products);
            break;
        case "3":
            ShowGrandTotal(products);
            break;
        case "0":
            Console.WriteLine("Goodbye.");
            return;
        default:
            Console.WriteLine("[!] Invalid menu. Please enter 1, 2, 3 or 0.");
            break;
    }
}

// ---------- งานที่ 1: รับข้อมูลและตรวจสอบ ----------

static void AddProduct(List<Product> products)
{
    string name = ReadName("Product name: ");
    decimal price = ReadPrice("Unit price (THB): ");
    int quantity = ReadQuantity("Quantity: ");

    var product = new Product(name, price, quantity);   // สร้าง Object
    products.Add(product);

    Console.WriteLine("Added -> " + FormatLine(product));
}

static string ReadName(string prompt)
{
    while (true)
    {
        string name = ReadText(prompt);
        if (!string.IsNullOrWhiteSpace(name))
            return name;
        Console.WriteLine("[!] Product name must not be empty.");
    }
}

static decimal ReadPrice(string prompt)
{
    while (true)
    {
        string input = ReadText(prompt);
        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            Console.WriteLine("[!] Price must be a number.");
        else if (price < 0)
            Console.WriteLine("[!] Price must be greater than or equal to 0.");
        else
            return price;
    }
}

static int ReadQuantity(string prompt)
{
    while (true)
    {
        string input = ReadText(prompt);
        if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity))
            Console.WriteLine("[!] Quantity must be a whole number.");
        else if (quantity <= 0)
            Console.WriteLine("[!] Quantity must be greater than 0.");
        else
            return quantity;
    }
}

/// <summary>
/// อ่านข้อความ 1 บรรทัด ถ้า input มาจากไฟล์ (redirect) จะพิมพ์ค่าที่อ่านได้ออกมาด้วย
/// เพื่อให้เห็นข้อมูลนำเข้าในผลการรัน
/// </summary>
static string ReadText(string prompt)
{
    Console.Write(prompt);
    string? line = Console.ReadLine();
    if (line is null)
    {
        Console.WriteLine();
        Console.WriteLine("(end of input)");
        Environment.Exit(0);
    }
    if (Console.IsInputRedirected || AppState.EchoInput)
        Console.WriteLine(line);
    return line.Trim();
}

// ---------- แสดงผล (ใช้ Method จากงานที่ 3) ----------

static string FormatLine(Product p)
{
    decimal total = p.GetTotal();
    decimal discount = PriceCalculator.CalculateDiscount(total);
    decimal net = PriceCalculator.CalculateNetPrice(total, discount);
    return $"Product: {p.Name} | Quantity: {p.Quantity} | Unit price: {p.Price:F2} | " +
           $"Total: {total:F2} | Discount: {discount:F2} | Net: {net:F2} บาท";
}

static void ShowProducts(List<Product> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("No products yet.");
        return;
    }
    for (int i = 0; i < products.Count; i++)
        Console.WriteLine($"{i + 1}. {FormatLine(products[i])}");
}

static void ShowGrandTotal(List<Product> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("No products yet.");
        return;
    }
    decimal total = products.Sum(p => p.GetTotal());
    decimal discount = PriceCalculator.CalculateDiscount(total);
    decimal net = PriceCalculator.CalculateNetPrice(total, discount);
    Console.WriteLine($"Items: {products.Count} | Total: {total:F2} | Discount: {discount:F2} | Net: {net:F2} บาท");
}

/// <summary>สถานะของโปรแกรม: EchoInput = แสดงค่าที่อ่านจากไฟล์ทดสอบบนหน้าจอ</summary>
static class AppState
{
    public static bool EchoInput;
}
