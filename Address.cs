using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask1
{
    public struct Address
    {
        public string Street;
        public string City;
        public int ZipCode;

        public Address(string street, string city, int zipCode) { 
            Street = street;
            City = city;
            ZipCode = zipCode;
        }
    }
}
