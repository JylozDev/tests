namespace UI;

public class Text : IText
{
	[SerializeField]
	private LocalizedString _localizedString; //Field offset: 0x10

	public override LocalizedString StringReference
	{
		 get { } //Length: 5
	}

	private Text() { }

	public Text(LocalizedString localizedString) { }

	public override LocalizedString get_StringReference() { }

	public override string GetLocalizedString() { }

}

