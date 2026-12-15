namespace Game.Battle.PlayerContextMenu.View;

public class ContextMenuButtonView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ContextMenuButtonType <ContextMenuButtonType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ButtonAnimatorView <ButtonAnimatorView>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _localizeStringEvent; //Field offset: 0x30
	[SerializeField]
	private Image _image; //Field offset: 0x38

	public private ButtonAnimatorView ButtonAnimatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ContextMenuButtonType ContextMenuButtonType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ContextMenuButtonView() { }

	[CompilerGenerated]
	public ButtonAnimatorView get_ButtonAnimatorView() { }

	[CompilerGenerated]
	public ContextMenuButtonType get_ContextMenuButtonType() { }

	[CompilerGenerated]
	private void set_ButtonAnimatorView(ButtonAnimatorView value) { }

	[CompilerGenerated]
	private void set_ContextMenuButtonType(ContextMenuButtonType value) { }

	public void SetIcon(Sprite sprite) { }

	public void SetLocalizedString(LocalizedString localizedString) { }

}

