namespace Game.Battle.Ui.HUD;

public class ClanBattleQuestPanelView : MonoBehaviour
{
	internal enum PhaseState : int
	{
		Preparation = 0,
		Process = 1,
		FinishingProcess = 2,
		Completion = 3,
	}

	internal enum TypeState : int
	{
		Attacker = 0,
		Defender = 1,
		Neutral = 2,
	}

	[SerializeField]
	private StateGroup _state; //Field offset: 0x20
	[SerializeField]
	private StateGroup _typeStateGroup; //Field offset: 0x28
	[SerializeField]
	private TextLabel<Int32, Int32> _timerLabel; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Phase>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private InputTextView <InputTextView>k__BackingField; //Field offset: 0x40

	public private InputTextView InputTextView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Phase
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanBattleQuestPanelView() { }

	[CompilerGenerated]
	public InputTextView get_InputTextView() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Phase() { }

	[CompilerGenerated]
	private void set_InputTextView(InputTextView value) { }

	[CompilerGenerated]
	private void set_Phase(LocalizeStringEvent value) { }

	public void SetPhase(PhaseState state) { }

	public void SetTimer(long milliseconds) { }

	public void SetType(TypeState state) { }

}

