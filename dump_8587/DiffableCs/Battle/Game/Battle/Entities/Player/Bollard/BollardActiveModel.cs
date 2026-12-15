namespace Game.Battle.Entities.Player.Bollard;

public class BollardActiveModel
{
	[CompilerGenerated]
	private BollardData <BollardData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private LocationBollardDescription <LocationBollardDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <NeedPlaySound>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsBollardOnCooldown>k__BackingField; //Field offset: 0x21

	public private BollardData BollardData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsActive
	{
		 get { } //Length: 19
	}

	public bool IsBollardOnCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private LocationBollardDescription LocationBollardDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool NeedPlaySound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public BollardActiveModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public BollardData get_BollardData() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public bool get_IsBollardOnCooldown() { }

	[CompilerGenerated]
	public LocationBollardDescription get_LocationBollardDescription() { }

	[CompilerGenerated]
	public bool get_NeedPlaySound() { }

	[CompilerGenerated]
	private void set_BollardData(BollardData value) { }

	[CompilerGenerated]
	public void set_IsBollardOnCooldown(bool value) { }

	[CompilerGenerated]
	private void set_LocationBollardDescription(LocationBollardDescription value) { }

	[CompilerGenerated]
	public void set_NeedPlaySound(bool value) { }

	public void SetData(LocationBollardDescription locationBollardDescription, BollardData bollardData) { }

}

