// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using BenchmarkSample;

Console.WriteLine("Hello, World!");
var benchMark = BenchmarkRunner.Run<TestBenchmark>();