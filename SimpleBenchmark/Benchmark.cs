using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SimpleKVBenchmark
{
    public class Benchmark
    {
        private readonly HttpClient _httpClient = new();
        private readonly IConfiguration _config;
        private readonly string _baseUrl;

        public Benchmark(IConfiguration config)
        {
            _config = config;
            _baseUrl = _config.GetValue<string>("BaseUrl") ?? "http://localhost:5010";
        }

        public async Task BenchmarkGetAsync(string key = "hello")
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/get?key={key}");
        }

        public async Task BenchmarchSetAsync(string key = "hello", string value = "world")
        {
            var content = new StringContent($"{{\"key\":{key},\"value\":{value}}}", Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/set", content);
        }
    }
}
