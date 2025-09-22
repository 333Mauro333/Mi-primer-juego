using Raylib_cs;

namespace Solucion_juego_final
{
	internal class Tortuga : Entity
	{
		Texture2D sprite;
		CajaDeColision cajaDeColision;

		float velocidad;


		public Tortuga(float x, float y, float velocidad) : base(x, y)
		{
			sprite = Raylib.LoadTexture("Res/Img/Sprites/Tortuga.png");
			sprite.Width = 50;
			sprite.Height = 55;

			cajaDeColision = new CajaDeColision(x, y, 50, 55);

			this.velocidad = velocidad;
		}


		public CajaDeColision GetCajaDeColision()
		{
			return cajaDeColision;
		}

		public void Update()
		{
			posicion.X -= velocidad * Raylib.GetFrameTime();

			cajaDeColision.SetPosicion((int)posicion.X, (int)posicion.Y);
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
