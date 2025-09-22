using Raylib_cs;

namespace Solucion_juego_final
{
	internal class GameManager
	{
		static bool enJuego = true;
		static int ventanaAncho = 0;
		static int ventanaAlto = 0;
		static string ventanaTitulo = "";

		static int fps = 60;

		public static void Exit()
		{
			enJuego = false;
		}



		public GameManager(int ancho, int alto, string titulo)
		{
			ventanaAncho = ancho;
			ventanaAlto = alto;
			ventanaTitulo = titulo;
		}


		public void Run()
		{
			Init();

			while (!Raylib.WindowShouldClose() && enJuego)
			{
				Update();
				Draw();
			}

			Destroy();
		}

		void Init()
		{
			Raylib.InitWindow(ventanaAncho, ventanaAlto, ventanaTitulo);
			Raylib.SetTargetFPS(fps);

			Raylib.SetExitKey(KeyboardKey.Null);

			SceneManager.LoadScene(new MainMenu());
		}
		void Update()
		{
			SceneManager.GetActualScene().Update();
		}
		void Draw()
		{
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.Black);

			SceneManager.GetActualScene().Draw();

			Raylib.EndDrawing();
		}
		void Destroy()
		{
			SceneManager.GetActualScene().Destroy();

			Raylib.CloseWindow();
		}
	}
}
