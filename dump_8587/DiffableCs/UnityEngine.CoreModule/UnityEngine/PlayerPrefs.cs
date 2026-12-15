namespace UnityEngine;

[NativeHeader("Runtime/Utilities/PlayerPrefs.h")]
public class PlayerPrefs
{

	public static string GetString(string key, string defaultValue) { }

	public static string GetString(string key) { }

	private static void GetString_Injected(ref ManagedSpanWrapper key, ref ManagedSpanWrapper defaultValue, out ManagedSpanWrapper ret) { }

	public static bool HasKey(string key) { }

	private static bool HasKey_Injected(ref ManagedSpanWrapper key) { }

	public static void SetString(string key, string value) { }

	[NativeMethod("SetString")]
	private static bool TrySetSetString(string key, string value) { }

	private static bool TrySetSetString_Injected(ref ManagedSpanWrapper key, ref ManagedSpanWrapper value) { }

}

