namespace Game.MobileConnectionDialog;

public class MobileConnectionDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <OkButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <CancelButton>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _titleString; //Field offset: 0x30
	private GameObject _gameObject; //Field offset: 0x38

	private GameObject CachedGameObject
	{
		private get { } //Length: 124
	}

	public private ClickButtonView CancelButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView OkButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MobileConnectionDialogView() { }

	private GameObject get_CachedGameObject() { }

	[CompilerGenerated]
	public ClickButtonView get_CancelButton() { }

	[CompilerGenerated]
	public ClickButtonView get_OkButton() { }

	[CompilerGenerated]
	private void set_CancelButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_OkButton(ClickButtonView value) { }

	public void SetActive(bool isActive) { }

	public void SetTitle(long sizeBytes) { }

}

