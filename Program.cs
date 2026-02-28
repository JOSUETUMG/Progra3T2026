namespace MetodoBusqueda
{
    class Program
    {
        static void Main(string[] arg)
        {
            int [] datos = {10, 20, 30, 40, 50, 60, 70, 80, 90, 100};
            bool continuar = true;

            while (continuar)
            {

            Console.Clear();
            Console.WriteLine("== BIENVENIDO AL SISTEMA DE BUSQUEDA == ");
            Console.WriteLine("Arreglo actual : "+string.Join(", ", datos));
            Console.WriteLine("\n¿Que metodo desea usar");
            Console.WriteLine("1. Busqueda Lineal");
            Console.WriteLine("2. Busqueda Binaria");
            Console.WriteLine("3. Salir");
            Console.WriteLine("Seleccione una opcion: ");

                var opcion = Console.ReadLine();

                if (opcion == "3")
            {
                continuar = false;
                Console.WriteLine("Saliendo del programa...");
                continue;
            }
            Console.WriteLine("Ingrese el numero a buscar: ");

            if (int.TryParse(Console.ReadLine(), out int objeto))
            {
                int resultado = -1;

                if (opcion == "1")
                {
                    resultado = BusquedaLineal(datos, objeto);
                    Console.WriteLine("\n[Ejecutando Busqueda Lineal]");
                }
                else if (opcion == "2")
                {
                    resultado = BusquedaBinaria(datos, objeto);
                    Console.WriteLine("\n[Ejecutando Busqueda Binaria]");
                }
                else
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    return;
                }
                if (resultado != -1)
                {
                    Console.WriteLine("¡Encontrado! El numero esta en el indice: " + resultado);
                }
                else
                {
                    Console.WriteLine("El numero no existe en la lista.");
                }
            }
            else
            {
                Console.WriteLine("Error : Debe ingresar un numero entero valido.");
            }
            Console.WriteLine("\nPresione Enter para volver al menu..");
            Console.ReadLine();
            }

        static int BusquedaLineal(int[] arreglo, int b)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (arreglo[i] == b) return i;
            }
            return -1;
        }
        static int BusquedaBinaria(int[]arreglo, int b)
        {
            int inicio = 0;
            int fin = arreglo.Length - 1;
            while (inicio <= fin)
            {
                int medio = inicio + (fin - inicio) / 2;
                if (arreglo[medio] == b) return medio;
                else if (arreglo[medio] < b) inicio = medio + 1;
                else fin = medio - 1;
            }
            return -1;
        }
    }
}
}