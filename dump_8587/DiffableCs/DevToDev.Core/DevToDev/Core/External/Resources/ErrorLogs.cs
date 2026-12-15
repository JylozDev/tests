namespace DevToDev.Core.External.Resources;

internal static class ErrorLogs
{

	public static string ABTestsDefaultParametersIsEmpty() { }

	public static string ABTestsRemoteValueCastError(string key) { }

	public static string CannotObtainDeviceInformation() { }

	public static string CantCreateConfigRequest(string description) { }

	public static string CantCreateReportRequest(string description) { }

	public static string CantEncodeHeaderIntoBase64String(string value) { }

	public static string CantParseResponseData(string error) { }

	public static string CantParseVerificationData() { }

	public static string CurrencyAccrualsResourceIsOverflowed(string name) { }

	public static string CustomEventParametersLimitIsReached(long count) { }

	public static string JsonCannotBeParsed(string place, string json) { }

	public static string JsonPropertyCannotBeReceived(string json, string property, Type type) { }

	public static string KeyCannotBeEmpty() { }

	public static string KeyCannotBeNull() { }

	public static string LevelUpResourceIsOverflowed(string name) { }

	public static string OverflowInIncrement(string key) { }

	public static string ReportSubmissionFailed(string uuid, int statusCode, string statusCodeDescription) { }

	public static string TypeDoesNotMatchInIncrement(T1 savedValue, T2 incrementValue) { }

}

