public class Invoice //накладная
{
    public string InvoiceNumber { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CustomerName { get; set; }
    public string CustomerINN { get; set; }
    public List<string> Items { get; private set; } = new List<string>();
    public decimal TotalAmount { get; set; }
    public void AddItem(string item)
    {
        Items.Add(item);
    }
    public void Show()
    {
        Console.WriteLine($"\nНакладная №{InvoiceNumber} от {CreatedDate:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Покупатель: {CustomerName} (ИНН: {CustomerINN})");
        Console.WriteLine("Товары:");
        foreach (var item in Items)
            Console.WriteLine($"  - {item}");
        Console.WriteLine($"Итого: {TotalAmount} руб.");
    }
}
public interface IInvoiceBuilder // абстрактный класс(интерфейс)
{
    void SetInvoiceNumber();// присвоение номера для накладной
    void SetCustomer();//указание покупателя
    void AddGoods();//добавление товаров в накладную
    void SetTotalAmount();//расчет суммы
    Invoice GetInvoice();
}
public class ExpressInvoiceBuilder : IInvoiceBuilder//создание срочной накладной
{
    private Invoice _invoice = new Invoice();

    public void SetInvoiceNumber()
    {
        _invoice.InvoiceNumber = "EXP-" + DateTime.Now.Ticks.ToString().Substring(0, 8);
    }

    public void SetCustomer()
    {
        _invoice.CustomerName = "Срочный клиент";
        _invoice.CustomerINN = "0000000000";
    }

    public void AddGoods()
    {
        _invoice.AddItem("Ноутбук Honor");
        _invoice.AddItem("Мышь беспроводная");
    }

    public void SetTotalAmount()
    {
        _invoice.TotalAmount = 55000;
    }

    public Invoice GetInvoice()
    {
        return _invoice;
    }
}
public class InvoiceDirector
{
    private IInvoiceBuilder _builder;

    public InvoiceDirector(IInvoiceBuilder builder)
    {
        _builder = builder;
    }

    public void ConstructInvoice()
    {
        _builder.SetInvoiceNumber();
        _builder.SetCustomer();
        _builder.AddGoods();
        _builder.SetTotalAmount();
    }

    public Invoice GetInvoice()
    {
        return _builder.GetInvoice();
    }
}
public class RetailInvoiceBuilder : IInvoiceBuilder
{
    private Invoice _invoice = new Invoice();

    public void SetInvoiceNumber()
    {
        _invoice.InvoiceNumber = "РН-" + DateTime.Now.ToString("yyyyMMddHHmmss");
    }

    public void SetCustomer()
    {
        _invoice.CustomerName = "Иванов И.И.";
        _invoice.CustomerINN = "123456789012";
    }

    public void AddGoods()
    {
        _invoice.AddItem("Стул офисный");
        _invoice.AddItem("Стол компьютерный");
        _invoice.AddItem("Лампа настольная");
    }

    public void SetTotalAmount()
    {
        _invoice.TotalAmount = 12500;
    }

    public Invoice GetInvoice()
    {
        return _invoice;
    }
}
public class WholesaleInvoiceBuilder : IInvoiceBuilder
{
    private Invoice _invoice = new Invoice();

    public void SetInvoiceNumber()
    {
        _invoice.InvoiceNumber = "OPT-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
    }

    public void SetCustomer()
    {
        _invoice.CustomerName = "ООО 'ТехноТрейд'";
        _invoice.CustomerINN = "7701234567";
    }

    public void AddGoods()
    {
        _invoice.AddItem("Монитор 24\" — 20 шт");
        _invoice.AddItem("Клавиатура — 50 шт");
        _invoice.AddItem("Мышь — 50 шт");
    }

    public void SetTotalAmount()
    {
        _invoice.TotalAmount = 350000;
    }

    public Invoice GetInvoice()
    {
        return _invoice;
    }
}
class Program
{
    static void Main(string[] args)
    {
        // Срочная накладная
        var expressDirector = new InvoiceDirector(new ExpressInvoiceBuilder());
        expressDirector.ConstructInvoice();
        var expressInvoice = expressDirector.GetInvoice();
        expressInvoice.Show();

        // Розничная накладная
        var retailDirector = new InvoiceDirector(new RetailInvoiceBuilder());
        retailDirector.ConstructInvoice();
        var retailInvoice = retailDirector.GetInvoice();
        retailInvoice.Show();

        // Оптовая накладная
        var wholesaleDirector = new InvoiceDirector(new WholesaleInvoiceBuilder());
        wholesaleDirector.ConstructInvoice();
        var wholesaleInvoice = wholesaleDirector.GetInvoice();
        wholesaleInvoice.Show();

        Console.ReadKey();
    }
}


