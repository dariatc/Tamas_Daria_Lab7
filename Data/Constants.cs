using System;
using System.Collections.Generic;
using System.Text;

namespace TamasDariaLab7.Data; //pt a retine numele si locatia bd

    public class Constants
    {
        public static string BaseAdress = 
            DeviceInfo.Platform == DevicePlatform.Android 
            ? "http://10.0.2.2:5102"
            : "https://localhost:5102";
    }
