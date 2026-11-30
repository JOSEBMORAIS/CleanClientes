using Clientes.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clientes.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task<IReadOnlyList<Cliente>> ListarTodosAsync(
            CancellationToken cancellationToken);

        Task<Cliente?> ObterPorIdAsync(
            Guid id,
            CancellationToken cancellationToken);
    }


}

