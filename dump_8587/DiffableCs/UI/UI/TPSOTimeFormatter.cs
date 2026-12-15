namespace UI;

public class TPSOTimeFormatter : FormatterBase
{
	private const string _dynamicFormat = "dyn"; //Field offset: 0x0
	private const string _hhmmFormat = "hm"; //Field offset: 0x0
	private const string _staticDHFormat = "stadh"; //Field offset: 0x0
	private const string _extraStaticDHFormat = "estadh"; //Field offset: 0x0
	private const string _rawSecondsFormat = "rawsec"; //Field offset: 0x0
	[SerializeField]
	private LocalizedAbbreviations _localizedAbbreviations; //Field offset: 0x18
	[CompilerGenerated]
	private readonly String[] <DefaultNames>k__BackingField; //Field offset: 0x20

	public virtual String[] DefaultNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TPSOTimeFormatter() { }

	[CompilerGenerated]
	public virtual String[] get_DefaultNames() { }

	private TimeFormat GetTimeFormat(Format format) { }

	public virtual void OnAfterDeserialize() { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	private bool TryWrite(object value, IFormattingInfo formattingInfo, TimeFormat timeFormat) { }

	private void WriteConvertible(IConvertible convertible, IFormattingInfo formattingInfo, TimeFormat format) { }

	private void WriteTimeSpan(TimeSpan timeSpan, IFormattingInfo formattingInfo, TimeFormat format) { }

}

