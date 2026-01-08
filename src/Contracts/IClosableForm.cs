using System;
using System.Threading.Tasks;


namespace solidcode.work.client.infra.Contracts;

public interface IClosableForm
{
    Task<bool> CanCloseAsync();
}
