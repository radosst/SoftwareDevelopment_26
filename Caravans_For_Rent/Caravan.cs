using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caravans_For_Rent
{
    internal class Caravan
    {
        int id;
        string Model;
        int minGuests;
        int maxGuests;
        bool IsAvaliable;

        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvaliable)
        {
            this.id = id;
            Model = model;
            this.minGuests = minGuests;
            this.maxGuests = maxGuests;
            IsAvaliable = isAvaliable;
        }

        public override string ToString()
        {
            return ($"ID:{id} | Model:{Model} | Minimal Guests:{minGuests} | Maximum Guests:{maxGuests} | Avaliable:{IsAvaliable} ");
        }

        public void PrintInfo()
        {
            Console.WriteLine(ToString());
           
        }

        public bool CanAccommodate(int guests)
        {
            return (minGuests <= guests && guests <= maxGuests);
        }
    }
}
