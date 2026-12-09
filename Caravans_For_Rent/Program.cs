namespace Caravans_For_Rent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ОБЩО УПРАЖНЕНИЕ

            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //стъпка 1
            //добавят се нови каравани
            Console.WriteLine("=====Всички каравани=====");
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Big", 5, 8, true); //добавяне на нова каравана

            //стъпка 2
            //Караваните се показват не чрез Console.WriteLine(caravan1); а чрез нов метод PrintInfo()
            caravan1.PrintInfo();
            caravan2.PrintInfo();
            caravan3.PrintInfo();

            //стъпка 3
            //Извежда дали стойността на гостите е в правилния диапазон чрез True/False
            bool guestFit1 = caravan1.CanAccommodate(2);
            Console.WriteLine(guestFit1);
            bool guestFit2 = caravan1.CanAccommodate(5);
            Console.WriteLine(guestFit2);
            bool guestFit3 = caravan2.CanAccommodate(1);
            Console.WriteLine(guestFit3);
            bool guestFit4 = caravan2.CanAccommodate(2);
            Console.WriteLine(guestFit4);
            bool guestFit5 = caravan3.CanAccommodate(5);
            Console.WriteLine(guestFit5);
            bool guestFit6 = caravan3.CanAccommodate(8);
            Console.WriteLine(guestFit6);

            //стъпка 4
            //Извежда първото и второто резервиране на caravan1
            bool FirstGuestReserve = caravan1.Reserve();
            Console.WriteLine($"=====Първа резервация:{FirstGuestReserve}=====");
            caravan1.PrintInfo();
            caravan2.PrintInfo();
            Console.WriteLine();
            bool SecondGuestReserve = caravan1.Reserve();
            Console.WriteLine($"====Втара резервация:{SecondGuestReserve}=====");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            //Извежда освободените каравани
            Console.WriteLine();
            Console.WriteLine("=====Свободни каравани=====");
            caravan1.Release();
            caravan1.PrintInfo();
            caravan2.PrintInfo();
            Console.WriteLine();

            //Стъпка 5
            //Довавяне на лист ,в който да се запазва информацията за караваните
            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            int searchedId = 1;
            Caravan? found = FindById(caravans, searchedId);

            // Проверка със съществуващо Id 
            if (found == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                found.PrintInfo();
                bool reserved = found.Reserve();
                Console.WriteLine($"Резервирана успешно: {reserved}");
                found.PrintInfo();

                // Проверка, че found и caravan1 сочат към един и същ обект
                Console.WriteLine("Проверка на caravan1 след промяната:");
                caravan1.PrintInfo();
            }

            Console.WriteLine();

            // Проверка с несъществуващо Id (например 99)
            Caravan? notFound = FindById(caravans, 99);
            if (notFound == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                notFound.PrintInfo();
                notFound.Reserve();
                notFound.PrintInfo();
            }

            //създавам метод който да обхожда караваните и да търси съвпадение по Id
            static Caravan? FindById(List<Caravan> caravans, int id)
            {
                foreach (Caravan caravan in caravans)
                {
                    if(caravan.Id==id)
                    {
                        return caravan;
                    }
                      
                }
                return null;
            }

            //Стъпка 6
            //Търсене чрез Id с проверки дали Id-то е валидно
            Console.WriteLine();
            Console.Write("Въведи Id на каравана: ");
            string? enterId = Console.ReadLine();

            if (!int.TryParse(enterId, out int id))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (id <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan? foundById = FindById(caravans, id);

                if (foundById == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    //проверка за местата в караваната с проверки дали въведените стойности за места са валидни
                    foundById.PrintInfo();

                    Console.Write("Въведи брой гости: ");
                    string? enterGuests = Console.ReadLine();

                    if (!int.TryParse(enterGuests, out int guests))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guests <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положително число");
                    }
                    else
                    {
                        bool canFit = foundById.CanAccommodate(guests);
                        Console.WriteLine($"Може ли да побере {guests} гости: {canFit}");

                        //Стъпка 8
                        //След проверка ,че караваната е подходяща караваната става резервирана(False) и вече не е в листа със свободни каравани
                        if (foundById.CanAccommodate(guests))
                        {
                            Console.WriteLine("Караваната е подходяща за броя гости.");
                            bool reserved = foundById.Reserve();
                            Console.WriteLine(reserved ? "Резервацията е успешна!" : "Караваната вече е резервирана.");
                        }
                        else
                        {
                            Console.WriteLine("Караваната не е подходяща за този брой гости.");
                        }
                    }
                }
            }

            //Стъпка 7
            //Методът за създаване на нов лист ,в който да се пазят свободните каравани
            Console.WriteLine();
            static List<Caravan>GetAvailableCaravans(List<Caravan>caravans)
            {
                List<Caravan> availableCaravans = new List<Caravan>();

                foreach (Caravan caravan in caravans)
                {
                    if (caravan.IsAvaliable)
                    {
                        availableCaravans.Add(caravan);
                    }
                }

                return availableCaravans;
            }

          
            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);
            //Проверката дали има свободни каравани ,ако няма изписва "Няма свободни каравани."
            //ако има PrintInfo()
            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                Console.WriteLine("Свободни каравани:");
                foreach (Caravan caravan in availableCaravans)
                {
                    caravan.PrintInfo();
                }
            }

            //ДОПЪЛНИТЕЛНИ ЗАДАЧИ

            //Задача 1
            //извиквам метода ChangeGuestsRange върху конкретен обект
            Console.WriteLine();
            bool rangeChanged = caravan1.ChangeGuestsRange(3, 6);
            Console.WriteLine($"Промяна на диапазона на caravan1: {rangeChanged}");
            caravan1.PrintInfo();
            Console.WriteLine();

            //Задача 2

            static List<Caravan> SearchByModel(List<Caravan> caravans, string searchedText)
            {
                //Създавам нов празен списък за резултатите
                List<Caravan> matches = new List<Caravan>();

                //Ако търсеният текст е празен, само интервали или null, връщам празния списък
                if (string.IsNullOrWhiteSpace(searchedText))
                {
                    return matches;
                }

                string normalizedSearch = searchedText.Trim().ToLower();

                //Обхождам всички каравани
                foreach (Caravan caravan in caravans)
                {
                    //Проверявам дали Model съдържа търсения текст
                    if (caravan.Model != null && caravan.Model.ToLower().Contains(normalizedSearch))
                    {
                        matches.Add(caravan);
                    }
                }
                return matches;
            }

            //търсене по част от модела
            Console.Write("\nВъведи текст за търсене по модел: ");
            string? searchInput = Console.ReadLine();

            List<Caravan> foundByModel = SearchByModel(caravans, searchInput ?? string.Empty);

            if (foundByModel.Count == 0)
            {
                Console.WriteLine("Няма намерени каравани");
            }
            else
            {
                foreach (Caravan caravan in foundByModel)
                {
                    caravan.PrintInfo();
                }
            }
        }        
        
    }
}
