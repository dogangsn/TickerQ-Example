using TickerQ.Utilities.Base;

namespace TickerQ_Example
{
    public sealed class MyBackground
    {
        [TickerFunction("MyWork1")]
        public async Task MyWork1()
        {
            Console.WriteLine("I am doing work 1");
            await Task.CompletedTask;
        }
    }
}
