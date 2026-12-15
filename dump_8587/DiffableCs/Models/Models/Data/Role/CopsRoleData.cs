namespace Models.Data.Role;

public class CopsRoleData : CompositeData, IRoleData, IData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EntityMarkData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal EntityMarkData <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly LocationSecurityAlarmsData <SecurityAlarms>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MarksData<EntityMarkData> <VigilantNpcCallMapMarks>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly MapVehiclesData <MapCopVehicles>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly BollardsData <Bollards>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ChatMessagesData <Chat>k__BackingField; //Field offset: 0x40

	public BollardsData Bollards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatMessagesData Chat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MapVehiclesData MapCopVehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationSecurityAlarmsData SecurityAlarms
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MarksData<EntityMarkData> VigilantNpcCallMapMarks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopsRoleData(ReadOnlyEnum<LocationSecurityAlarmDescription> securityAlarmDescriptions, ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel, ReadOnlyEnum<LocationBollardDescription> locationBollardDescriptions) { }

	[CompilerGenerated]
	public BollardsData get_Bollards() { }

	[CompilerGenerated]
	public ChatMessagesData get_Chat() { }

	[CompilerGenerated]
	public MapVehiclesData get_MapCopVehicles() { }

	[CompilerGenerated]
	public LocationSecurityAlarmsData get_SecurityAlarms() { }

	[CompilerGenerated]
	public MarksData<EntityMarkData> get_VigilantNpcCallMapMarks() { }

}

