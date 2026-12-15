namespace Models.References.BreakableCollider;

[BinarySerializable]
public class BreakableColliderDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly byte <Surface>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Hit>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <IsBreakableByVehicleCollision>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsBreakableByShot>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private readonly bool <IsBreakableByMelee>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private readonly bool <IsBreakableByGrenadeDamage>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private readonly bool <IsBreakableBySimpleDotPhysicsFlyThrough>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <IncreaseDetentionPointsForBreak>k__BackingField; //Field offset: 0x2D

	public int Hit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IncreaseDetentionPointsForBreak
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBreakableByGrenadeDamage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBreakableByMelee
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBreakableByShot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBreakableBySimpleDotPhysicsFlyThrough
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBreakableByVehicleCollision
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public byte Surface
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderDescription(string id, int index, byte surface, int hit, bool isBreakableByVehicleCollision, bool isBreakableByShot, bool isBreakableByMelee, bool isBreakableByGrenadeDamage, bool isBreakableBySimpleDotPhysicsFlyThrough, bool increaseDetentionPointsForBreak) { }

	[CompilerGenerated]
	public int get_Hit() { }

	[CompilerGenerated]
	public bool get_IncreaseDetentionPointsForBreak() { }

	[CompilerGenerated]
	public bool get_IsBreakableByGrenadeDamage() { }

	[CompilerGenerated]
	public bool get_IsBreakableByMelee() { }

	[CompilerGenerated]
	public bool get_IsBreakableByShot() { }

	[CompilerGenerated]
	public bool get_IsBreakableBySimpleDotPhysicsFlyThrough() { }

	[CompilerGenerated]
	public bool get_IsBreakableByVehicleCollision() { }

	[CompilerGenerated]
	public byte get_Surface() { }

}

