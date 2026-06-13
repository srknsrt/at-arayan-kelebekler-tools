using AtArayanKelebeklerTools.Models.NetworkModel;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Network.Manager;

public interface ILootController
{
    public Task AddLootedItemAsync(Loot loot);
    public Task AddLootAsync(Loot loot);
}