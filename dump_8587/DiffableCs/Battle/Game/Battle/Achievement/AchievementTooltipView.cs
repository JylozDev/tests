namespace Game.Battle.Achievement;

public class AchievementTooltipView : MonoBehaviour
{
	[SerializeField]
	private GameObject _rewardContainer; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RectTransform>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <Condition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <RewardName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SkinCenterButton>k__BackingField; //Field offset: 0x40

	public private TextLabel<LocalizedString> Condition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<LocalizedString> RewardName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView SkinCenterButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AchievementTooltipView() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_Condition() { }

	[CompilerGenerated]
	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_RewardName() { }

	[CompilerGenerated]
	public CompositeButtonView get_SkinCenterButton() { }

	[CompilerGenerated]
	private void set_Condition(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_RectTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_RewardName(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_SkinCenterButton(CompositeButtonView value) { }

	public void SetActive(bool isActive) { }

	public void SetRewardActive(bool isActive) { }

}

