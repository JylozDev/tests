namespace Game.Battle.EntityModel.Player.Debug;

public class RecoilDebugModel
{
	[CompilerGenerated]
	private Vector2 <ShotKick>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector2 <Accumulated>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <ShotIndex>k__BackingField; //Field offset: 0x20

	public private Vector2 Accumulated
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private int ShotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector2 ShotKick
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public RecoilDebugModel() { }

	[CompilerGenerated]
	public Vector2 get_Accumulated() { }

	[CompilerGenerated]
	public int get_ShotIndex() { }

	[CompilerGenerated]
	public Vector2 get_ShotKick() { }

	[CompilerGenerated]
	private void set_Accumulated(Vector2 value) { }

	[CompilerGenerated]
	private void set_ShotIndex(int value) { }

	[CompilerGenerated]
	private void set_ShotKick(Vector2 value) { }

	[Conditional("DEVELOP")]
	public void SetSeries(Vector2 accumulated, bool isSeriesActive) { }

	[Conditional("DEVELOP")]
	public void SetShot(Vector2 shotKick, int shotIndex) { }

}

