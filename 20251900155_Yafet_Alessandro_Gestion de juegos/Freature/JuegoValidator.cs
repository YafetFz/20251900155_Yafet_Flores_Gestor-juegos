using _20251900155_Yafet_Alessandro_Gestion_de_juegos.Models;

namespace _20251900155_Yafet_Alessandro_Gestion_de_juegos.Freature
{
    public class JuegoValidator
    {
        public bool GuardarJuego(Juego juego)
        {
            // El título no puede estar vacío
            if (string.IsNullOrWhiteSpace(juego.TituloJuego))
            {
                return false;
            }

            // El género no puede estar vacío
            if (string.IsNullOrWhiteSpace(juego.Genero))
            {
                return false;
            }

            // El desarrollador no puede estar vacío
            if (string.IsNullOrWhiteSpace(juego.Develop))
            {
                return false;
            }

            // El precio no puede ser negativo ni 0
            if (juego.Precio <= 0)
            {
                return false;
            }

            return true;
        }
    }
}
