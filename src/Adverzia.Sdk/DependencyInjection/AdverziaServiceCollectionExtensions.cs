#if NET8_0_OR_GREATER
using System;
using Microsoft.Extensions.DependencyInjection;

namespace Adverzia.Sdk.DependencyInjection
{
    public static class AdverziaServiceCollectionExtensions
    {
        /// <summary>
        /// Registers <see cref="AdverziaClient"/> backed by IHttpClientFactory.
        /// Returns the <see cref="IHttpClientBuilder"/> so resilience handlers
        /// (retry, circuit breaker) can be chained.
        /// </summary>
        public static IHttpClientBuilder AddAdverzia(this IServiceCollection services, Action<AdverziaClientOptions> configure)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configure == null) throw new ArgumentNullException(nameof(configure));

            var options = new AdverziaClientOptions();
            configure(options);

            return services.AddHttpClient<AdverziaClient>(client => client.Timeout = options.Timeout)
                .AddTypedClient((httpClient, _) => new AdverziaClient(httpClient, options));
        }
    }
}
#endif
