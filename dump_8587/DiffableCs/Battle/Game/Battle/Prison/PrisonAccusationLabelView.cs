namespace Game.Battle.Prison;

public class PrisonAccusationLabelView : MonoBehaviour
{
	private enum EvidenceState : int
	{
		NotEnough = 0,
		Enough = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <CountText>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<EvidenceState> <EvidenceStateView>k__BackingField; //Field offset: 0x28

	private TextLabel<Int32> CountText
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private EnumStateElement<EvidenceState> EvidenceStateView
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrisonAccusationLabelView() { }

	[CompilerGenerated]
	private TextLabel<Int32> get_CountText() { }

	[CompilerGenerated]
	private EnumStateElement<EvidenceState> get_EvidenceStateView() { }

	public void Set(int count) { }

	[CompilerGenerated]
	private void set_CountText(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_EvidenceStateView(EnumStateElement<EvidenceState> value) { }

}

