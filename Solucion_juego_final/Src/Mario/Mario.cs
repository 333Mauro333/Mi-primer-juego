using Raylib_cs;

namespace Solucion_juego_final
{
	internal class Mario : Entity
	{
		Texture2D sprite;
		CajaDeColision cajaDeColision;

		float velocidad;


		public Mario(float x, float y, float velocidad) : base(x, y)
		{
			sprite = Raylib.LoadTexture("Res/Img/Sprites/Mario.png");
			sprite.Width = 48;
			sprite.Height = 64;

			cajaDeColision = new CajaDeColision(x, y, 48, 32);

			this.velocidad = velocidad;
		}


		public CajaDeColision GetCajaDeColision()
		{
			return cajaDeColision;
		}

		public void Update()
		{
			if (Raylib.IsKeyDown(KeyboardKey.Right))
			{
				posicion.X += velocidad * Raylib.GetFrameTime();
			}

			if (Raylib.IsKeyDown(KeyboardKey.Left))
			{
				posicion.X -= velocidad * Raylib.GetFrameTime();
			}

			if (Raylib.IsKeyDown(KeyboardKey.Up))
			{
				posicion.Y -= velocidad * Raylib.GetFrameTime();
			}

			if (Raylib.IsKeyDown(KeyboardKey.Down))
			{
				posicion.Y += velocidad * Raylib.GetFrameTime();
			}

			cajaDeColision.SetPosicion((int)posicion.X, (int)posicion.Y + 32);
		}
		public void Draw()
		{
			Raylib.DrawTexture(sprite, (int)posicion.X, (int)posicion.Y, Color.White);

			cajaDeColision.Draw();
		}
		public void Destroy()
		{
			Raylib.UnloadTexture(sprite);
		}
	}
}
