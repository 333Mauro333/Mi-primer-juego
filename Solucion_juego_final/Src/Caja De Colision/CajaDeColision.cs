using Raylib_cs;
using System;
using System.Numerics;

namespace Solucion_juego_final
{
	internal class CajaDeColision : Entity
	{
		Vector2 tamanio;
		Color colorDeLaCaja;


		public CajaDeColision(float x, float y, float w, float h) : base(x, y)
		{
			tamanio = new Vector2(w, h); // Width - Height.
			colorDeLaCaja = new Color(255, 0, 0, 128);
		}


		public Vector2 GetTamanio()
		{
			return tamanio;
		}

		public void SetTamanio(Vector2 tamanio)
		{
			this.tamanio = tamanio;
		}
		public void SetTamanio(float x, float y)
		{
			tamanio.X = x;
			tamanio.Y = y;
		}

		public void Draw()
		{
			Raylib.DrawRectangle((int)posicion.X, (int)posicion.Y, (int)tamanio.X, (int)tamanio.Y, colorDeLaCaja);
		}
	}
}
