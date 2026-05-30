
using Secury.Cardif.Api.Domain.Common;
using Secury.Cardif.Api.DTO;

namespace Secury.Cardif.Api.Repositories
{
    public interface IClienteRepository
    {
        Task<ClienteDto> ObtenerCliente(int clienteId);
        Task<DashboardDto> ObtenerDashboard();
        Task<Result> TransferirDinero(int origen, int destino, decimal monto);
    }
}