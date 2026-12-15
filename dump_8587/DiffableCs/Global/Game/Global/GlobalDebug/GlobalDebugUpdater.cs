namespace Game.Global.GlobalDebug;

public class GlobalDebugUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public GlobalDebugUpdater <>4__this; //Field offset: 0x10
		public IUpdater updater; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <AddMainUpdater>b__0() { }

	}

	private static GlobalDebugUpdater _instance; //Field offset: 0x0
	private readonly List<IUpdater> _mainUpdaters; //Field offset: 0x10

	public static GlobalDebugUpdater Instance
	{
		 get { } //Length: 231
	}

	private GlobalDebugUpdater() { }

	[Conditional("DEVELOP")]
	public void AddMainUpdater(IUpdater updater, IRegisterDisposable registerDisposable = null) { }

	[Conditional("DEVELOP")]
	public void Clear() { }

	public static GlobalDebugUpdater get_Instance() { }

	[Conditional("DEVELOP")]
	public void MainUpdate() { }

}

