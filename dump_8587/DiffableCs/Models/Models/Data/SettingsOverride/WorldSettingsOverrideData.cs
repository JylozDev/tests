namespace Models.Data.SettingsOverride;

public class WorldSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CarDescription, CarSettingsOverrideData> <>9__0_0; //Field offset: 0x8
		public static Func<HelicopterDescription, HelicopterSettingsOverrideData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal CarSettingsOverrideData <.ctor>b__0_0(CarDescription _) { }

		internal HelicopterSettingsOverrideData <.ctor>b__0_1(HelicopterDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<CarDescription, CarSettingsOverrideData> <Cars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<HelicopterDescription, HelicopterSettingsOverrideData> <Helicopters>k__BackingField; //Field offset: 0x28

	public ReferenceMapData<CarDescription, CarSettingsOverrideData> Cars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<HelicopterDescription, HelicopterSettingsOverrideData> Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WorldSettingsOverrideData() { }

	[CompilerGenerated]
	public ReferenceMapData<CarDescription, CarSettingsOverrideData> get_Cars() { }

	[CompilerGenerated]
	public ReferenceMapData<HelicopterDescription, HelicopterSettingsOverrideData> get_Helicopters() { }

}

