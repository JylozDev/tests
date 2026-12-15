namespace Models.Models.ShotResultModel;

[IsReadOnly]
public struct ShotResult
{
	[CompilerGenerated]
	private readonly bool <HasContact>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly PhysicsBodyId <ContactBodyId>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly Vector3 <ContactRigidBodyPosition>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly Vector3 <ContactPosition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <ContactNormal>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector3 <ShotDirection>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <DistanceCheck>k__BackingField; //Field offset: 0x41

	public PhysicsBodyId ContactBodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 ContactNormal
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 ContactPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 ContactRigidBodyPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public bool DistanceCheck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasContact
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int HitType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Vector3 ShotDirection
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShotResult(bool hasContact, PhysicsBodyId contactBodyId, Vector3 contactPosition, Vector3 contactRigidBodyPosition, Vector3 contactNormal, Vector3 shotDirection, int hitType, byte surfaceType, bool distanceCheck) { }

	[CompilerGenerated]
	public PhysicsBodyId get_ContactBodyId() { }

	[CompilerGenerated]
	public Vector3 get_ContactNormal() { }

	[CompilerGenerated]
	public Vector3 get_ContactPosition() { }

	[CompilerGenerated]
	public Vector3 get_ContactRigidBodyPosition() { }

	[CompilerGenerated]
	public bool get_DistanceCheck() { }

	[CompilerGenerated]
	public bool get_HasContact() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public Vector3 get_ShotDirection() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	public virtual string ToString() { }

}

