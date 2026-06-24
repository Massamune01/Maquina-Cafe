using Class_Maquina_Cafe.Domain;

class Program
{
    static void Main(string[] args)
    {
        // Little Console Program

        var maquina = new Maquina_de_Cafe();
        maquina.setCafetera(new Cafetera(100));
        maquina.setVasosPequeno(new Vaso(cantidadVasos: 10, contenido: Maquina_de_Cafe.OZ_PEQUENO));
        maquina.setVasosMediano(new Vaso(cantidadVasos: 10, contenido: Maquina_de_Cafe.OZ_MEDIANO));
        maquina.setVasosGrande(new Vaso(cantidadVasos: 10, contenido: Maquina_de_Cafe.OZ_GRANDE));
        maquina.setAzucarero(new Azucarero(cantidadAzucar: 50));

        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       ☕  MÁQUINA DE CAFÉ  ☕         ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            Console.WriteLine("Seleccione el tamaño de su vaso:");
            Console.WriteLine("  [1] Pequeño  →  3 Oz");
            Console.WriteLine("  [2] Mediano  →  5 Oz");
            Console.WriteLine("  [3] Grande   →  7 Oz");
            Console.Write("\nOpción: ");

            string tipoClave;
            switch (Console.ReadLine()?.Trim())
            {
                case "1": tipoClave = "pequeno"; break;
                case "2": tipoClave = "mediano"; break;
                case "3": tipoClave = "grande"; break;
                default:
                    Console.WriteLine("\n⚠  Opción inválida. Presione Enter para intentar de nuevo.");
                    Console.ReadLine();
                    continue;
            }

            Vaso? vaso = maquina.getTipoDeVaso(tipoClave);
            if (vaso == null)
            {
                Console.WriteLine("\n⚠  Tipo de vaso no reconocido.");
                Console.ReadLine();
                continue;
            }

            Console.Write("\nIngrese la cantidad de cucharadas de azúcar (0 = sin azúcar): ");
            if (!int.TryParse(Console.ReadLine(), out int azucar) || azucar < 0)
            {
                Console.WriteLine("\n⚠  Cantidad inválida. Presione Enter para intentar de nuevo.");
                Console.ReadLine();
                continue;
            }

            Console.WriteLine();
            string resultado = maquina.getVasoDeCafe(vaso, 1, azucar);

            bool esError = resultado.StartsWith("No hay");
            Console.WriteLine(esError ? $"❌  {resultado}" : $"✅  {resultado}");

            if (!esError)
                Console.WriteLine("\n  >> Recoja su vaso en la bandeja. <<");

            Console.WriteLine("\n¿Desea otro café? [s/n]: ");
            string resp = Console.ReadLine()?.Trim().ToLower() ?? "n";
            continuar = resp == "s" || resp == "si" || resp == "sí";
        }

        Console.WriteLine("\n¡Hasta pronto! ☕");
    }
}