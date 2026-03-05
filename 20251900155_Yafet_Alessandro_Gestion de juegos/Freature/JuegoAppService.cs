
using _20251900155_Yafet_Alessandro_Gestion_de_juegos.Models;

namespace _20251900155_Yafet_Alessandro_Gestion_de_juegos.Freature
{
    public class JuegoAppService
    {
        
        private List<Juego> Juegos = new List<Juego>();
        private JuegoValidator domain;

        public JuegoAppService()
        {
            domain = new JuegoValidator();

            Juego juego1 = new Juego()
            {
                Id = 1,
                TituloJuego = "God of War Ragnarok",
                Genero = "Accion-Aventura",
                Precio = 60,
                Develop = "Santa Monica Studio"
            };
            Juegos.Add(juego1);

            Juego juego2 = new Juego()
            {
                Id = 2,
                TituloJuego = "Elden Ring",
                Genero = "Fantasia-Accion",
                Precio = 70,
                Develop = "FromSoftware"
            };
            Juegos.Add(juego2);

            Juego juego3 = new Juego()
            {
                Id = 3,
                TituloJuego = "Resident Evil 7",
                Genero = "Terror",
                Precio = 40,
                Develop = "Capcom"
            };
            Juegos.Add(juego3);
        }

        // Listar juegos
        public List<Juego> ObtenerJuegos()
        {
            return Juegos;
        }

        // Obtener juego por Id
        public Juego ObtenerJuegoId(int id)
        {
            return Juegos.FirstOrDefault(x => x.Id == id);
        }

        // Guardar juego con validación
        public bool GuardarJuegoConValidacion(Juego juego)
        {
            if (!domain.GuardarJuego(juego))
                return false;

            // Generar Id automático
            juego.Id = Juegos.Any() ? Juegos.Max(x => x.Id) + 1 : 1;

            Juegos.Add(juego);

            return true;
        }

        // Actualizar juego
        public void ActualizarJuego(Juego juego)
        {
            Juego? juegoExistente =
                Juegos.FirstOrDefault(x => x.Id == juego.Id);

            if (juegoExistente == null)
                return;

            juegoExistente.TituloJuego = juego.TituloJuego;
            juegoExistente.Genero = juego.Genero;
            juegoExistente.Precio = juego.Precio;
            juegoExistente.Develop = juego.Develop;
        }

        // Eliminar juego
        public void EliminarJuego(int id)
        {
            Juegos.RemoveAll(x => x.Id == id);
        }

    }
}
