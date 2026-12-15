namespace Core.Updater;

public class CompositeUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public CompositeUpdater(List<IUpdater> updaters) { }

	public override void Update() { }

}

