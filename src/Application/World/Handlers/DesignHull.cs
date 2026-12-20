using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets players choose and draw hulls on a shipyard.</summary>
public sealed class DesignHull(
    WorldSessions sessions,
    WorldStage stage,
    GameWorld world,
    IShipyardProtocol protocol,
    ICraftingProtocol crafting,
    InventoryKeeper keeper,
    IHullDesignRepository designs)
    : PlayerRequestHandler(PlayerComponents.HullRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        foreach (HullRequest request in protocol.Read(update))
        {
            if (world.Find(request.Shipyard) is ShipyardEntity shipyard)
            {
                CarryOut(request, shipyard, session);
            }
        }

        foreach (HullRenaming renaming in protocol.ReadRenamings(update))
        {
            bool isRenamed = player.HullDesigns.Rename(renaming.Slot, renaming.Name);
            Store(player);
            stage.Update(player, protocol.Answer(renaming, isRenamed));
        }
    }

    /// <summary>The answer comes last, because the client looks at the shipyard when it gets it.</summary>
    private void CarryOut(HullRequest request, ShipyardEntity shipyard, PlayerSession session)
    {
        PlayerEntity player = session.Player;
        Hull[] before = [.. player.HullDesigns.Slots.Select(design => design.Hull)];
        bool isDone = request.Change(player, shipyard);

        if (!before.SequenceEqual(player.HullDesigns.Slots.Select(design => design.Hull)))
        {
            Store(player);
        }

        if (shipyard.Workbench is { } workbench)
        {
            stage.Update(shipyard, crafting.Describe(workbench));
            keeper.Commit(session);
        }

        stage.Update(shipyard, protocol.Describe(shipyard));
        stage.Update(player, protocol.DescribeEditing(player, shipyard));
        stage.Update(shipyard, protocol.Answer(player, request, isDone));
    }

    private void Store(PlayerEntity player)
    {
        designs.Save(player.Character.Uid, player.HullDesigns);
        stage.Update(player, protocol.DescribeDesigns(player));
    }
}
