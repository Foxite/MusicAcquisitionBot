using System.Text;
using Microsoft.Extensions.Options;

namespace MusicAcquisitionBot;

public interface ISubsonicApiClient {
	Task ScanMediaLibrary(bool fullScan = false);
}

public class TestSubsonicClient : ISubsonicApiClient {
	public Task ScanMediaLibrary(bool fullScan = false) {
		Console.WriteLine("Not sending Scan request");
		return Task.CompletedTask;
	}
}

public class SubsonicApiClient : ISubsonicApiClient {
	private readonly IOptions<Options> _options;
	private readonly HttpClient _httpClient;
	
	public SubsonicApiClient(IOptions<Options> options, HttpClient httpClient) {
		_options = options;
		_httpClient = httpClient;
	}

	private async Task Request(string endpoint, IReadOnlyDictionary<string, string>? parameters = null) {
		var queryParameters = new Dictionary<string, string>() {
			{ "u", _options.Value.Username },
			{ "p", _options.Value.Password }, // "token" is the md5 hash of the salted password, which is nonsense, also i couldnt get it to work and it's optional.
			{ "f", "json" },
			{ "v", "1.8.0" },
			{ "c", Options.Client },
		};

		if (parameters != null) {
			foreach ((string key, string value) in parameters) {
				if (!queryParameters.TryAdd(key, value)) {
					throw new ArgumentException($"Attempt to overwrite fixed parameter {key} with value {value}");
				}
			}
		}
		
		var uri = new Uri($"{_options.Value.ApiServer}/rest/{endpoint}{GetQueryString(queryParameters)}");
		var result = await _httpClient.SendAsync(new HttpRequestMessage() {
			RequestUri = uri,
			Method = HttpMethod.Get,
		});
		result.EnsureSuccessStatusCode();
	}

	private static string GetQueryString(IDictionary<string, string> parameters) {
		var sb = new StringBuilder();
		bool first = true;
		foreach ((string key, string value) in parameters) {
			if (first) {
				sb.Append('?');
				first = false;
			} else {
				sb.Append('&');
			}

			sb.Append(Uri.EscapeDataString(key));
			sb.Append('=');
			sb.Append(Uri.EscapeDataString(value));
		}

		return sb.ToString();
	}

	public Task ScanMediaLibrary(bool fullScan = false) => Request("startScan", new Dictionary<string, string>() { 
		{ "fullScan", fullScan ? "true" : "false" },
	});
	
	public class Options {
		public const string Client = "MusicAcquisitionBot";
	
		public string ApiServer { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
	}
}
