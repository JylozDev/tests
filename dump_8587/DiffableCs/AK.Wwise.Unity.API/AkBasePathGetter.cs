//Type is in global namespace

public class AkBasePathGetter
{
	internal sealed class CustomPlatformNameGetter : MulticastDelegate
	{

		public CustomPlatformNameGetter(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ref string platformName, AsyncCallback callback, object object) { }

		public override void EndInvoke(ref string platformName, IAsyncResult result) { }

		public override void Invoke(ref string platformName) { }

	}

	public static CustomPlatformNameGetter GetCustomPlatformName; //Field offset: 0x0
	private const string DecodedBankFolder = "DecodedBanks"; //Field offset: 0x0
	public static readonly string DefaultBasePath; //Field offset: 0x8
	private static bool LogWarnings_Internal; //Field offset: 0x10
	private static AkBasePathGetter Instance; //Field offset: 0x18
	private static string DefaultPlatformName; //Field offset: 0x20
	[CompilerGenerated]
	private string <SoundBankBasePath>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <PersistentDataPath>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DecodedBankFullPath>k__BackingField; //Field offset: 0x20

	public private string DecodedBankFullPath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public static bool LogWarnings
	{
		 get { } //Length: 79
		 set { } //Length: 84
	}

	public private string PersistentDataPath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string SoundBankBasePath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static AkBasePathGetter() { }

	public AkBasePathGetter() { }

	public static void AdjustFullBasePathForPlatform(ref string fullBasePath) { }

	public void EvaluateGamePaths() { }

	public static AkBasePathGetter Get() { }

	[CompilerGenerated]
	public string get_DecodedBankFullPath() { }

	public static bool get_LogWarnings() { }

	[CompilerGenerated]
	public string get_PersistentDataPath() { }

	[CompilerGenerated]
	public string get_SoundBankBasePath() { }

	public static string GetDecodedBankPath() { }

	public static string GetPersistentDataPath() { }

	public static string GetPlatformBasePath() { }

	public static string GetPlatformName() { }

	public static bool InitBankExists(string tempSoundBankBasePath) { }

	[CompilerGenerated]
	private void set_DecodedBankFullPath(string value) { }

	public static void set_LogWarnings(bool value) { }

	[CompilerGenerated]
	private void set_PersistentDataPath(string value) { }

	[CompilerGenerated]
	private void set_SoundBankBasePath(string value) { }

}

