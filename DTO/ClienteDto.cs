namespace Secury.Cardif.Api.DTO
{
    public class ClienteDto
    {
        public int ClienteId { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string Email { get; set; }

        public decimal Saldo { get; set; }

        public string Estado { get; set; }
    }
}
