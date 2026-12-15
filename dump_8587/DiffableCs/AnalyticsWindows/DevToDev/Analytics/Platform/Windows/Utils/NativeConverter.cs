namespace DevToDev.Analytics.Platform.Windows.Utils;

internal static class NativeConverter
{

	private static NativeConverter() { }

	public static DTDLogLevel ConvertFromNative(DTDLogLevel logLevel) { }

	public static DTDRemoteConfigReceiveResult ConvertFromNative(DTDRemoteConfigReceiveResult native) { }

	public static DTDRemoteConfigChangeResult ConvertFromNative(DTDRemoteConfigChangeResult native) { }

	public static DTDRemoteConfigValue ConvertFromNative(DTDRemoteConfigValue native) { }

	public static DTDLogLevel ConvertToNative(DTDLogLevel logLevel) { }

	public static IDTDRemoteConfigListener ConvertToNative(IDTDRemoteConfigListener configListener) { }

	public static DTDAnalyticsConfiguration ConvertToNative(DTDAnalyticsConfiguration config) { }

	public static DTDCustomEventParameters ConvertToNative(DTDCustomEventParameters parameters) { }

	public static DTDAccrualType ConvertToNative(DTDAccrualType accrualType) { }

	public static DTDStartProgressionEventParameters ConvertToNative(DTDStartProgressionEventParameters parameters) { }

	public static DTDFinishProgressionEventParameters ConvertToNative(DTDFinishProgressionEventParameters parameters) { }

	public static DTDSocialNetwork ConvertToNative(DTDSocialNetwork socialNetwork) { }

	public static DTDReferralProperty ConvertToNative(DTDReferralProperty referralProperty) { }

	public static IDictionary<DTDReferralProperty, String> ConvertToNative(IDictionary<DTDReferralProperty, String> referrerData) { }

}

