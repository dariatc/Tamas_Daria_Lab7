using System;
using System.Collections.Generic;
using System.Text;

namespace TamasDariaLab7.Data; //pt a retine numele si locatia bd

    public class Constants
    {
        public static string BaseAdress = 
            DeviceInfo.Platform == DevicePlatform.Android 
            ? "https://xnpkjjtz-5102.euw.devtunnels.ms/"
            : "http://localhost:5102";
    }
