using Raylib_cs;

namespace Solucion_juego_final
{
	internal class MainMenu : Scene
	{
		Texture2D fondo;


		public MainMenu()
		{

		}


		public override void Init()
		{
			fondo = Raylib.LoadTexture("Res/Img/Backgrounds/Fondo Menú Principal.jpg");
			fondo.Width = Raylib.GetScreenWidth();
			fondo.Height = Raylib.GetScreenHeight();
		}
		public override void Update()
		{
			// Input.
			if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.KpEnter))
			{
				SceneManager.LoadScene(new Gameplay());
			}

			if (Raylib.IsKeyPressed(KeyboardKey.Escape))
			{
				GameManager.Exit();
			}

			// Todos los demás eventos (tiempos, movimiento de enemigo, colisión, etc).
		}
		public override void Draw()
		{
			Raylib.DrawTexture(fondo, 0, 0, Color.White);

			Raylib.DrawText("Presione ENTER para iniciar el juego.", 115, 270, 30, Color.RayWhite);
			Raylib.DrawText("Presione ESCAPE para salir del juego.", 105, 310, 30, Color.RayWhite);
		}
		public override void Destroy()
		{
			Raylib.UnloadTexture(fondo);
		}
	}
}
