namespace DevToDev.Analytics.Internal.Resources;

internal static class ValidationLogs
{

	public static string AllEventsAreExcluded() { }

	public static string ArgumentCannotBeInfinity(string method, string argument) { }

	public static string ArgumentCannotBeNan(string method, string argument) { }

	public static string ArgumentContainsNullTerminator(string method, string argument) { }

	public static string ArgumentIsEmpty(string method, string argument) { }

	public static string ArgumentIsNull(string method, string argument) { }

	public static string ArgumentLengthMustBeEqualTo(string method, string argument, string value, long size) { }

	public static string ArgumentMustBeOfValidType(string method, string argument, string type) { }

	public static string EventWithCodeAndArgumentIsExcluded(string code, T argument) { }

	public static string EventWithCodeAndKeyIsExcluded(string code, string key) { }

	public static string EventWithCodeIsExcluded(string code) { }

	public static string ExecutionOfMethodWasCanceled(string method) { }

	private static string InMethodAnErrorHasOccurred(string method) { }

	public static string InMethodAnErrorHasOccurredWithException(string method, Exception e) { }

	public static string KeyRestricted(string method, string key) { }

	public static string MethodRestrictedByBackend(string method) { }

	public static string MethodRestrictedByBackend(string method, T parameter) { }

	public static string SdkIsAlreadyInitialized(string method) { }

	public static string SdkIsNotInitializedYet(string method) { }

	public static string SessionIsAlreadyActive(string method) { }

	public static string SessionIsAlreadyInactive(string method) { }

	public static string SessionIsNotActive(string method) { }

	public static string StringWasTruncatedTo(string method, string argument, string value, long max) { }

	public static string TrackingIsNotAvailable(string method) { }

	public static string ValueOfReservedKeyMustBe(string key, T value, string type) { }

	public static string ValueOfReservedKeyMustBeInRange(string key, string type, T min, T max) { }

	public static string ValuesIsGreaterThanMaxPermittedValue(string method, string argument, T value, T max) { }

	public static string ValuesIsLessThanMinPermittedValue(string method, string argument, T value, T min) { }

}

