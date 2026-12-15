namespace Game.Battle.Entities.Building;

public class LootNodeViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<LootNodeDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ActionTip>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <IsSmallTarget>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Optional")]
	private Switch <UnlockSwitch>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Optional")]
	private Event <OpenAfterUnlockEvent>k__BackingField; //Field offset: 0x38

	public private LocalizedString ActionTip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<LootNodeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsSmallTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenAfterUnlockEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch UnlockSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LootNodeViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ActionTip() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<LootNodeDescription> get_Identified() { }

	[CompilerGenerated]
	public bool get_IsSmallTarget() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public Event get_OpenAfterUnlockEvent() { }

	[CompilerGenerated]
	public Switch get_UnlockSwitch() { }

	[CompilerGenerated]
	private void set_ActionTip(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<LootNodeDescription> value) { }

	[CompilerGenerated]
	private void set_IsSmallTarget(bool value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_OpenAfterUnlockEvent(Event value) { }

	[CompilerGenerated]
	private void set_UnlockSwitch(Switch value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

