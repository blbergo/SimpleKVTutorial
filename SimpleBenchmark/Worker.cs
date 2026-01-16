using SimpleKVBenchmark;
using System.Diagnostics;

namespace SimpleBenchmark
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly Benchmark _benchmark;
        private readonly Stopwatch _stopwatch = new();

        public Worker(ILogger<Worker> logger, Benchmark benchmark)
        {
            _logger = logger;
            _benchmark = benchmark;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            await Task.Delay(5000, stoppingToken);

            await BenchmarkParallelGetAsync(1_000_000);
            await BenchmarkSerialSetAsync(1000);
            await BenchmarkParallelSetAsync(1_000_000);
        }

        private async Task BenchmarkSerialGetAsync(int iterationCount)
        {
            _logger.LogInformation("Starting Serial Benchmark...");

            _stopwatch.Restart(); // Start OUTSIDE the loop

            for (int i = 0; i < iterationCount; i++)
            {
                await _benchmark.BenchmarkGetAsync();
            }

            _stopwatch.Stop(); 

            LogResults("Serial", iterationCount, _stopwatch.ElapsedMilliseconds);
        }

        private async Task BenchmarkParallelGetAsync(int iterationCount)
        {
            _logger.LogInformation("Starting Parallel Benchmark...");

            var taskCollection = new List<Task>(iterationCount);

            _stopwatch.Restart();

           
            for (int i = 0; i < iterationCount; i++)
            {
                taskCollection.Add(_benchmark.BenchmarkGetAsync());
            }

            await Task.WhenAll(taskCollection);

            _stopwatch.Stop();

            LogResults("Parallel", iterationCount, _stopwatch.ElapsedMilliseconds);
        }

        private void LogResults(string type, int count, long elapsedMs)
        {
            // Protect against divide by zero if it is too fast
            double safeElapsed = elapsedMs == 0 ? 0.001 : elapsedMs;

            _logger.LogInformation("{type} {count} completed in {elapsed} ms", type, count, elapsedMs);

            double avgLatency = safeElapsed / count;
            _logger.LogInformation("{avgLatency:F4} ms average response time", avgLatency);

            double throughput = count / safeElapsed * 1000;
            _logger.LogInformation("{throughput:F0} ops/sec throughput", throughput);
        }

        private async Task BenchmarkSerialSetAsync(int iterationCount)
        {
            _logger.LogInformation("Starting Serial Set Benchmark...");
            _stopwatch.Restart(); // Start OUTSIDE the loop
            for (int i = 0; i < iterationCount; i++)
            {
                await _benchmark.BenchmarchSetAsync();
            }
            _stopwatch.Stop();
            LogResults("Serial Set", iterationCount, _stopwatch.ElapsedMilliseconds);
        }

        private async Task BenchmarkParallelSetAsync(int iterationCount)
        {
            _logger.LogInformation("Starting Parallel Set Benchmark...");
            var taskCollection = new List<Task>(iterationCount);
            _stopwatch.Restart();
            for (int i = 0; i < iterationCount; i++)
            {
                taskCollection.Add(_benchmark.BenchmarchSetAsync());
            }
            await Task.WhenAll(taskCollection);
            _stopwatch.Stop();
            LogResults("Parallel Set", iterationCount, _stopwatch.ElapsedMilliseconds);
        }
    }
}