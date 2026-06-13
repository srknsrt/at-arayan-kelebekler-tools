using System.Threading.Tasks;
using AtArayanKelebeklerTools.Network.Events;

namespace AtArayanKelebeklerTools.Network.Handler;

public class TestHandler2
{
    public TestHandler2()
    {
    }

    public async Task OnActionAsync(TestEvent2 value)
    {
        await Task.CompletedTask;
    }
}