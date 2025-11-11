using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CameraRental.Models;

public class RentalItem
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public double DailyRate { get; set; }
}

public class CameraKit
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public double DailyRate { get; set; } = 0.0;

        public bool Booked { get; protected set; }    = false;

        public bool ReturnKit { get; set; } = false;
        public CameraKit()
        {
            Console.WriteLine("CameraKit Instance Created.");
        }

        public CameraKit(string brand, string model, double dailyRate)
        {
            if(string.IsNullOrWhiteSpace(brand))
            {
                throw new ArgumentException("Brand cannot be null or empty.", nameof(brand));           
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Model cannot be null or empty.", nameof(model));
            }
            Brand = brand;
            Model = model;
            DailyRate = dailyRate;
        }

        public void Display()
        {
            Console.WriteLine("DriverCameraKit Display Called");
            Console.WriteLine(new string('*', 40));
            Console.WriteLine($"Brand: {Brand}, Model: {Model}, Daily Rate: {DailyRate}");
        }

        public void Book()
        {
            if (Booked)
            {
                Console.WriteLine("Camera kit is already booked.");
            }
            else
            {
                Booked = true;
                Console.WriteLine("Camera kit booked.");
            }
        }

        public void Return()
        {
            if (!Booked)
            {
                Console.WriteLine("Kit has not been Booked.");
            }
            else
            {
                Booked = false;
                Console.WriteLine("Camera has been Returned.");
            }
        }

        public void ReturnItem()
        {
            throw new NotImplementedException();
        }

        public string isBooked()
        {
            throw new NotImplementedException();
        }
    }
//{
        //public bool isBooked() => Booked;
//}