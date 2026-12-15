namespace Core.Updater;

[Extension]
public static class CompositeUpdaterExtension
{

	[Extension]
	public static void Update(List<IDisposableUpdater> updaters) { }

	[Extension]
	public static void Update(List<IUpdater> updaters) { }

	[Extension]
	public static void Update(IDisposableUpdater[] updaters) { }

	[Extension]
	public static void Update(IUpdater[] updaters) { }

}

