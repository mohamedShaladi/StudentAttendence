using System.Net;
using System.Net.Sockets;

namespace StudentAttendence.Application.Services;

public static class NetworkUrlHelper
{
    public static IReadOnlyList<string> GetLanIpAddresses()
        => Dns.GetHostAddresses(Dns.GetHostName())
            .Where(a => a.AddressFamily == AddressFamily.InterNetwork
                && !IPAddress.IsLoopback(a)
                && !a.ToString().StartsWith("169.254."))
            .Select(a => a.ToString())
            .Distinct()
            .ToList();

    public static string ToPhoneAccessibleUrl(Uri uri, string? preferredLanIp = null)
    {
        var host = uri.Host;
        if (host is "localhost" or "127.0.0.1" or "[::1]" or "::1")
        {
            var lanIp = preferredLanIp ?? GetLanIpAddresses().FirstOrDefault();
            if (!string.IsNullOrEmpty(lanIp))
                host = lanIp;
        }

        var port = uri.IsDefaultPort ? -1 : uri.Port;
        var builder = new UriBuilder(uri.Scheme, host, port, uri.PathAndQuery);
        return builder.Uri.ToString().TrimEnd('/');
    }
}
