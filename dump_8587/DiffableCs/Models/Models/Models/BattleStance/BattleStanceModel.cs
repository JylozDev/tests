namespace Models.Models.BattleStance;

public class BattleStanceModel
{
	private readonly BattleCharacterSkeletonDeformationConfig _battleCharacterSkeletonDeformationDescription; //Field offset: 0x10
	private readonly IPrimitiveData<BattleStanceDescription> _battleStance; //Field offset: 0x18
	[CompilerGenerated]
	private long <EndTs>k__BackingField; //Field offset: 0x20

	public BattleStanceDescription BattleStance
	{
		 get { } //Length: 181
	}

	public private long EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public BattleStanceModel(BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription, IPrimitiveData<BattleStanceDescription> battleStance) { }

	public BattleStanceDescription get_BattleStance() { }

	[CompilerGenerated]
	public long get_EndTs() { }

	[CompilerGenerated]
	private void set_EndTs(long value) { }

	private void StartBattleStance(long now, BattleStanceDescription battleStanceDescription) { }

	public void StartBoxingStance(long now) { }

	public void StartWeaponStance(long now) { }

	public void Stop() { }

}

