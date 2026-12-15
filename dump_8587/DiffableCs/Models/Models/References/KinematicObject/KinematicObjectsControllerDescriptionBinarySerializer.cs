namespace Models.References.KinematicObject;

[Extension]
public static class KinematicObjectsControllerDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<KinematicObjectDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<KinematicObjectMovementDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<Int32> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<DamageZoneDescription> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<KinematicObjectMovementStateDescription> <>9__0_4; //Field offset: 0x28
		public static ItemReadDelegate<KinematicObjectDescription> <>9__1_0; //Field offset: 0x30
		public static ItemReadDelegate<KinematicObjectMovementDescription> <>9__1_1; //Field offset: 0x38
		public static ItemReadDelegate<Int32> <>9__1_2; //Field offset: 0x40
		public static Func<Func`1<KinematicObjectMovementStateDescription>, KinematicObjectMovementStateDescription> <>9__2_2; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadKinematicObjectsControllerDescription>b__1_0(IBinaryReadStream stream1, out KinematicObjectDescription value1) { }

		internal bool <TryReadKinematicObjectsControllerDescription>b__1_1(IBinaryReadStream stream1, out KinematicObjectMovementDescription value1) { }

		internal bool <TryReadKinematicObjectsControllerDescription>b__1_2(IBinaryReadStream stream1, out int key1) { }

		internal KinematicObjectMovementStateDescription <TryReadLazy>b__2_2(Func<KinematicObjectMovementStateDescription> value1) { }

		internal void <WriteKinematicObjectsControllerDescription>b__0_0(IBinaryWriteStream stream1, KinematicObjectDescription value1) { }

		internal void <WriteKinematicObjectsControllerDescription>b__0_1(IBinaryWriteStream stream1, KinematicObjectMovementDescription value1) { }

		internal void <WriteKinematicObjectsControllerDescription>b__0_2(IBinaryWriteStream stream1, int key1) { }

		internal void <WriteKinematicObjectsControllerDescription>b__0_3(IBinaryWriteStream stream1, DamageZoneDescription value1) { }

		internal void <WriteKinematicObjectsControllerDescription>b__0_4(IBinaryWriteStream stream1, KinematicObjectMovementStateDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadKinematicObjectsControllerDescription>b__3(IBinaryReadStream stream1, out DamageZoneDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum; //Field offset: 0x10
		public HashSet<Func`1<KinematicObjectMovementStateDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<KinematicObjectMovementStateDescription>& value1) { }

		internal HashSet<KinematicObjectMovementStateDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadKinematicObjectsControllerDescription(IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out KinematicObjectsControllerDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out Lazy<HashSet`1<KinematicObjectMovementStateDescription>>& value0) { }

	[Extension]
	public static void WriteKinematicObjectsControllerDescription(IBinaryWriteStream stream0, KinematicObjectsControllerDescription value) { }

}

