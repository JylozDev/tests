namespace Game.Battle.Entities.SafeDoor;

[CreateAssetMenu(fileName = "SafeDoorViewDescription", menuName = "ScriptableObjects/ViewDescription/SafeDoorViewDescription")]
public class SafeDoorViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private bool <IsShowSafeDoorUnlockInProcessNotification>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private bool <IsShowSafeDoorUnlockedNotification>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private LocalizedString <SafeDoorTargetName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <DrillTargetName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClosePanelTargetName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private int <CompleteDrillDelay>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <SqrDrillShowOverlayDistance>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Event <OpenEvent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseEvent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Event <DrillEvent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Event <SetEvent>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <StartRemoveEvent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Event <FinishRemoveEvent>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Event <ClosePanelLoopEvent>k__BackingField; //Field offset: 0x70

	public private Event CloseEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ClosePanelLoopEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ClosePanelTargetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int CompleteDrillDelay
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Event DrillEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString DrillTargetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event FinishRemoveEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsShowSafeDoorUnlockedNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsShowSafeDoorUnlockInProcessNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Event OpenEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SafeDoorTargetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SetEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float SqrDrillShowOverlayDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Event StartRemoveEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SafeDoorViewDescription() { }

	[CompilerGenerated]
	public Event get_CloseEvent() { }

	[CompilerGenerated]
	public Event get_ClosePanelLoopEvent() { }

	[CompilerGenerated]
	public LocalizedString get_ClosePanelTargetName() { }

	[CompilerGenerated]
	public int get_CompleteDrillDelay() { }

	[CompilerGenerated]
	public Event get_DrillEvent() { }

	[CompilerGenerated]
	public LocalizedString get_DrillTargetName() { }

	[CompilerGenerated]
	public Event get_FinishRemoveEvent() { }

	[CompilerGenerated]
	public bool get_IsShowSafeDoorUnlockedNotification() { }

	[CompilerGenerated]
	public bool get_IsShowSafeDoorUnlockInProcessNotification() { }

	[CompilerGenerated]
	public Event get_OpenEvent() { }

	[CompilerGenerated]
	public LocalizedString get_SafeDoorTargetName() { }

	[CompilerGenerated]
	public Event get_SetEvent() { }

	[CompilerGenerated]
	public float get_SqrDrillShowOverlayDistance() { }

	[CompilerGenerated]
	public Event get_StartRemoveEvent() { }

	[CompilerGenerated]
	private void set_CloseEvent(Event value) { }

	[CompilerGenerated]
	private void set_ClosePanelLoopEvent(Event value) { }

	[CompilerGenerated]
	private void set_ClosePanelTargetName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_CompleteDrillDelay(int value) { }

	[CompilerGenerated]
	private void set_DrillEvent(Event value) { }

	[CompilerGenerated]
	private void set_DrillTargetName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_FinishRemoveEvent(Event value) { }

	[CompilerGenerated]
	private void set_IsShowSafeDoorUnlockedNotification(bool value) { }

	[CompilerGenerated]
	private void set_IsShowSafeDoorUnlockInProcessNotification(bool value) { }

	[CompilerGenerated]
	private void set_OpenEvent(Event value) { }

	[CompilerGenerated]
	private void set_SafeDoorTargetName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SetEvent(Event value) { }

	[CompilerGenerated]
	private void set_SqrDrillShowOverlayDistance(float value) { }

	[CompilerGenerated]
	private void set_StartRemoveEvent(Event value) { }

}

