namespace Models.References.Character.Customizer;

public class VehicleComputedConfig
{
	private readonly Dictionary<CarSlotDescription, HashSet`1<CarDescription>> _carsBySlot; //Field offset: 0x10
	private readonly Dictionary<HelicopterSlotDescription, HashSet`1<HelicopterDescription>> _helicoptersBySlot; //Field offset: 0x18
	private readonly HashSet<CarDescription> _emptyCars; //Field offset: 0x20
	private readonly HashSet<HelicopterDescription> _emptyHelicopters; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <NotFreeCarsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <NotFreeHelicoptersCount>k__BackingField; //Field offset: 0x34

	public int NotFreeCarsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int NotFreeHelicoptersCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VehicleComputedConfig(References references) { }

	[CompilerGenerated]
	public int get_NotFreeCarsCount() { }

	[CompilerGenerated]
	public int get_NotFreeHelicoptersCount() { }

	public HashSet<CarDescription> GetCarsBySlot(CarSlotDescription carSlotDescription) { }

	public HashSet<HelicopterDescription> GetHelicoptersBySlot(HelicopterSlotDescription helicopterSlotDescription) { }

}

