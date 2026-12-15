namespace Game.Global.PlayerPrefsFile;

public class PlayerPrefsPresentationData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CarSlotDescription, IPrimitiveData`1<Boolean>> <>9__18_0; //Field offset: 0x8
		public static Func<HelicopterSlotDescription, IPrimitiveData`1<Boolean>> <>9__18_1; //Field offset: 0x10
		public static Func<MainBuildingDescription, IPrimitiveData`1<Boolean>> <>9__18_2; //Field offset: 0x18
		public static Func<OutbuildingDescription, IPrimitiveData`1<Boolean>> <>9__18_3; //Field offset: 0x20
		public static Func<CompoundWallDescription, IPrimitiveData`1<Boolean>> <>9__18_4; //Field offset: 0x28
		public static Func<LocationDescription, IPrimitiveData`1<Boolean>> <>9__18_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Boolean> <.ctor>b__18_0(CarSlotDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__18_1(HelicopterSlotDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__18_2(MainBuildingDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__18_3(OutbuildingDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__18_4(CompoundWallDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__18_5(LocationDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<CarSlotDescription, IPrimitiveData`1<Boolean>> <PresentedCars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<HelicopterSlotDescription, IPrimitiveData`1<Boolean>> <PresentedHelicopters>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<MainBuildingDescription, IPrimitiveData`1<Boolean>> <PresentedMainBuildings>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingDescription, IPrimitiveData`1<Boolean>> <PresentedOutbuildings>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<CompoundWallDescription, IPrimitiveData`1<Boolean>> <PresentedCompoundWalls>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationDescription, IPrimitiveData`1<Boolean>> <PresentedLocations>k__BackingField; //Field offset: 0x48

	public ReferenceMapData<CarSlotDescription, IPrimitiveData`1<Boolean>> PresentedCars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CompoundWallDescription, IPrimitiveData`1<Boolean>> PresentedCompoundWalls
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData`1<Boolean>> PresentedHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<LocationDescription, IPrimitiveData`1<Boolean>> PresentedLocations
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<MainBuildingDescription, IPrimitiveData`1<Boolean>> PresentedMainBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingDescription, IPrimitiveData`1<Boolean>> PresentedOutbuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerPrefsPresentationData() { }

	[CompilerGenerated]
	public ReferenceMapData<CarSlotDescription, IPrimitiveData`1<Boolean>> get_PresentedCars() { }

	[CompilerGenerated]
	public ReferenceMapData<CompoundWallDescription, IPrimitiveData`1<Boolean>> get_PresentedCompoundWalls() { }

	[CompilerGenerated]
	public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData`1<Boolean>> get_PresentedHelicopters() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationDescription, IPrimitiveData`1<Boolean>> get_PresentedLocations() { }

	[CompilerGenerated]
	public ReferenceMapData<MainBuildingDescription, IPrimitiveData`1<Boolean>> get_PresentedMainBuildings() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingDescription, IPrimitiveData`1<Boolean>> get_PresentedOutbuildings() { }

}

