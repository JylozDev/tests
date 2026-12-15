namespace UnityEngine.Localization.SmartFormat.Extensions;

public class SubStringFormatter : FormatterBase
{
	internal enum SubStringOutOfRangeBehavior : int
	{
		ReturnEmptyString = 0,
		ReturnStartIndexToEndOfString = 1,
		ThrowException = 2,
	}

	[SerializeField]
	private char m_ParameterDelimiter; //Field offset: 0x18
	[SerializeField]
	private string m_NullDisplayString; //Field offset: 0x20
	[SerializeField]
	private SubStringOutOfRangeBehavior m_OutOfRangeBehavior; //Field offset: 0x28

	public virtual String[] DefaultNames
	{
		 get { } //Length: 117
	}

	public string NullDisplayString
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public SubStringOutOfRangeBehavior OutOfRangeBehavior
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public char ParameterDelimiter
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public SubStringFormatter() { }

	public virtual String[] get_DefaultNames() { }

	public string get_NullDisplayString() { }

	public SubStringOutOfRangeBehavior get_OutOfRangeBehavior() { }

	public char get_ParameterDelimiter() { }

	public void set_NullDisplayString(string value) { }

	public void set_OutOfRangeBehavior(SubStringOutOfRangeBehavior value) { }

	public void set_ParameterDelimiter(char value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}

