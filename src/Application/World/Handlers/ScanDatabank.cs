using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ScanDatabank(WorldStage stage, IScannerProtocol protocol, IKnowledgeRepository repository, WorldOptions options)
    : IEventHandler<EntityScanned>
{
    public void Handle(EntityScanned @event)
    {
        if (@event.Target is DatabankEntity databank)
        {
            PlayerEntity player = @event.Session.Player;
            stage.Update(player, protocol.Describe(player, Learn(player, databank)));
        }
    }

    private ScanReport Learn(PlayerEntity player, DatabankEntity databank)
    {
        int knowledge = databank.Island.Island.KnowledgePerDatabank * options.KnowledgeMultiplier;
        if (!player.Knowledge.Learn(databank.Databank, knowledge))
        {
            return new ScanReport(databank.Describe(), ScanOutcome.AlreadyKnown);
        }

        repository.Save(player.Character.Uid, player.Knowledge);
        return new ScanReport(databank.Describe(), ScanOutcome.Learned, knowledge);
    }
}
