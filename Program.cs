//Ejercicio_#4_Marcos_Monzón_Progrmación_2

using System; // Importa el espacio de nombres System, necesario para usar la clase Console

namespace EjerciciosConMetodos // Define el espacio de nombres del programa
{
    class Program // Clase principal del programa
    {
        static void Main(string[] args) // Método principal donde inicia el programa
        {
            bool continuar = true; // Variable de control para repetir el menú

            // Ciclo while que mantiene el programa en ejecución mientras "continuar" sea verdadero
            while (continuar)
            {
                Console.Clear(); // Limpia la consola en cada vuelta para mostrar el menú limpio
                Console.WriteLine("===== MENU PRINCIPAL ====="); // Título del menú
                Console.WriteLine("1. Multiplicar dos números"); // Opción 1
                Console.WriteLine("2. Calcular área de un rectángulo"); // Opción 2
                Console.WriteLine("3. Verificar si un número es par o impar"); // Opción 3
                Console.WriteLine("4. Calcular valor total de un producto"); // Opción 4 (nuevo programa)
                Console.WriteLine("5. Salir"); // Opción 5 para salir
                Console.Write("Seleccione una opción: "); // Solicita la opción al usuario

                int opcion = int.Parse(Console.ReadLine()); // Convierte la entrada en número entero

                // Estructura switch para ejecutar la opción seleccionada
                switch (opcion)
                {
                    case 1: // Multiplicación de dos números
                        Console.Write("\nIngrese el primer número: ");
                        int a = int.Parse(Console.ReadLine());

                        Console.Write("Ingrese el segundo número: ");
                        int b = int.Parse(Console.ReadLine());

                        int producto = Multiplicar(a, b); // Llama al método Multiplicar
                        Console.WriteLine("\nEl producto es: " + producto);
                        break;

                    case 2: // Calcular área de un rectángulo
                        AreaRectangulo(); // Llama al método correspondiente
                        break;

                    case 3: // Verificar par o impar
                        EsPar(); // Llama al método correspondiente
                        break;

                    case 4: // Calcular valor total de un producto
                        ProductoTotal(); // Llama al método correspondiente
                        break;

                    case 5: // Salir
                        continuar = false; // Cambia la variable a falso para terminar el ciclo
                        break;

                    default: // Si el usuario ingresa una opción inválida
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                // Si el usuario no eligió salir, se le pregunta si desea volver al menú
                if (opcion != 5)
                {
                    Console.WriteLine("\n¿Desea volver al menú? (s/n): ");
                    string respuesta = Console.ReadLine().ToLower();

                    if (respuesta != "s") // Si no responde "s", se sale del ciclo
                    {
                        continuar = false;
                    }
                }
            }

            Console.WriteLine("\nGracias por usar el programa. ¡Hasta pronto!");
        }

        // ===== MÉTODO 1 =====
        // Método que recibe dos números enteros y devuelve su producto
        static int Multiplicar(int a, int b)
        {
            return a * b; // Devuelve el resultado
        }

        // ===== MÉTODO 2 =====
        // Método que solicita ancho y alto y calcula el área de un rectángulo
        static void AreaRectangulo()
        {
            Console.Write("\nIngrese el ancho del rectángulo: ");
            double ancho = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el alto del rectángulo: ");
            double alto = double.Parse(Console.ReadLine());

            double area = ancho * alto; // Fórmula del área
            Console.WriteLine("\nEl área del rectángulo es: " + area);
        }

        // ===== MÉTODO 3 =====
        // Método que solicita un número y muestra si es par o impar
        static void EsPar()
        {
            Console.Write("\nIngrese un número: ");
            int num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine("El número " + num + " es PAR.");
            else
                Console.WriteLine("El número " + num + " es IMPAR.");
        }

        // ===== MÉTODO 4 =====
        // Método que solicita los datos de un producto y calcula su valor total
        static void ProductoTotal()
        {
            Console.Write("\nIngrese la descripción del producto: ");
            string descripcion = Console.ReadLine(); // Texto que describe el producto

            Console.Write("Ingrese el precio unitario del producto: ");
            double precio = double.Parse(Console.ReadLine()); // Precio por unidad

            Console.Write("Ingrese la cantidad del producto: ");
            int cantidad = int.Parse(Console.ReadLine()); // Cantidad de unidades

            double total = precio * cantidad; // Valor total
            Console.WriteLine("\nProducto: " + descripcion);
            Console.WriteLine("Cantidad: " + cantidad);
            Console.WriteLine("Precio unitario: Q" + precio);
            Console.WriteLine("Valor total: Q" + total);
        }
    }
}
