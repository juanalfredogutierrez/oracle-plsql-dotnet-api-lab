using Dapper;
using Oracle.ManagedDataAccess.Client;
using Secury.Cardif.Api.Domain.Common;
using Secury.Cardif.Api.DTO;
using System.Data;
namespace Secury.Cardif.Api.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IConfiguration _configuration;

        public ClienteRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<ClienteDto> ObtenerCliente(int clienteId)
        {
            var connectionString =
                _configuration.GetConnectionString("OracleConnection");

            const string sql = @"
            SELECT
               NOMBRES,APELLIDOS, EMAIL,SALDO, ESTADO
            FROM CLIENTES
            WHERE CLIENTE_ID = :id";

            await using var connection =
                new OracleConnection(connectionString);

            var result = await connection.QueryFirstOrDefaultAsync<ClienteDto>(sql, new { id = clienteId });
            return result;
        }

        public async Task<DashboardDto> ObtenerDashboard()
        {

            var connectionString =
              _configuration.GetConnectionString("OracleConnection");

            const string sql = @"
        SELECT
            (SELECT COUNT(*) FROM CLIENTES) AS TotalClientes,

            (SELECT NVL(SUM(SALDO),0)
             FROM CUENTAS) AS SaldoTotal,

            (SELECT COUNT(*)
             FROM CUENTAS
             WHERE ESTADO = 'ACTIVO') AS TotalCuentasActivas

        FROM DUAL";

            await using var connection =
                new OracleConnection(connectionString);

            return await connection.QueryFirstAsync<DashboardDto>(sql);
        }


        public async Task<Result> TransferirDinero(
            int cuentaOrigen,
            int cuentaDestino,
            decimal monto)
        {
            var connectionString =
                _configuration.GetConnectionString("OracleConnection");

            await using var connection =
                new OracleConnection(connectionString);

            await connection.OpenAsync();

            await using var command =
                new OracleCommand("TRANSFERIR_DINERO", connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.Add(
                "p_cuenta_origen",
                OracleDbType.Int32).Value = cuentaOrigen;

            command.Parameters.Add(
                "p_cuenta_destino",
                OracleDbType.Int32).Value = cuentaDestino;

            command.Parameters.Add(
                "p_monto",
                OracleDbType.Decimal).Value = monto;

            // OUT
            command.Parameters.Add(
                "p_codigo",
                OracleDbType.Int32)
                .Direction = ParameterDirection.Output;

            // OUT
            command.Parameters.Add(
                "p_mensaje",
                OracleDbType.Varchar2,
                200)
                .Direction = ParameterDirection.Output;

            await command.ExecuteNonQueryAsync();

            var codigo =
      int.Parse(
          command.Parameters["p_codigo"]
                 .Value
                 .ToString());

            var mensaje =
                command.Parameters["p_mensaje"]
                       .Value?
                       .ToString();

            if (codigo != 0)
            {
                return Result.Failure(
                    codigo.ToString(),
                    mensaje ?? "ERROR");
            }

            return Result.Success();
        }
    }
}