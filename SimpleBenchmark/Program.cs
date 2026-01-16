using SimpleBenchmark;
using SimpleKVBenchmark;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddTransient<Benchmark>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
