namespace Models.References.Trigger;

[Extension]
public static class TriggerConditionDescriptionAndConditionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<TriggerConditionDescription> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteTriggerConditionDescriptionAndCondition>b__0_0(IBinaryWriteStream stream1, TriggerConditionDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadTriggerConditionDescriptionAndCondition>b__0(IBinaryReadStream stream1, out TriggerConditionDescription value1) { }

	}


	[Extension]
	public static bool TryReadTriggerConditionDescriptionAndCondition(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out AndCondition value0) { }

	[Extension]
	public static void WriteTriggerConditionDescriptionAndCondition(IBinaryWriteStream stream0, AndCondition value) { }

}

