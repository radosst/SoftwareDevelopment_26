namespace OrderItem_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Създаваме два различни артикула
            OrderItem item1 = new OrderItem("Суши", 7, 6.50m);
            OrderItem item2 = new OrderItem("Картофи", 17, 3);

            Console.WriteLine($"Начален GetTotal() за item1: {item1.GetTotal():F2}"); 
            Console.WriteLine($"Начален GetTotal() за item2: {item2.GetTotal():F2}");

            // Валидна промяна на item1 -> true и GetTotal() става 8.00
            bool changed1 = item1.Change(4, 2.00m);
            Console.WriteLine($"Change(4, 2.00) -> {changed1}; GetTotal() = {item1.GetTotal():F2}");

            // Невалидна промяна на item1 -> false и старите стойности (4 и 2.00) се запазват
            bool changed2 = item1.Change(0, 5.00m);
            Console.WriteLine($"Change(0, 5.00) -> {changed2}; GetTotal() = {item1.GetTotal():F2}");
        }
    }
}
