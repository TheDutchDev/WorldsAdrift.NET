using System.Runtime.CompilerServices;
using Bossa.Travellers.Player;
using Improbable.Worker;
using Improbable.Worker.Internal;

namespace WorldsAdrift.GameSchema;

/// <summary>
/// The game's component registry. It only finds components in assemblies that are already loaded when it is first used,
/// so every lookup goes through this class, which loads the schema first.
/// </summary>
internal static class GameComponents
{
    static GameComponents() => RuntimeHelpers.RunClassConstructor(typeof(PlayerName).TypeHandle);

    public static uint IdOf<TComponent>() where TComponent : IComponentMetaclass => ComponentDatabase.MetaclassToId<TComponent>();

    public static IComponentMetaclass? Find(uint component) => ComponentDatabase.IdToMetaclass(component);
}
