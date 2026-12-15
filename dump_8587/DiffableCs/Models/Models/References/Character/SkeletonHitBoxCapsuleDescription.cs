namespace Models.References.Character;

[BinarySerializable]
public class SkeletonHitBoxCapsuleDescription
{
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <Radius>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <BoneIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <BoneDirectionOffset>k__BackingField; //Field offset: 0x24

	public float BoneDirectionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int BoneIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int HitType
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public float Length
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Radius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkeletonHitBoxCapsuleDescription(int hitType, byte surfaceType, float radius, float length, int boneIndex, float boneDirectionOffset) { }

	[CompilerGenerated]
	public float get_BoneDirectionOffset() { }

	[CompilerGenerated]
	public int get_BoneIndex() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public float get_Radius() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

}

