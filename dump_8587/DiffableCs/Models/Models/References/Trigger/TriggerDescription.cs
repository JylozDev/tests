namespace Models.References.Trigger;

[BinarySerializable]
public class TriggerDescription
{
	[CompilerGenerated]
	private readonly TriggerEventDescription <TriggerEvent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TriggerConditionDescription <Condition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TriggerActionDescription <Action>k__BackingField; //Field offset: 0x20

	public TriggerActionDescription Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TriggerConditionDescription Condition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TriggerEventDescription TriggerEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TriggerDescription(TriggerEventDescription triggerEvent, TriggerConditionDescription condition, TriggerActionDescription action) { }

	public LocationTriggerDescription Build(ITriggerContext context) { }

	[CompilerGenerated]
	public TriggerActionDescription get_Action() { }

	[CompilerGenerated]
	public TriggerConditionDescription get_Condition() { }

	[CompilerGenerated]
	public TriggerEventDescription get_TriggerEvent() { }

}

