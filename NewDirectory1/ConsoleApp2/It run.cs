Console.Write("Price: ");
double price = Convert.ToDouble(Console.ReadLine());

Console.Write("Count: ");
int count = Convert.ToInt32(Console.ReadLine());

Console.Write("Pay with (Cahw => 01 or 2 <=Card ): ");
int pay = Convert.ToInt32(Console.ReadLine());

if (count <= 0)
{
    Console.WriteLine("Wrong count");
    return;
}

double total = price * count;
double discount;


if (total < 500)
{
    discount = total * 0.10;
}
else
{
    discount = 0;
}

double toPay = total - discount;

Console.WriteLine($"Total: {total:F2}");
Console.WriteLine($"Discount: {discount:F2}");
Console.WriteLine($"To pay: {toPay:F2}");

switch (pay)
{
    case 1:
        Console.WriteLine("Payment: Cash");
        break;

    case 2:
        Console.WriteLine("Payment: Card");
        break;

    default:
        Console.WriteLine("Wrong payment");
        break; 
}