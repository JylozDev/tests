namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class EmailValidator
{
	private const string EmailPattern = "^[^@\s]+@[^@\s]+\.[^@\s]+$"; //Field offset: 0x0
	private static readonly Regex Email; //Field offset: 0x0

	private static EmailValidator() { }

	public static bool IsValidEmail(string email) { }

}

