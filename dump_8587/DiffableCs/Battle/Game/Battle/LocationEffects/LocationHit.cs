namespace Game.Battle.LocationEffects;

[IsReadOnly]
public struct LocationHit
{
	[CompilerGenerated]
	private readonly PhysicsBodyId <BodyId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly Vector3 <Normal>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly WeaponDescription <Weapon>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsPlayerOwner>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private readonly bool <EnableImpactPoint>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private readonly bool <IsHitToPlayer>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private readonly bool <IsHeadshot>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <IsFirstShotInBurst>k__BackingField; //Field offset: 0x2D

	public PhysicsBodyId BodyId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool EnableImpactPoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsFirstShotInBurst
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHeadshot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHitToPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPlayerOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Normal
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponDescription Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationHit(PhysicsBodyId bodyId, Vector3 position, Vector3 normal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isHitToPlayer, bool isHeadshot, bool isFirstShotInBurst) { }

	[CompilerGenerated]
	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public bool get_EnableImpactPoint() { }

	[CompilerGenerated]
	public bool get_IsFirstShotInBurst() { }

	[CompilerGenerated]
	public bool get_IsHeadshot() { }

	[CompilerGenerated]
	public bool get_IsHitToPlayer() { }

	[CompilerGenerated]
	public bool get_IsPlayerOwner() { }

	[CompilerGenerated]
	public Vector3 get_Normal() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	[CompilerGenerated]
	public WeaponDescription get_Weapon() { }

}

