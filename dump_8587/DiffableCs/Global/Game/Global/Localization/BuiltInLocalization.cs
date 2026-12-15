namespace Game.Global.Localization;

[CreateAssetMenu(fileName = "BuiltInLocalization", menuName = "ScriptableObjects/Localizations/BuiltInLocalization")]
public class BuiltInLocalization : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private static LocalizedString <Missing>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private LocalizedString _missing; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ErrorOutdatedVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ErrorServerConnectionLost>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ErrorLoggedInOnAnotherDevice>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SomethingWentWrong>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ErrorContentLoading>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ErrorAccount>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <JoinRealmUsersCountReachedCapError>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EosLocalization <EosLocalization>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private AntiCheatLocalization <AntiCheatLocalization>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private HardwareWarningLocalization <HardwareWarningLocalization>k__BackingField; //Field offset: 0x68

	public private AntiCheatLocalization AntiCheatLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EosLocalization EosLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ErrorAccount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ErrorContentLoading
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ErrorLoggedInOnAnotherDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ErrorOutdatedVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ErrorServerConnectionLost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HardwareWarningLocalization HardwareWarningLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString JoinRealmUsersCountReachedCapError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private static LocalizedString Missing
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public private LocalizedString SomethingWentWrong
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuiltInLocalization() { }

	[CompilerGenerated]
	public AntiCheatLocalization get_AntiCheatLocalization() { }

	[CompilerGenerated]
	public EosLocalization get_EosLocalization() { }

	[CompilerGenerated]
	public LocalizedString get_ErrorAccount() { }

	[CompilerGenerated]
	public LocalizedString get_ErrorContentLoading() { }

	[CompilerGenerated]
	public LocalizedString get_ErrorLoggedInOnAnotherDevice() { }

	[CompilerGenerated]
	public LocalizedString get_ErrorOutdatedVersion() { }

	[CompilerGenerated]
	public LocalizedString get_ErrorServerConnectionLost() { }

	[CompilerGenerated]
	public HardwareWarningLocalization get_HardwareWarningLocalization() { }

	[CompilerGenerated]
	public LocalizedString get_JoinRealmUsersCountReachedCapError() { }

	[CompilerGenerated]
	public static LocalizedString get_Missing() { }

	[CompilerGenerated]
	public LocalizedString get_SomethingWentWrong() { }

	[CompilerGenerated]
	private void set_AntiCheatLocalization(AntiCheatLocalization value) { }

	[CompilerGenerated]
	private void set_EosLocalization(EosLocalization value) { }

	[CompilerGenerated]
	private void set_ErrorAccount(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ErrorContentLoading(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ErrorLoggedInOnAnotherDevice(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ErrorOutdatedVersion(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ErrorServerConnectionLost(LocalizedString value) { }

	[CompilerGenerated]
	private void set_HardwareWarningLocalization(HardwareWarningLocalization value) { }

	[CompilerGenerated]
	private void set_JoinRealmUsersCountReachedCapError(LocalizedString value) { }

	[CompilerGenerated]
	private static void set_Missing(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SomethingWentWrong(LocalizedString value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

