namespace Game.Battle.Entities.BreakableEffect.Models;

public class BreakableEffectZoneData
{
	[CompilerGenerated]
	private Vector3 <Center>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private AABB <Aabb>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsMarkedForReset>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private long <ResetTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly List<BreakableEffectData> <EffectDatas>k__BackingField; //Field offset: 0x40

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public Vector3 Center
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public List<BreakableEffectData> EffectDatas
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsMarkedForReset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long ResetTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public BreakableEffectZoneData() { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public Vector3 get_Center() { }

	[CompilerGenerated]
	public List<BreakableEffectData> get_EffectDatas() { }

	[CompilerGenerated]
	public bool get_IsMarkedForReset() { }

	[CompilerGenerated]
	public long get_ResetTs() { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_Center(Vector3 value) { }

	[CompilerGenerated]
	public void set_IsMarkedForReset(bool value) { }

	[CompilerGenerated]
	public void set_ResetTs(long value) { }

}

