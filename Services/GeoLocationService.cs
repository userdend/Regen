namespace Regen.Services;

using System.Text.Json;

public class GeoLocationService(HttpClient httpClient,
    IConfiguration configuration)
{
    private readonly string? token =
        configuration["IpInfo:Token"];

    public async Task<string?> GetCountryCodeAsync(string ip)
    {
        var response = await httpClient.GetAsync(
            $"https://ipinfo.io/{ip}/json?token={token}"
        );

        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<IpInfoResponse>();

        return data?.Country;
    }

    private class IpInfoResponse
    {
        public string? Country { get; set; }
    }
}