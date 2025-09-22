using System;

namespace Solucion_juego_final
{
	static class SceneManager
	{
		static Scene actualScene = null;


		static public void LoadScene(Scene newScene)
		{
			// Verifica si la escena anterior existe.
			if (actualScene != null)
			{
				actualScene.Destroy();
			}

			newScene.Init(); // Inicializa la nueva escena.

			actualScene = newScene; // La guarda como referencia (como nueva escena actual).
		}
		static public Scene GetActualScene()
		{
			return actualScene;
		}
	}
}
