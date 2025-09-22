using Raylib_cs;

namespace Solucion_juego_final
{
    internal class Program
    {
        static void Main()
        {
            GameManager gm = new GameManager(800, 600, "Prueba de juego");

            // Execute - InitGame
            gm.Run();
		}
    }
}
