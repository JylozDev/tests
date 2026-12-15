namespace Models.Models.Armed;

public class ArmedModel
{
	private readonly BattleCharacterSkeletonDeformationConfig _battleCharacterSkeletonDeformationDescription; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isArmed; //Field offset: 0x18
	[CompilerGenerated]
	private long <EndTs>k__BackingField; //Field offset: 0x20

	public private long EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public bool IsArmed
	{
		 get { } //Length: 70
	}

	public ArmedModel(BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription, IPrimitiveData<Boolean> isArmed) { }

	[CompilerGenerated]
	public long get_EndTs() { }

	public bool get_IsArmed() { }

	[CompilerGenerated]
	private void set_EndTs(long value) { }

	public void Start(long now) { }

	public void Stop() { }

}

