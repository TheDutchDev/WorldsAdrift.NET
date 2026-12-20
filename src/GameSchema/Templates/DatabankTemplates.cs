using Bossa.Travellers.Scanning;
using Improbable.Collections;
using WorldsAdrift.Domain.World;
using GameEntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class DatabankTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog) =>
        catalog.Add((DatabankEntity databank) => new ScannableRuinState.Data(new Option<GameEntityId>(databank.Island.Id.ToGame())));
}
