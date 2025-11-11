using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CameraRental.Models;

namespace CameraRental.Models
{
    public static class DriverCameraKit
    {
        public static void Run()

            // Implementation for DriverCameraKit
        {
            CameraKit cameraKit = new CameraKit("Canon", "Model", 230.33);
            cameraKit.Display();
            cameraKit.Book(); // not booked yet so ok to do
            cameraKit.Display();
            cameraKit.Book(); //already booked so should not be able to do
            cameraKit.ReturnItem();
            cameraKit.Display();
            Console.WriteLine($"Camera Kit is booked: {cameraKit.isBooked()}");
            Console.WriteLine($"Camera Kit is not booked: {cameraKit.isBooked()}");
            if (!cameraKit.Booked)
            {
                cameraKit.Book();
                Console.WriteLine("Camera kit is now returned and available for booking");
            }
        }
    }
}