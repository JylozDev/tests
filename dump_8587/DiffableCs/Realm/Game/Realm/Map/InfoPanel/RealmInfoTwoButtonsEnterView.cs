namespace Game.Realm.Map.InfoPanel;

public class RealmInfoTwoButtonsEnterView : RealmInfoModuleView
{
	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <SoloButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <PartyButtonView>k__BackingField; //Field offset: 0x38

	public bool IsAnyInteractable
	{
		 get { } //Length: 81
	}

	public bool IsAnyReady
	{
		 get { } //Length: 134
	}

	public private ClickableButtonWithLoadingView PartyButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView SoloButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmInfoTwoButtonsEnterView() { }

	public bool get_IsAnyInteractable() { }

	public bool get_IsAnyReady() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_PartyButtonView() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_SoloButtonView() { }

	private static bool IsReady(ClickableButtonWithLoadingView buttonView) { }

	[CompilerGenerated]
	private void set_PartyButtonView(ClickableButtonWithLoadingView value) { }

	[CompilerGenerated]
	private void set_SoloButtonView(ClickableButtonWithLoadingView value) { }

	public void SetHighlightedState(bool isHighlighted) { }

	public void SetLocalize(LocalizedString localize) { }

}

