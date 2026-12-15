namespace Game.Battle.BattleDebug;

public class BattleDebugModel
{
	private static BattleDebugModel _instance; //Field offset: 0x0
	[CompilerGenerated]
	private PhysicsDebugEnabledModel <PhysicsDebugEnabledModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IPhysicsDebugModel <PhysicsDebugModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private VoiceChatBattleDebugModel <VoiceChatBattleDebugModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ShotBlockedDebugModel <ShotBlockedDebugModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private RecoilDebugModel <RecoilDebugModel>k__BackingField; //Field offset: 0x30

	public static BattleDebugModel Instance
	{
		 get { } //Length: 265
	}

	public private PhysicsDebugEnabledModel PhysicsDebugEnabledModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IPhysicsDebugModel PhysicsDebugModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RecoilDebugModel RecoilDebugModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ShotBlockedDebugModel ShotBlockedDebugModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VoiceChatBattleDebugModel VoiceChatBattleDebugModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private BattleDebugModel() { }

	[Conditional("DEVELOP")]
	public void Clear() { }

	public static BattleDebugModel get_Instance() { }

	[CompilerGenerated]
	public PhysicsDebugEnabledModel get_PhysicsDebugEnabledModel() { }

	[CompilerGenerated]
	public IPhysicsDebugModel get_PhysicsDebugModel() { }

	[CompilerGenerated]
	public RecoilDebugModel get_RecoilDebugModel() { }

	[CompilerGenerated]
	public ShotBlockedDebugModel get_ShotBlockedDebugModel() { }

	[CompilerGenerated]
	public VoiceChatBattleDebugModel get_VoiceChatBattleDebugModel() { }

	[Conditional("DEVELOP")]
	public void Init() { }

	[CompilerGenerated]
	private void set_PhysicsDebugEnabledModel(PhysicsDebugEnabledModel value) { }

	[CompilerGenerated]
	private void set_PhysicsDebugModel(IPhysicsDebugModel value) { }

	[CompilerGenerated]
	private void set_RecoilDebugModel(RecoilDebugModel value) { }

	[CompilerGenerated]
	private void set_ShotBlockedDebugModel(ShotBlockedDebugModel value) { }

	[CompilerGenerated]
	private void set_VoiceChatBattleDebugModel(VoiceChatBattleDebugModel value) { }

}

