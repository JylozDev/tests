namespace Game.Global.Analytics;

public class PerformanceMonitoringSceneInfo
{
	[CompilerGenerated]
	private readonly ILoadScreen <Screen>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <SceneId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Stopwatch <LoadingTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsLoaded>k__BackingField; //Field offset: 0x28

	public bool IsInBattle
	{
		 get { } //Length: 117
	}

	public bool IsLoaded
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Stopwatch LoadingTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string SceneId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ILoadScreen Screen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PerformanceMonitoringSceneInfo() { }

	public bool get_IsInBattle() { }

	[CompilerGenerated]
	public bool get_IsLoaded() { }

	[CompilerGenerated]
	public Stopwatch get_LoadingTime() { }

	[CompilerGenerated]
	public string get_SceneId() { }

	[CompilerGenerated]
	public ILoadScreen get_Screen() { }

	[CompilerGenerated]
	public void set_IsLoaded(bool value) { }

	[CompilerGenerated]
	public void set_LoadingTime(Stopwatch value) { }

	[CompilerGenerated]
	public void set_SceneId(string value) { }

	[CompilerGenerated]
	public void set_Screen(ILoadScreen value) { }

}

