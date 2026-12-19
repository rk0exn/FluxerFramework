using Fluxer.Net.Rest;

namespace Fluxer.Net.Providers.UnstableUdpSocket
{
    public static class UnstableRestClientProvider
    {
        public static readonly RestClientProvider Instance = baseUrl => new UnstableRestClient(baseUrl);
    }
}
