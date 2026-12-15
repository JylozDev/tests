namespace Core.Updater;

[Extension]
public static class StoppedUpdaterExtension
{

	[Extension]
	public static void Stop(List<IStoppedUpdater> updaters) { }

	[Extension]
	public static void Stop(IStoppedUpdater[] updaters) { }

	[Extension]
	public static void Update(List<IStoppedUpdater> updaters) { }

	[Extension]
	public static void Update(IStoppedUpdater[] updaters) { }

}

