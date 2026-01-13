using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Security.Authentication;
using Newtonsoft.Json;

public static class Logger
{
    private static readonly string logPath = "debug.log";
    public static void Log(string message)
    {
        string logMessage = $"{DateTime.Now}: {message}";
        System.Diagnostics.Debug.WriteLine(logMessage);
        File.AppendAllText(logPath, logMessage + Environment.NewLine);
    }
}

public class api
{
    public string name, ownerid, version, path, secret;

    public static api KeyAuthApp = new api(
        name: "EBSpoofer",
        ownerid: "KECOgAaqFG",
        version: "1.0",
        secret: "0074c77a810ffa81742d42e3c28cd4de80f7ed7ff20e946f33399e867509d848"
        //path: @"Your_Path_Here"
    );

    public api(string name, string ownerid, string version, string secret, string path = "")
    {
        this.name = name;
        this.ownerid = ownerid;
        this.version = version;
        this.secret = secret;
        this.path = path;
    }

    #region structures

    [Serializable]
    private class response_structure
    {
        public bool success;
        public string? message;
        public string? sessionid;
        public string? enckey;
    }

    [Serializable]
    private class redeem_structure
    {
        public bool success;
        public string? message;
    }

    #endregion

    private string sessionid = "", enckey = "";
    private bool initialized;

    public async Task init()
    {
        Logger.Log("Initializing KeyAuth...");
        var values_to_upload = new System.Collections.Specialized.NameValueCollection
        {
            ["type"] = "init",
            ["ver"] = version,
            ["name"] = name,
            ["owner_id"] = ownerid,
            ["secret"] = secret
        };
        if (!string.IsNullOrEmpty(path))
        {
            values_to_upload["path"] = path;
        }
        Logger.Log("Calling req for init...");
        var response = await req(values_to_upload);
        Logger.Log("Received response from init: " + (response ?? "null"));
        if (string.IsNullOrEmpty(response))
        {
            throw new Exception("No response from server");
        }
        response_structure response_struct = JsonConvert.DeserializeObject<response_structure>(response);
        if (response_struct == null)
        {
            throw new Exception("Failed to parse response");
        }
        if (response_struct.success)
        {
            sessionid = response_struct.sessionid ?? "";
            enckey = response_struct.enckey ?? "";
            initialized = true;
            Logger.Log("Init successful, sessionid: " + sessionid);
        }
        else
        {
            Logger.Log("Init failed: " + (response_struct.message ?? "Unknown error"));
            throw new Exception(response_struct.message ?? "Unknown error");
        }
    }

    public async Task<bool> redeem(string key)
    {
        Logger.Log("Redeeming key: " + key);
        if (!initialized) await init();
        var values_to_upload = new System.Collections.Specialized.NameValueCollection
        {
            ["type"] = "redeem",
            ["key"] = key,
            ["sessionid"] = sessionid,
            ["name"] = name,
            ["owner_id"] = ownerid
        };
        Logger.Log("Calling req for redeem...");
        var response = await req(values_to_upload);
        Logger.Log("Received response from redeem: " + (response ?? "null"));
        if (string.IsNullOrEmpty(response))
        {
            Logger.Log("No response from server for redeem");
            return false;
        }
        redeem_structure response_struct = JsonConvert.DeserializeObject<redeem_structure>(response);
        if (response_struct == null)
        {
            Logger.Log("Failed to parse redeem response");
            return false;
        }
        Logger.Log("Redeem success: " + response_struct.success);
        return response_struct.success;
    }

    private async Task<string> req(System.Collections.Specialized.NameValueCollection post_data)
    {
        Logger.Log("Starting HTTP request to KeyAuth...");
        try
        {
            using (var handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                handler.SslProtocols = SslProtocols.Tls12;
                using (HttpClient client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(10); // Timeout for requests
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Referrer = new Uri("https://keyauth.cc");
                    var dict = post_data.AllKeys.ToDictionary(k => k, k => post_data[k]);
                    var json = JsonConvert.SerializeObject(dict);
                    Logger.Log("Request JSON: " + json);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    Logger.Log("Sending POST request...");
                    var response = await client.PostAsync("https://keyauth.cc/api/1.0/", content);
                    Logger.Log("Received HTTP response status: " + response.StatusCode);
                    Logger.Log("Response headers: " + string.Join(", ", response.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}")));
                    response.EnsureSuccessStatusCode();
                    Logger.Log("Reading response content...");
                    var result = await response.Content.ReadAsStringAsync();
                    Logger.Log("Response content: " + result);
                    return result;
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Log("Request exception: " + ex.ToString());
            throw new Exception("Request failed: " + ex.Message);
        }
    }
}