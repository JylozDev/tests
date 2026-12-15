namespace Game.Battle.Entities.DeferredOpen;

public class DeferredOpenModel
{
	private DeferredOpenEntity _entityToOpen; //Field offset: 0x10

	public DeferredOpenModel() { }

	public void Clear() { }

	public void Set(DeferredOpenEntity entity) { }

	public bool TryGetContainerToOpen(out DeferredOpenEntity container) { }

}

