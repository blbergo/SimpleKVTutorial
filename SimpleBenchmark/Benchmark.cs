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

        public async Task BenchmarkGetAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/get?key=hello");
        }

        public async Task BenchmarchSetAsync()
        {
            var content = new StringContent("{\"key\":\"hello\",\"value\":\"world\"}", Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/set", content);
        }
    }
}
