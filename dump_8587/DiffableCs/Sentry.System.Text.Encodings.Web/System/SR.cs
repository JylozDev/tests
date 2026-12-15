namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys; //Field offset: 0x0
	private static ResourceManager s_resourceManager; //Field offset: 0x8

	internal static ResourceManager ResourceManager
	{
		internal get { } //Length: 269
	}

	internal static string TextEncoderDoesNotImplementMaxOutputCharsPerInputChar
	{
		internal get { } //Length: 83
	}

	private static SR() { }

	internal static string Format(string resourceFormat, object p1) { }

	internal static string Format(string resourceFormat, object p1, object p2) { }

	internal static string Format(string resourceFormat, object p1, object p2, object p3) { }

	internal static string Format(string resourceFormat, Object[] args) { }

	internal static string Format(IFormatProvider provider, string resourceFormat, object p1) { }

	internal static string Format(IFormatProvider provider, string resourceFormat, object p1, object p2) { }

	internal static string Format(IFormatProvider provider, string resourceFormat, object p1, object p2, object p3) { }

	internal static string Format(IFormatProvider provider, string resourceFormat, Object[] args) { }

	internal static ResourceManager get_ResourceManager() { }

	internal static string get_TextEncoderDoesNotImplementMaxOutputCharsPerInputChar() { }

	private static string GetResourceString(string resourceKey) { }

	private static string GetResourceString(string resourceKey, string defaultString) { }

	internal static bool UsingResourceKeys() { }

}

