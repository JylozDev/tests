namespace Models.Data;

public class GrenadeData : CompositeData
{
	[CompilerGenerated]
	private readonly GrenadeDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <SourcePosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <SourceVelocity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SourceTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSleeping>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsTriggered>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PublicIdData <OwnerPublicId>k__BackingField; //Field offset: 0x50

	public GrenadeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsSleeping
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsTriggered
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PublicIdData OwnerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Vector3> SourcePosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Vector3> SourceVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeData(GrenadeDescription description) { }

	[CompilerGenerated]
	public GrenadeDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSleeping() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsTriggered() { }

	[CompilerGenerated]
	public PublicIdData get_OwnerPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_SourcePosition() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_SourceVelocity() { }

}

