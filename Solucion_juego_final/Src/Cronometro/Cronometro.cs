using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion_juego_final
{
	internal class Cronometro
	{
		bool elTiempoEstaCorriendo;
		float cronometro;


		public Cronometro()
		{
			elTiempoEstaCorriendo = false;
			cronometro = 0.0f;
		}


		public void Update()
		{
			if (elTiempoEstaCorriendo)
			{
				cronometro += Raylib.GetFrameTime();
			}
		}
		public void Draw(int x, int y, int tamanio, Color color)
		{
			Raylib.DrawText($"Tiempo: {cronometro:0.0}", x, y, tamanio, color);
		}

		public void IniciarCuenta()
		{
			elTiempoEstaCorriendo = true;
		}
	}
}
