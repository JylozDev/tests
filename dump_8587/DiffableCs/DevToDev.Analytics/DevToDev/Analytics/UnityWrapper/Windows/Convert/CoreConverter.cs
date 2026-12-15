namespace DevToDev.Analytics.UnityWrapper.Windows.Convert;

internal static class CoreConverter
{

	public static Nullable<Boolean> Convert(DTDTrackingStatus trackingStatus) { }

	public static DTDLogLevel Convert(ELogLevel logLevel) { }

	public static ELogLevel Convert(DTDLogLevel logLevel) { }

	public static EAccrualType Convert(DTDAccrualType accrualType) { }

	public static EReferralProperty Convert(DTDReferralProperty referralProperty) { }

	public static IReadOnlyDictionary<EReferralProperty, String> Convert(IDictionary<DTDReferralProperty, String> referrerData) { }

}

