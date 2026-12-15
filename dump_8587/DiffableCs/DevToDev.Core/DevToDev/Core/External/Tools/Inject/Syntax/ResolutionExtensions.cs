namespace DevToDev.Core.External.Tools.Inject.Syntax;

[Extension]
internal static class ResolutionExtensions
{

	[Extension]
	public static T Get(IResolutionRoot root, string key = null) { }

	[Extension]
	public static T Get(IResolutionRoot root, Action<T> configurator, string key = null) { }

	[Extension]
	public static T TryGet(IResolutionRoot root, string key = null) { }

	[Extension]
	public static T TryGet(IResolutionRoot root, Action<T> configurator, string key = null) { }

	[Extension]
	private static T TryGet(IResolutionRoot root, Type type, string key) { }

}

