namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcView
{
	private static readonly int HandsUp; //Field offset: 0x0
	private static readonly int HandsUpFinish; //Field offset: 0x4
	private static readonly int Call; //Field offset: 0x8
	private static readonly int ResetCall; //Field offset: 0xC
	private static readonly int Alert; //Field offset: 0x10
	private static readonly int Idle; //Field offset: 0x14
	private static readonly int HandsUpIdle; //Field offset: 0x18
	private static readonly int Death; //Field offset: 0x1C
	private static readonly int IdleLoopAnimation; //Field offset: 0x20
	private static readonly int CallAnimation; //Field offset: 0x24
	private static readonly int AlertIdleAnimation; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private BattleAssistanceTargetView <BattleAssistanceView>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private Animator _animator; //Field offset: 0x20

	public private BattleAssistanceTargetView BattleAssistanceView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static VigilantNpcView() { }

	public VigilantNpcView() { }

	[CompilerGenerated]
	public BattleAssistanceTargetView get_BattleAssistanceView() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	private void ResetTriggers() { }

	[CompilerGenerated]
	private void set_BattleAssistanceView(BattleAssistanceTargetView value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	public void SetAlert() { }

	public void SetAlertImmediately() { }

	public void SetCall() { }

	public void SetCallImmediately() { }

	public void SetDead() { }

	public void SetDeadImmediately() { }

	public void SetHandsUp() { }

	public void SetHandsUpFinish() { }

	public void SetHandsUpIdleImmediately() { }

	public void SetIdle() { }

	public void SetIdleImmediately() { }

	public void SetResetCall() { }

}

