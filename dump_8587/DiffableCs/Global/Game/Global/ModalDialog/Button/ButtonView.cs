namespace Game.Global.ModalDialog.Button;

public class ButtonView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private HoldPointerButtonView <HoldButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Text>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject <LoadingCircle>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private StateElementBase _holdButtonState; //Field offset: 0x40
	[SerializeField]
	private HighlightAnimationView _highlightAnimationView; //Field offset: 0x48
	private bool _isLoadingCircleActive; //Field offset: 0x50

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HoldPointerButtonView HoldButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject LoadingCircle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ButtonView() { }

	public void Clear() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public HoldPointerButtonView get_HoldButton() { }

	[CompilerGenerated]
	public GameObject get_LoadingCircle() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Text() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_HoldButton(HoldPointerButtonView value) { }

	[CompilerGenerated]
	private void set_LoadingCircle(GameObject value) { }

	[CompilerGenerated]
	private void set_Text(LocalizeStringEvent value) { }

	public void SetButton(bool isInteractable, LocalizedString localizedString) { }

	public void SetHighlightedState(bool isHighlighted) { }

	public void SetHoldView(bool isHolderMode) { }

	public void SetLoadingCircle(bool isLoadingCircleActive) { }

}

