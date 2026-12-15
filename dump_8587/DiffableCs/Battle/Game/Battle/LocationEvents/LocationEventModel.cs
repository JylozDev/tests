namespace Game.Battle.LocationEvents;

public class LocationEventModel
{
	internal class LocationEventMarkerPositionModel
	{
		[CompilerGenerated]
		private Vector3 <Position>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private bool <IsCargoPosition>k__BackingField; //Field offset: 0x1C

		public private bool IsCargoPosition
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private Vector3 Position
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public LocationEventMarkerPositionModel(Vector3 position, bool isCargoPosition) { }

		[CompilerGenerated]
		public bool get_IsCargoPosition() { }

		[CompilerGenerated]
		public Vector3 get_Position() { }

		[CompilerGenerated]
		private void set_IsCargoPosition(bool value) { }

		[CompilerGenerated]
		private void set_Position(Vector3 value) { }

	}

	[CompilerGenerated]
	private bool <HasEvent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private LocationEventDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private PlayerRoleDescription <PlayerRole>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <StartEventTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <EndEventTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <EndPrepareTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private List<LocationEventMarkerPositionModel> <EventPositions>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private MapMarkerType <Marker>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private LocationBuildingDescription <BuildingOwnerDescription>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <CreateStartNotification>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private int <EntityId>k__BackingField; //Field offset: 0x5C

	public LocationBuildingDescription BuildingOwnerDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool CreateStartNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private LocationEventDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long EndEventTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private long EndPrepareTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<LocationEventMarkerPositionModel> EventPositions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private bool HasEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MapMarkerType Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PlayerRoleDescription PlayerRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long StartEventTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public LocationEventModel() { }

	public void ClearEvent() { }

	[CompilerGenerated]
	public LocationBuildingDescription get_BuildingOwnerDescription() { }

	[CompilerGenerated]
	public bool get_CreateStartNotification() { }

	[CompilerGenerated]
	public LocationEventDescription get_Description() { }

	[CompilerGenerated]
	public long get_EndEventTime() { }

	[CompilerGenerated]
	public long get_EndPrepareTime() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public List<LocationEventMarkerPositionModel> get_EventPositions() { }

	[CompilerGenerated]
	public bool get_HasEvent() { }

	[CompilerGenerated]
	public MapMarkerType get_Marker() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_PlayerRole() { }

	[CompilerGenerated]
	public long get_StartEventTime() { }

	[CompilerGenerated]
	public void set_BuildingOwnerDescription(LocationBuildingDescription value) { }

	[CompilerGenerated]
	public void set_CreateStartNotification(bool value) { }

	[CompilerGenerated]
	private void set_Description(LocationEventDescription value) { }

	[CompilerGenerated]
	private void set_EndEventTime(long value) { }

	[CompilerGenerated]
	private void set_EndPrepareTime(long value) { }

	[CompilerGenerated]
	public void set_EntityId(int value) { }

	[CompilerGenerated]
	public void set_EventPositions(List<LocationEventMarkerPositionModel> value) { }

	[CompilerGenerated]
	private void set_HasEvent(bool value) { }

	[CompilerGenerated]
	private void set_Marker(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_PlayerRole(PlayerRoleDescription value) { }

	[CompilerGenerated]
	private void set_StartEventTime(long value) { }

	public void SetEvent(LocationEventDescription description, PlayerRoleDescription playerRole, MapMarkerType marker, long startEventTime, long endPrepareTime, long endEventTime) { }

}

