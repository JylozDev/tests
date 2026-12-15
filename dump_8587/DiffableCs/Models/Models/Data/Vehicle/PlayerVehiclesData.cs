namespace Models.Data.Vehicle;

public class PlayerVehiclesData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReadOnlyEnum<CarDescription> carDescriptions; //Field offset: 0x10
		public ReadOnlyEnum<HelicopterDescription> helicopterDescriptions; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal IPrimitiveData<CarDescription> <.ctor>b__0(CarSlotDescription _) { }

		internal IPrimitiveData<HelicopterDescription> <.ctor>b__1(HelicopterSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly SetData<CarDescription> <OwnedCars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SetData<HelicopterDescription> <OwnedHelicopters>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<CarSlotDescription, IPrimitiveData`1<CarDescription>> <SelectedCars>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<HelicopterSlotDescription, IPrimitiveData`1<HelicopterDescription>> <SelectedHelicopters>k__BackingField; //Field offset: 0x38

	public SetData<CarDescription> OwnedCars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<HelicopterDescription> OwnedHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CarSlotDescription, IPrimitiveData`1<CarDescription>> SelectedCars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData`1<HelicopterDescription>> SelectedHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerVehiclesData() { }

	[CompilerGenerated]
	public SetData<CarDescription> get_OwnedCars() { }

	[CompilerGenerated]
	public SetData<HelicopterDescription> get_OwnedHelicopters() { }

	[CompilerGenerated]
	public ReferenceMapData<CarSlotDescription, IPrimitiveData`1<CarDescription>> get_SelectedCars() { }

	[CompilerGenerated]
	public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData`1<HelicopterDescription>> get_SelectedHelicopters() { }

}

