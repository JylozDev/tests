namespace Game.Realm.Map.InfoPanel.View.Module;

public class RealmInfoProtectView : MonoBehaviour
{
	internal enum ActiveState : int
	{
		Active = 0,
		Inactive = 1,
	}

	internal enum ProtectorState : int
	{
		HasNoClan = 0,
		HasClan = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <NameWithTag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BetButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <BetButtonText>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ActiveState> <IsActiveState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ImageView <Emblem>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private StateGroup _protectorStateGroup; //Field offset: 0x48

	public private ClickButtonView BetButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent BetButtonText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ImageView Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ActiveState> IsActiveState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String, String> NameWithTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmInfoProtectView() { }

	[CompilerGenerated]
	public ClickButtonView get_BetButton() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_BetButtonText() { }

	[CompilerGenerated]
	public ImageView get_Emblem() { }

	[CompilerGenerated]
	public EnumStateElement<ActiveState> get_IsActiveState() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_NameWithTag() { }

	[CompilerGenerated]
	private void set_BetButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_BetButtonText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Emblem(ImageView value) { }

	[CompilerGenerated]
	private void set_IsActiveState(EnumStateElement<ActiveState> value) { }

	[CompilerGenerated]
	private void set_NameWithTag(TextLabel<String, String> value) { }

	public void SetActive(bool value) { }

	public void SetState(ProtectorState protectorState) { }

}

