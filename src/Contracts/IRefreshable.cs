using System;
using System.Threading.Tasks;

namespace solidcode.work.client.infra.Contracts;

public interface IRefreshable
{
    Task RefreshAsync();
}
