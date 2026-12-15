namespace Game.Battle.Entities.BreakableEffect.Models;

public class BreakableEffectsViewModel
{
	[CompilerGenerated]
	private long <ClosestZoneResetTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<BreakableEffectData> <ChangedEffectDatas>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<BreakableEffectZoneData> <ZoneDatas>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<Int32, BreakableEffectData> <SpatialStructIdToData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Dictionary<BreakableEffectData, BreakableEffectZoneData> <EffectDataToZone>k__BackingField; //Field offset: 0x30

	public HashSet<BreakableEffectData> ChangedEffectDatas
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ClosestZoneResetTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Dictionary<BreakableEffectData, BreakableEffectZoneData> EffectDataToZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, BreakableEffectData> SpatialStructIdToData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<BreakableEffectZoneData> ZoneDatas
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableEffectsViewModel() { }

	[CompilerGenerated]
	public HashSet<BreakableEffectData> get_ChangedEffectDatas() { }

	[CompilerGenerated]
	public long get_ClosestZoneResetTs() { }

	[CompilerGenerated]
	public Dictionary<BreakableEffectData, BreakableEffectZoneData> get_EffectDataToZone() { }

	[CompilerGenerated]
	public Dictionary<Int32, BreakableEffectData> get_SpatialStructIdToData() { }

	[CompilerGenerated]
	public List<BreakableEffectZoneData> get_ZoneDatas() { }

	[CompilerGenerated]
	public void set_ClosestZoneResetTs(long value) { }

}

