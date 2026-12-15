namespace UI.InputValidators;

public abstract class TextValidator : TMP_InputValidator
{
	protected const char InvalidChar = '\u0'; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private int <CharactersLimit>k__BackingField; //Field offset: 0x18

	public int CharactersLimit
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected TextValidator() { }

	[CompilerGenerated]
	public int get_CharactersLimit() { }

	public void ManualValidate(ref string text) { }

	[CompilerGenerated]
	public void set_CharactersLimit(int value) { }

}

