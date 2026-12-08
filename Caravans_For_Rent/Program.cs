namespace Caravans_For_Rent
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            //стъпка 1
            //добавят се нови каравани
            Console.WriteLine("=====All caravans=====");
            Caravan caravan1= new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            
            //стъпка 2
            //Караваните се показват не чрез Console.WriteLine(caravan1); а чрез нов метод PrintInfo()
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            //стъпка 3
            //Извежда дали стойността на гостите е в правилния диапазон чрез True/False
            bool guestFit1 = caravan1.CanAccommodate(2);
            Console.WriteLine(guestFit1);
            bool guestFit2 = caravan1.CanAccommodate(5);
            Console.WriteLine(guestFit2);
            bool guestFit3 = caravan1.CanAccommodate(1);
            Console.WriteLine(guestFit3);
            bool guestFit4 = caravan2.CanAccommodate(3);
            Console.WriteLine(guestFit4);

            //стъпка 4
            //Извежда първото и второто ре зервиране на caravan1/caravan2
            bool FirstGuestReserve = caravan1.Reserve();
            Console.WriteLine($"=====First guest reserve:{FirstGuestReserve}=====");
            caravan1.PrintInfo();
            caravan2.PrintInfo();
            Console.WriteLine();
            bool SecondGuestReserve = caravan1.Reserve();
            Console.WriteLine($"====Second guest reserve:{SecondGuestReserve}=====");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            //Извежда освободените каравани
            Console.WriteLine();
            Console.WriteLine("=====Free caravans=====");
            caravan1.Release();
            caravan1.PrintInfo();
            caravan2.PrintInfo();
        }
    }
}
