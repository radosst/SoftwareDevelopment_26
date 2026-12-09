using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caravans_For_Rent
{
    internal class Caravan
    {
        //Стъпка 1
        //Създават се свойствата на класа

        public int Id { get; set;  }
        public string Model { get; set; }
        public int minGuests { get; set; }
        public int maxGuests { get; set; }
        public bool IsAvaliable { get; set; }

        //Създава се конструктор с параметрите
        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvaliable)
        {
            if (minGuests <= 0)
            {
                throw new ArgumentException("Минималният брой гости трябва да е положително число.", nameof(minGuests));
            }

            if (maxGuests < minGuests)
            {
                throw new ArgumentException("Максималният брой гости не може да е по-малък от минималния.", nameof(maxGuests));
            }

            this.Id = id;
            Model = model;
            this.minGuests = minGuests;
            this.maxGuests = maxGuests;
            IsAvaliable = isAvaliable;
        }

        //Стойностите се запазват като структуриран текст
        public override string ToString()
        {
            return ($"ID:{Id} | Model:{Model} | Minimal Guests:{minGuests} | Maximum Guests:{maxGuests} | Avaliable:{IsAvaliable} ");
        }

        //Стъпка 2
        //Създаваме метод PrintInfo() чрез който за извеждаме данните
        public void PrintInfo()
        {
            Console.WriteLine(ToString());
           
        }

        //Стъпка 3
        //Създаваме мекод,който проверява в какъв диапазон е стойността на guests и извежда True или False
        public bool CanAccommodate(int guests)
        {
            return guests>=minGuests && guests <= maxGuests;
        }

        //Стъпка 4
        //Методът резервира мястото ако то е свободно
        public bool Reserve()
        {
            if (IsAvaliable)
            {
                IsAvaliable=false;
                return true;
            }
            else
            {
                return false;
            }
        }

        //Методът освобождава мястото и го прави отново достъпно за резервация
        public void Release()
        {
            IsAvaliable=true;
        }

        //ДОПЪЛНИТЕЛНИ ЗАДАЧИ

        //Задача 1
        //проверява дали диапазонът от гости е валиден (min > 0 и max >= min)
        public static bool IsValidGuestsRange(int min, int max)
        {
            return min > 0 && max >= min;
        }
        //променя границите за гости на текущата каравана
        public bool ChangeGuestsRange(int newMin, int newMax)
        {
            if (!IsValidGuestsRange(newMin, newMax))
            {
                return false;
            }
           
            //При валиден диапазон обновявам границите на текущия обект
            minGuests = newMin;
            maxGuests = newMax;
            return true;
        }
    }
}
