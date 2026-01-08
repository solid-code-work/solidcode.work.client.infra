using solidcode.work.client.infra.Contracts;

namespace solidcode.work.client.infra.Extensions;

public static class ApiResultExtensions
{
    public static bool IsUnauthorized(this ApiResult result)
        => result.StatusCode == 401;

    public static bool IsNotFound(this ApiResult result)
        => result.StatusCode == 404;
}
