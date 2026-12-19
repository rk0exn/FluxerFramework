using FluxerFramework.Net.Rest;

namespace FluxerFramework.Net.Providers.UnstableUdpSocket
{
    public static class UnstableRestClientProvider
    {
        public static readonly RestClientProvider Instance = baseUrl => new UnstableRestClient(baseUrl);
    }
}
