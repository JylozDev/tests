namespace Framework.Utility.TimeFormatter;

[Nullable(0)]
[NullableContext(1)]
public class DateTimeFormatter : TimeFormatter
{
	private readonly string _format; //Field offset: 0x10

	public DateTimeFormatter(string format) { }

	protected virtual string Format() { }

}

