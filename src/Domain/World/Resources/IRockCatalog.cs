namespace WorldsAdrift.Domain.World.Resources;

public interface IRockCatalog
{
    RockShape Get(string variant);
}
