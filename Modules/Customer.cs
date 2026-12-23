using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class Customer
    {
        public int id { get; set; }
        public string name { get; set; }
        public int phonenumber {  get; set; }
        public Customer(int ID,String Name,int Phone) {
              id=ID;
            name=Name;
            phonenumber=Phone;
        
        }
        public void updateinfo(string name,int phone)
        {
            this.name=name;
            this.phonenumber=phone;

        }
        public override string ToString()
        {
            return $"CustomerId{id}  Name{name}  phonenumber{phonenumber}";
        }
    }
}
