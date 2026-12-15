namespace Game.Global.PopupNotificationDialog;

public class PopupNotificationDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <AcceptButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <DeclineButtonView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Description>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PartyAccessTipState> <PartyAccessTip>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private RectTransform progressRect; //Field offset: 0x40
	private bool _hasAttention; //Field offset: 0x48
	private LocalizedString _wasAttention; //Field offset: 0x50

	public private ClickButtonView AcceptButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView DeclineButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<PartyAccessTipState> PartyAccessTip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PopupNotificationDialogView() { }

	[CompilerGenerated]
	public ClickButtonView get_AcceptButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_DeclineButtonView() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Description() { }

	[CompilerGenerated]
	public EnumStateElement<PartyAccessTipState> get_PartyAccessTip() { }

	[CompilerGenerated]
	private void set_AcceptButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_DeclineButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Description(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_PartyAccessTip(EnumStateElement<PartyAccessTipState> value) { }

	public void SetProgress(float val) { }

	public void SetText(LocalizedString text) { }

}

