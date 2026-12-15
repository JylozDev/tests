namespace UnityEngine.Localization.Pseudo;

public class PreserveTags : IPseudoLocalizationMethod
{
	[SerializeField]
	private char m_Opening; //Field offset: 0x10
	[SerializeField]
	private char m_Closing; //Field offset: 0x12

	public char Closing
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public char Opening
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public PreserveTags() { }

	public char get_Closing() { }

	public char get_Opening() { }

	public void set_Closing(char value) { }

	public void set_Opening(char value) { }

	public override void Transform(Message message) { }

}

