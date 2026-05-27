namespace Materia3C.Cafeteria
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SISTEMA DE GESTIÓN DE PEDIDOS - CAFETERÍA\n");

            // Creación de la lista genérica basada en la Superclase
            List<Bebida> pedido = new List<Bebida>();

            //BEBIDAS CALIENTES
            pedido.Add(new BebidaCaliente("Café Americano", "Grande", 92.5f, 45.00));
            pedido.Add(new BebidaCaliente("Chocolate Caliente", "Mediano", 95.0f, 55.00));
            pedido.Add(new BebidaCaliente("Latte Macchiato", "Pequeño", 88.0f, 50.00));
            pedido.Add(new BebidaCaliente("Capuchino", "Grande", 90.0f, 65.00));

            //BEBIDAS FRÍAS
            pedido.Add(new BebidaFria("Frappé de Capuchino", "Mediano", 5, 60.00));
            pedido.Add(new BebidaFria("Té Helado con Limón", "Grande", 8, 40.00));
            pedido.Add(new BebidaFria("Limonada Frozen", "Grande", 10, 35.00));
            pedido.Add(new BebidaFria("Smoothie de Fresa", "Mediano", 6, 48.00));
            pedido.Add(new BebidaFria("Mojito sin Alcohol", "Grande", 12, 55.00));

            Console.WriteLine("PREPARACIÓN DE BEBIDAS\n");

            double totalGeneral = 0;

            //RECORRIDO POLIMÓRFICO 
            foreach (Bebida bebida in pedido)
            {
                // Mostrar preparación
                Console.WriteLine(bebida.Preparar());

                // REGLA 1: Bebida Caliente > 88°C
                if (bebida is BebidaCaliente bebidaCaliente && bebidaCaliente.Temperatura > 88)
                {
                    Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                }

                // REGLA 2: Bebida Fría con más de 7 cubos de hielo
                if (bebida is BebidaFria bebidaFria && bebidaFria.CantidadHielo > 7)
                {
                    Console.WriteLine("[!] ADVERTENCIA: Bebida muy helada, podría cristalizarse!");
                }

                Console.WriteLine();
            }

            // SUMATORIA ECONÓMICA
            Console.WriteLine("RESUMEN ECONÓMICO\n");

            foreach (Bebida bebida in pedido)
            {
                totalGeneral += bebida.Precio;
            }

            Console.WriteLine($"Total del pedido: {totalGeneral:C}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
