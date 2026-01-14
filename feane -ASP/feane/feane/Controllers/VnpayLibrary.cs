
using System.Net;
using System.Security.Cryptography;
using System.Text;

public class VnpayLibrary
{
    private SortedList<string, string> requestData = new();

    public void AddRequestData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
            requestData.Add(key, value);
    }

    public string CreateRequestUrl(string baseUrl, string hashSecret)
    {
        var data = requestData
            .Select(kv => $"{kv.Key}={WebUtility.UrlEncode(kv.Value)}");

        string query = string.Join("&", data);
        string signData = string.Join("&",
            requestData.Select(kv => $"{kv.Key}={kv.Value}"));

        string secureHash = HmacSHA512(hashSecret, signData);

        return $"{baseUrl}?{query}&vnp_SecureHash={secureHash}";
    }

    public static string HmacSHA512(string key, string data)
    {
        var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }
}
