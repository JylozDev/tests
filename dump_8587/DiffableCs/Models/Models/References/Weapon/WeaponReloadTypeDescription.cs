namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponReloadTypeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsReloadingBySingleBullet>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <CanFinishReloadOnInterrupt>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly bool <IsReloadInterruptedByShot>k__BackingField; //Field offset: 0x22

	public bool CanFinishReloadOnInterrupt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsReloadingBySingleBullet
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsReloadInterruptedByShot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponReloadTypeDescription(string id, int index, bool isReloadingBySingleBullet, bool canFinishReloadOnInterrupt, bool isReloadInterruptedByShot) { }

	[CompilerGenerated]
	public bool get_CanFinishReloadOnInterrupt() { }

	[CompilerGenerated]
	public bool get_IsReloadingBySingleBullet() { }

	[CompilerGenerated]
	public bool get_IsReloadInterruptedByShot() { }

}

