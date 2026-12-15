namespace Models.Data;

public class CargoInventoryData : ReferenceMapData<CargoInventorySlotDescription, CargoData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CargoInventorySlotDescription, CargoData> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal CargoData <.ctor>b__3_0(CargoInventorySlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly CargoInventoryDescription <Description>k__BackingField; //Field offset: 0x28

	public CargoInventoryDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryData(CargoInventoryDescription description) { }

	[CompilerGenerated]
	public CargoInventoryDescription get_Description() { }

}

