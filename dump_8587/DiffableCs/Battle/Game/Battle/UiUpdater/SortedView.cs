namespace Game.Battle.UiUpdater;

public class SortedView
{
	public readonly Transform Transform; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HudSortedPriority <Priority>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <Distance>k__BackingField; //Field offset: 0x1C

	public float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public HudSortedPriority Priority
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SortedView(Transform transform, HudSortedPriority priority) { }

	[CompilerGenerated]
	public float get_Distance() { }

	[CompilerGenerated]
	public HudSortedPriority get_Priority() { }

	[CompilerGenerated]
	public void set_Distance(float value) { }

}

