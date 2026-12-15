namespace Game.Global.PoliceReinforcementInvitePopup;

public class PoliceReinforcementInvitePopupView : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _description; //Field offset: 0x20
	[SerializeField]
	private SlicedFilledImage _progressImage; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <AcceptButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <DeclineButtonView>k__BackingField; //Field offset: 0x38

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

	public PoliceReinforcementInvitePopupView() { }

	[CompilerGenerated]
	public ClickButtonView get_AcceptButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_DeclineButtonView() { }

	[CompilerGenerated]
	private void set_AcceptButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_DeclineButtonView(ClickButtonView value) { }

	public void SetProgress(float value) { }

	public void SetText(LocalizedString text) { }

}

