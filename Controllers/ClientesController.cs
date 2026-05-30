using Microsoft.AspNetCore.Mvc;
using Secury.Cardif.Api.Repositories;

namespace Secury.Cardif.Api.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteRepository _repository;

        public ClientesController(IClienteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var cliente =
                await _repository.ObtenerCliente(id);

            if (cliente is null)
                return NotFound();

            return Ok(cliente);
        }


        [HttpGet("/Dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var cliente =
                await _repository.ObtenerDashboard();

            if (cliente is null)
                return NotFound();

            return Ok(cliente);
        }



        [HttpPost("transferir")]
        public async Task<IActionResult> Transferir(
            int origen,
            int destino,
            decimal monto)
        {
            var result =
                await _repository.TransferirDinero(
                    origen,
                    destino,
                    monto);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }

            return Ok(new
            {
                Message = "Transferencia realizada correctamente"
            });
        }
    }
}
