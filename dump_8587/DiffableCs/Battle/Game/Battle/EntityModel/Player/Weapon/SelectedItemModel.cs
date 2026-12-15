namespace Game.Battle.EntityModel.Player.Weapon;

public class SelectedItemModel
{
	internal enum State : int
	{
		None = 0,
		TakingOut = 1,
	}

	[CompilerGenerated]
	private InventoryItemDescription <SelectedItem>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <Progress>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <TakeTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private State <TakingState>k__BackingField; //Field offset: 0x28

	public float Progress
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public InventoryItemDescription SelectedItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long TakeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public State TakingState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SelectedItemModel() { }

	[CompilerGenerated]
	public float get_Progress() { }

	[CompilerGenerated]
	public InventoryItemDescription get_SelectedItem() { }

	[CompilerGenerated]
	public long get_TakeTime() { }

	[CompilerGenerated]
	public State get_TakingState() { }

	[CompilerGenerated]
	public void set_Progress(float value) { }

	[CompilerGenerated]
	public void set_SelectedItem(InventoryItemDescription value) { }

	[CompilerGenerated]
	public void set_TakeTime(long value) { }

	[CompilerGenerated]
	public void set_TakingState(State value) { }

}

