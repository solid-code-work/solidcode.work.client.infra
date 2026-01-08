using solidcode.work.client.infra.Contracts;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SolidCode.Work.Client.Infra.Extensions
{
    public static class ApiResultExtensions
    {
        public static bool IsUnauthorized(this ApiResult result)
            => result.StatusCode == 401;

        public static bool IsNotFound(this ApiResult result)
            => result.StatusCode == 404;
    }
}
