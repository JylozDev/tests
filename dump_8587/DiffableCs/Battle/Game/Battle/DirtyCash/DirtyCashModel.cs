namespace Game.Battle.DirtyCash;

public class DirtyCashModel
{
	private Nullable<Int32> _amount; //Field offset: 0x10
	[CompilerGenerated]
	private int <ChangedAmount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <LaunderingAmount>k__BackingField; //Field offset: 0x1C

	public private int ChangedAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool HasAmount
	{
		 get { } //Length: 57
	}

	public private int LaunderingAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int Value
	{
		 get { } //Length: 88
	}

	public DirtyCashModel() { }

	public void AddAmount(int value) { }

	public void AddChangedAmount(int value) { }

	[CompilerGenerated]
	public int get_ChangedAmount() { }

	public bool get_HasAmount() { }

	[CompilerGenerated]
	public int get_LaunderingAmount() { }

	public int get_Value() { }

	public void ResetChangedAmount() { }

	[CompilerGenerated]
	private void set_ChangedAmount(int value) { }

	[CompilerGenerated]
	private void set_LaunderingAmount(int value) { }

	public void SetAmount(Nullable<Int32> amount) { }

	public void SetLaunderingAmount(int amount) { }

}

