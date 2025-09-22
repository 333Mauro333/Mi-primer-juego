using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion_juego_final
{
	internal class CollisionManager
	{
		public static bool EstanColisionando(CajaDeColision caja1, CajaDeColision caja2)
		{
			bool colisionan = false;

			if (caja1.GetPosicion().X + caja1.GetTamanio().X >= caja2.GetPosicion().X &&
				caja1.GetPosicion().X <= caja2.GetPosicion().X + caja2.GetTamanio().X &&
				caja1.GetPosicion().Y + caja1.GetTamanio().Y >= caja2.GetPosicion().Y &&
				caja1.GetPosicion().Y <= caja2.GetPosicion().Y + caja2.GetTamanio().Y)
			{
				colisionan = true;
			}

			return colisionan;
		}
	}
}
