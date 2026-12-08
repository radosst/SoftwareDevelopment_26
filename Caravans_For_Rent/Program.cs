namespace Caravans_For_Rent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Caravan caravan1= new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            bool guestFit1 = caravan1.CanAccommodate(2);
            Console.WriteLine(guestFit1);
            bool guestFit2 = caravan1.CanAccommodate(5);
            Console.WriteLine(guestFit2);
            bool guestFit3 = caravan1.CanAccommodate(1);
            Console.WriteLine(guestFit3);
            bool guestFit4 = caravan2.CanAccommodate(3);
            Console.WriteLine(guestFit4);
        }
    }
}
