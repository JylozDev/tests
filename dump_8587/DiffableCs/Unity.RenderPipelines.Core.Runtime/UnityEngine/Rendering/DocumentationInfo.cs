namespace UnityEngine.Rendering;

public class DocumentationInfo
{
	internal enum Location : int
	{
		Package = 0,
		Manual = 1,
	}

	[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False, Inherited = False)]
	[Conditional("UNITY_EDITOR")]
	internal sealed class SourceAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Location <Location>k__BackingField; //Field offset: 0x10

		public Location Location
		{
			[CompilerGenerated]
			 get { } //Length: 95
		}

		public SourceAttribute(Location location) { }

		[CompilerGenerated]
		public Location get_Location() { }

	}

	private const string fallbackVersion = "13.1"; //Field offset: 0x0
	private const string packageDocumentationUrl = "https://docs.unity3d.com/Packages/{0}@{1}/manual/"; //Field offset: 0x0
	private const string url = "https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}"; //Field offset: 0x0
	private const string k_ManualUrlFormat = "https://docs.unity3d.com/{0}/Documentation/Manual/{1}.html{2}"; //Field offset: 0x0
	private const string k_ManualFallbackUrlFormat = "https://docs.unity3d.com/Manual/{0}.html{1}"; //Field offset: 0x0

	public static string version
	{
		 get { } //Length: 44
	}

	public DocumentationInfo() { }

	public static string get_version() { }

	public static string GetDefaultPackageLink(string packageName, string packageVersion) { }

	public static string GetDefaultPackageLink(string packageName) { }

	public static string GetManualLink(string pageName, string pageHash = "") { }

	public static string GetPackageLink(string packageName, string packageVersion, string pageName) { }

	public static string GetPackageLink(string packageName, string packageVersion, string pageName, string pageHash) { }

	public static string GetPageLink(string packageName, string pageName) { }

	public static string GetPageLink(string packageName, string pageName, string pageHash) { }

}

