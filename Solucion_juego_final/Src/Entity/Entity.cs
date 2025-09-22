using System;
using System.Numerics;

namespace Solucion_juego_final
{
	internal class Entity
	{
		protected Vector2 posicion;


		public Entity(float x, float y)
		{
			posicion = new Vector2(x, y);
		}


		public Vector2 GetPosicion()
		{
			return posicion;
		}

		public void SetPosicion(Vector2 posicion)
		{
			this.posicion = posicion;
		}
		public void SetPosicion(int x, int y)
		{
			posicion.X = x;
			posicion.Y = y;
		}
	}
}
