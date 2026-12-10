using WebApiClient;
using WebApiClient.Attributes;

namespace Bleatingsheep.NewHydrant.啥玩意儿啊.Exchange
{
    [HttpHost("https://api.exchangerate-api.com/v4/")]
    public interface IExchangeRate : IHttpApi
    {
        [HttpGet("latest/{base}")]
        [Cache(20 * 60_000)]
        [Timeout(10_000)]
        ITask<ExchangeResponse> GetExchangeRates(string @base);

        /// <summary>
        /// 备用数据源，同样返回 base 和 rates（不含 base 自身），只包含欧洲央行公布的约 30 种货币。
        /// </summary>
        [HttpGet("https://allratestoday.com/api/compat/frankfurter/latest?base={base}")]
        [Cache(20 * 60_000)]
        [Timeout(10_000)]
        ITask<ExchangeResponse> GetExchangeRatesFromBackup(string @base);
    }
}
