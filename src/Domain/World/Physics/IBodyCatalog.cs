namespace WorldsAdrift.Domain.World.Physics;

public interface IBodyCatalog
{
    BodyModel Get(string name);
}
