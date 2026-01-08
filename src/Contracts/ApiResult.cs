using System;
namespace solidcode.work.client.infra.Contracts;

public class ApiResult
{
    public bool IsSuccess { get; init; }
    public int StatusCode { get; init; }
    public string? Message { get; init; }
}

public class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }
}
