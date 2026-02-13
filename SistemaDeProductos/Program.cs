using System;

namespace TechSolutions
{

    class productos
    {

        public string Nombre { get; set; } = "";
        public string Precio { get; set; } = "";
        public string Cantidad { get; set; } = "";





    }

    class program
    {

        static void Main(string[] arg)
        {

            productos info = new productos();

            info.Nombre = "Laptop Lenovo";
            info.Precio = "50000";
            info.Cantidad = "25";

            Console.WriteLine($"Nombre del producto: {info.Nombre}");
            Console.WriteLine($"Nombre del producto: {info.Precio}");
            Console.WriteLine($"Nombre del producto: {info.Cantidad}");


            productos info2 = new productos();

            Console.WriteLine("======================");

            info2.Nombre = "ASUS F16";
            info2.Precio = "60000";
            info2.Cantidad = "30";

            Console.WriteLine($"Nombre del producto: {info2.Nombre}");
            Console.WriteLine($"Nombre del producto: {info2.Precio}");
            Console.WriteLine($"Nombre del producto: {info2.Cantidad}");










        }




    }





}