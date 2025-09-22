using Raylib_cs;

namespace Solucion_juego_final
{
	internal class Gameplay : Scene
	{
		Mario mario;
		Tortuga enemigo;

		Texture2D fondo;

		Cronometro cronometro;
		Temporizador cuentaRegresiva;

		bool estaEnPausa;




		public Gameplay()
		{
			cronometro = new Cronometro();
			cuentaRegresiva = new Temporizador(15.0f);

			estaEnPausa = false;
		}


		public override void Init()
		{
			mario = new Mario(50.0f, 400.0f, 200.0f);
			enemigo = new Tortuga(700.0f, 420.0f, 50.0f);

			fondo = Raylib.LoadTexture("Res/Img/Backgrounds/Fondo Espacial.jpg");
			fondo.Width = Raylib.GetScreenWidth();
			fondo.Height = Raylib.GetScreenHeight();
		}
		public override void Update()
		{
			if (Raylib.IsKeyPressed(KeyboardKey.P))
			{
				estaEnPausa = !estaEnPausa;
			}

			if (!estaEnPausa)
			{
				// Input para el cronómetro.
				if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.KpEnter))
				{
					cronometro.IniciarCuenta();
				}

				// Input para la cuenta regresiva.
				if (Raylib.IsKeyPressed(KeyboardKey.LeftShift))
				{
					if (!cuentaRegresiva.GetElTiempoEstaCorriendo())
					{
						cuentaRegresiva.IniciarCuenta();
					}
					else
					{
						cuentaRegresiva.PausarCuenta();
					}
				}

				// Input para agregar tiempo a la cuenta regresiva.
				if (Raylib.IsKeyPressed(KeyboardKey.LeftControl))
				{
					cuentaRegresiva.AniadirTiempo(3.0f);
				}




				// Todo lo demás.
				mario.Update();
				enemigo.Update();

				cronometro.Update();
				cuentaRegresiva.Update();

				if (cuentaRegresiva.SeTerminoElTiempo())
				{
					SceneManager.LoadScene(new MainMenu());
				}
			}
			else
			{
				if (Raylib.IsKeyPressed(KeyboardKey.Escape))
				{
					SceneManager.LoadScene(new MainMenu());
				}
			}
		}
		public override void Draw()
		{
			Raylib.DrawTexture(fondo, 0, 0, Color.White);

			mario.Draw();
			enemigo.Draw();

			if (CollisionManager.EstanColisionando(mario.GetCajaDeColision(), enemigo.GetCajaDeColision()))
			{
				Raylib.DrawText("Mario y la tortuga están colisionando.", 150, 200, 30, Color.RayWhite);
			}

			cronometro.Draw(250, 20, 50, Color.White);
			cuentaRegresiva.Draw(150, 80, 40, Color.White);

			if (estaEnPausa)
			{
				string mensaje = "PAUSA. Presione \"P\" para continuar. Presione ESCAPE para volver al menú.";
				Raylib.DrawText(mensaje, 8, 275, 20, Color.White);
			}
		}
		public override void Destroy()
		{
			mario.Destroy();
			enemigo.Destroy();
		}
	}
}
