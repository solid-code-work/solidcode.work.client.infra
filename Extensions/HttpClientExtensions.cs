using System.Net.Http.Json;
using solidcode.work.client.infra.Contracts;

namespace solidcode.work.client.infra.Extensions;

public static class HttpClientExtensions
{
    public static async Task<ApiResult<T>> GetApiAsync<T>(
        this HttpClient client,
        string url,
        CancellationToken ct = default)
    {
        try
        {
            using var response = await client.GetAsync(url, ct);

            var result = await response.Content
                .ReadFromJsonAsync<ApiResult<T>>(cancellationToken: ct);

            if (result is not null)
                return result;

            return new ApiResult<T>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                Message = "Empty response from server"
            };
        }
        catch (Exception ex)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                StatusCode = -1,
                Message = ex.Message
            };
        }
    }
}
