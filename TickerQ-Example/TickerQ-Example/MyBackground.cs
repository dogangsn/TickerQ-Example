using TickerQ.Utilities.Base;
using TickerQ.Utilities.Interfaces;

namespace TickerQ_Example
{
    public sealed class MyBackground : ITickerFunction
    {
        public async Task ExecuteAsync(TickerFunctionContext context, CancellationToken cancellationToken = default)
        {
            Console.WriteLine("I am doing work 1");
            await Task.CompletedTask;
        }

        [TickerFunction("MyWork1")]
        public async Task MyWork1()
        {
            Console.WriteLine("I am doing work 1");
            await Task.CompletedTask;
        }
    }
}
