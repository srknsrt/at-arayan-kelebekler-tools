using System.Threading.Tasks;
using AtArayanKelebeklerTools.Enumerations;
using AtArayanKelebeklerTools.Network.Events;

namespace AtArayanKelebeklerTools.Network.Handler;

public class TestHandler3
{
    public TestHandler3()
    {
    }

    public async Task OnActionAsync(TestEvent3 value)
    {
        await Task.CompletedTask;
    }
}