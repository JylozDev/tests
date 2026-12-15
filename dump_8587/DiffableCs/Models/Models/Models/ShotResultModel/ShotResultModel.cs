namespace Models.Models.ShotResultModel;

public class ShotResultModel
{
	[CompilerGenerated]
	private readonly ShotResult[] <ShotResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasResult>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <TargetTickIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private WeaponDescription <Weapon>k__BackingField; //Field offset: 0x30

	public private int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HasResult
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ShotResult[] ShotResult
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private long TargetTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private WeaponDescription Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ShotResultModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public bool get_HasResult() { }

	[CompilerGenerated]
	public ShotResult[] get_ShotResult() { }

	[CompilerGenerated]
	public long get_TargetTickIndex() { }

	[CompilerGenerated]
	public WeaponDescription get_Weapon() { }

	public void Set(long targetTickIndex, int shotCount, WeaponDescription weapon) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	[CompilerGenerated]
	private void set_HasResult(bool value) { }

	[CompilerGenerated]
	private void set_TargetTickIndex(long value) { }

	[CompilerGenerated]
	private void set_Weapon(WeaponDescription value) { }

	public void SetResult(int shotIndex, ShotResult shotResult) { }

}

