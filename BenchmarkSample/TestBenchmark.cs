using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BenchmarkSample
{
    public class TestBenchmark
    {
        string Congratulation = "Happy New Year";
        string Year = "2026";

        [Benchmark]
        public string ConcatTwoString() => Congratulation + " " + Year ;
        [Benchmark]
        public string StringFormat() => string.Format("{0}, {1}", Congratulation, Year);
        [Benchmark]
        public string StringBuilder()
        {
            var sb = new StringBuilder();
            sb.Append(Congratulation);
            sb.Append("--");
            sb.Append(Year);   
            return sb.ToString();
        }
    }
    

}
