namespace Game.Global.ModalDialog.Views;

public class TextFieldSearchView : MonoBehaviour
{
	internal enum SearchResult : int
	{
		Default = 0,
		Active = 1,
		Error = 3,
	}

	[CompilerGenerated]
	[SerializeField]
	private TMP_InputField <TextField>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private StateGroup _state; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _searchResult; //Field offset: 0x30
	private string _oldText; //Field offset: 0x38
	private LocalizedString _oldError; //Field offset: 0x40
	private LocalizedString _oldLocalizedString; //Field offset: 0x48

	public private TMP_InputField TextField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TextFieldSearchView() { }

	[CompilerGenerated]
	public TMP_InputField get_TextField() { }

	[CompilerGenerated]
	private void set_TextField(TMP_InputField value) { }

	public void SetResultText(LocalizedString localizedString) { }

	public void SetState(SearchResult searchResult) { }

}

