using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion_juego_final
{
	internal class Temporizador
	{
		bool elTiempoEstaCorriendo;
		float cuenta;


		public Temporizador(float tiempo)
		{
			elTiempoEstaCorriendo = false;
			cuenta = tiempo;
		}


		public void Update()
		{
			if (elTiempoEstaCorriendo)
			{
				cuenta -= Raylib.GetFrameTime();
			}
		}
		public void Draw(int x, int y, int tamanio, Color color)
		{
			Raylib.DrawText($"Cuenta regresiva: {cuenta:0.0}", x, y, tamanio, color);
		}

		public bool GetElTiempoEstaCorriendo()
		{
			return elTiempoEstaCorriendo;
		}
		public bool SeTerminoElTiempo()
		{
			bool llego = false;

			if (cuenta <= 0.0f)
			{
				llego = true;
			}

			return llego;
		}

		public void IniciarCuenta()
		{
			elTiempoEstaCorriendo = true;
		}
		public void PausarCuenta()
		{
			elTiempoEstaCorriendo = false;
		}
		public void AniadirTiempo(float tiempoAniadido)
		{
			cuenta += tiempoAniadido;
		}
	}
}
