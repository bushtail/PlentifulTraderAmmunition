using JetBrains.Annotations;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Servers;

namespace PlentifulTraderAmmunition;

[Injectable(TypePriority = OnLoadOrder.PostSptModLoader + 1), UsedImplicitly]
public class PlentifulTraderAmmunition(DatabaseServer databaseServer) : IOnLoad
{
    private readonly MongoId _ammoParent = new("5485a8684bdc2da71d8b4567");
    
    public Task OnLoad()
    {
        var traders = databaseServer.GetTables().Traders;
        var items = databaseServer.GetTables().Templates.Items;
        foreach (var assortItem in traders.SelectMany(trader => trader.Value.Assort.Items))
        {
            if (!items.TryGetValue(assortItem.Template, out var item)) continue;
            if (item.Parent != _ammoParent) continue;
            if (assortItem.Upd == null) continue;
            if (assortItem.ParentId != "hideout") continue;
            assortItem.Upd.UnlimitedCount = true;
            assortItem.Upd.StackObjectsCount = 1;
            assortItem.Upd.BuyRestrictionMax *= 10;
        }
        return Task.CompletedTask;
    }
}