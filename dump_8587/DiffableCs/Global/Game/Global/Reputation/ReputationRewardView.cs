namespace Game.Global.Reputation;

public class ReputationRewardView : MonoBehaviour, IComponentContent
{
	internal enum ProgressLengthState : int
	{
		Full = 0,
		Half = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ImageView <Image>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RewardType> <RewardState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<IconType> <IconState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RareView <Rare>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ProgressLengthState> <ProgressLength>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Image <Progress>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <TattooGradeLabel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Button>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Animator <ButtonAnimation>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private GameObject <NewNotification>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private GameObject <LoadingIndicator>k__BackingField; //Field offset: 0x70
	private ILoadedContent<Sprite> _spriteContent; //Field offset: 0x78
	private Nullable<Boolean> _selected; //Field offset: 0x80

	public private ClickButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private Animator ButtonAnimation
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<IconType> IconState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ImageView Image
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject LoadingIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject NewNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Image Progress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private EnumStateElement<ProgressLengthState> ProgressLength
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RareView Rare
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private EnumStateElement<RewardType> RewardState
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> TattooGradeLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ReputationRewardView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public ClickButtonView get_Button() { }

	[CompilerGenerated]
	private Animator get_ButtonAnimation() { }

	[CompilerGenerated]
	public EnumStateElement<IconType> get_IconState() { }

	[CompilerGenerated]
	private ImageView get_Image() { }

	[CompilerGenerated]
	public GameObject get_LoadingIndicator() { }

	[CompilerGenerated]
	public GameObject get_NewNotification() { }

	[CompilerGenerated]
	public Image get_Progress() { }

	[CompilerGenerated]
	private EnumStateElement<ProgressLengthState> get_ProgressLength() { }

	[CompilerGenerated]
	public RareView get_Rare() { }

	[CompilerGenerated]
	private EnumStateElement<RewardType> get_RewardState() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_TattooGradeLabel() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_Button(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonAnimation(Animator value) { }

	[CompilerGenerated]
	private void set_IconState(EnumStateElement<IconType> value) { }

	[CompilerGenerated]
	private void set_Image(ImageView value) { }

	[CompilerGenerated]
	private void set_LoadingIndicator(GameObject value) { }

	[CompilerGenerated]
	private void set_NewNotification(GameObject value) { }

	[CompilerGenerated]
	private void set_Progress(Image value) { }

	[CompilerGenerated]
	private void set_ProgressLength(EnumStateElement<ProgressLengthState> value) { }

	[CompilerGenerated]
	private void set_Rare(RareView value) { }

	[CompilerGenerated]
	private void set_RewardState(EnumStateElement<RewardType> value) { }

	[CompilerGenerated]
	private void set_TattooGradeLabel(TextLabel<Int32> value) { }

	public void SetIcon(ILoadedContent<Sprite> spriteContent) { }

	public void SetNotify(bool isNewReputationItem) { }

	public void SetProgress(float progress) { }

	public void SetProgressLength(ProgressLengthState progressLength) { }

	public void SetRewardState(RewardType rewardType) { }

	public void SetSelected(bool value) { }

	private void Update() { }

	private void UpdateIcon() { }

}

