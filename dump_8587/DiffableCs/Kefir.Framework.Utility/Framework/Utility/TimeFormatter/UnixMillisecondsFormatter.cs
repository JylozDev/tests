namespace Framework.Utility.TimeFormatter;

public class UnixMillisecondsFormatter : TimeFormatter
{

	public UnixMillisecondsFormatter() { }

	[NullableContext(1)]
	protected virtual string Format() { }

}

