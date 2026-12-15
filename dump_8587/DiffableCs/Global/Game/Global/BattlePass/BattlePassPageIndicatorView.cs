namespace Game.Global.BattlePass;

public class BattlePassPageIndicatorView : MonoBehaviour
{
	[SerializeField]
	private LayoutElement _layoutElement; //Field offset: 0x20
	[SerializeField]
	private float _currentLength; //Field offset: 0x28
	[SerializeField]
	private float _currentEdgeLength; //Field offset: 0x2C
	[SerializeField]
	private float _otherLength; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView <Button>k__BackingField; //Field offset: 0x38

	public private ChosenCompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattlePassPageIndicatorView() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView get_Button() { }

	[CompilerGenerated]
	private void set_Button(ChosenCompositeButtonView value) { }

	public void SetCurrent(bool isCurrent, bool isEdge) { }

}

