using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreadingTaskDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task<int> task = Task.Run(() =>
            {
                Task.Delay(500).Wait();
                return 42;
            });
            int res = task.Result;
            Console.WriteLine(res);
        }
    }
}
