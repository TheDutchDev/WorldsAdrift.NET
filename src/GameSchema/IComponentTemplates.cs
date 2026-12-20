namespace WorldsAdrift.GameSchema;

/// <summary>The starting values of one group of related components.</summary>
internal interface IComponentTemplates
{
    void AddTo(ComponentTemplateCatalog catalog);
}
