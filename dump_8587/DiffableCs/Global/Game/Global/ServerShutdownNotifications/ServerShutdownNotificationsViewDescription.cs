namespace Game.Global.ServerShutdownNotifications;

[CreateAssetMenu(fileName = "ServerShutdownNotifications", menuName = "ScriptableObjects/ViewDescription/ServerShutdownNotificationsDescription", order = 0)]
public class ServerShutdownNotificationsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Int64> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <OnAfterDeserialize>b__19_0(long a, long b) { }

	}

	internal struct DeltaTime
	{
		[TimestampToDateTime]
		public long Time; //Field offset: 0x0

	}

	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <HoursLocalizedString>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <MinutesLocalizedString>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SecondsLocalizedString>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private List<DeltaTime> _deltaTimes; //Field offset: 0x30
	[CompilerGenerated]
	private IReadOnlyList<Int64> <DeltaTimesForNotification>k__BackingField; //Field offset: 0x38
	[TimestampToDateTime]
	public long NotificationDuration; //Field offset: 0x40

	public private IReadOnlyList<Int64> DeltaTimesForNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString HoursLocalizedString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString MinutesLocalizedString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SecondsLocalizedString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ServerShutdownNotificationsViewDescription() { }

	[CompilerGenerated]
	public IReadOnlyList<Int64> get_DeltaTimesForNotification() { }

	[CompilerGenerated]
	public LocalizedString get_HoursLocalizedString() { }

	[CompilerGenerated]
	public LocalizedString get_MinutesLocalizedString() { }

	[CompilerGenerated]
	public LocalizedString get_SecondsLocalizedString() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_DeltaTimesForNotification(IReadOnlyList<Int64> value) { }

	[CompilerGenerated]
	private void set_HoursLocalizedString(LocalizedString value) { }

	[CompilerGenerated]
	private void set_MinutesLocalizedString(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SecondsLocalizedString(LocalizedString value) { }

}

