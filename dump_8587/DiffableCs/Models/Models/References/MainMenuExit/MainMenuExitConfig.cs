namespace Models.References.MainMenuExit;

[BinarySerializable]
public class MainMenuExitConfig
{
	[CompilerGenerated]
	private readonly long <ExitTimeByAfk>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ExitTimeInsideEnemyPlot>k__BackingField; //Field offset: 0x18

	public long ExitTimeByAfk
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ExitTimeInsideEnemyPlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MainMenuExitConfig(long exitTimeByAfk, long exitTimeInsideEnemyPlot) { }

	[CompilerGenerated]
	public long get_ExitTimeByAfk() { }

	[CompilerGenerated]
	public long get_ExitTimeInsideEnemyPlot() { }

}

