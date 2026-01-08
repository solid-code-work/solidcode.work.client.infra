using System;
namespace solidcode.work.client.infra.Contracts;
public interface IApiAwareForm
{
    string ApiEndpoint { get; }
}
