using System.Threading.Tasks;
using AtArayanKelebeklerTools.Network.Events;

namespace AtArayanKelebeklerTools.Network.Handler;

public class TestHandler
{
    public TestHandler()
    {
    }

    public async Task OnActionAsync(TestEvent testEvent)
    {
        await Task.CompletedTask;
    }
}