namespace Game.Battle.Inputs;

public class ShotIntentionModel
{
	[CompilerGenerated]
	private bool <IsSet>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private WeaponDescription <Weapon>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsFirstInQueue>k__BackingField; //Field offset: 0x20

	public private bool IsFirstInQueue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsSet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private WeaponDescription Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ShotIntentionModel() { }

	[CompilerGenerated]
	public bool get_IsFirstInQueue() { }

	[CompilerGenerated]
	public bool get_IsSet() { }

	[CompilerGenerated]
	public WeaponDescription get_Weapon() { }

	public void Set(WeaponDescription weapon, bool isFirstInQueue) { }

	[CompilerGenerated]
	private void set_IsFirstInQueue(bool value) { }

	[CompilerGenerated]
	private void set_IsSet(bool value) { }

	[CompilerGenerated]
	private void set_Weapon(WeaponDescription value) { }

	public void Unset() { }

}

