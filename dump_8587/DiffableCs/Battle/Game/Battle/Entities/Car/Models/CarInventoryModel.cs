namespace Game.Battle.Entities.Car.Models;

public class CarInventoryModel
{
	private readonly IPrimitiveModel<Boolean> _hasCargo; //Field offset: 0x10
	private readonly IPrimitiveModel<Boolean> _hasFreeCargoSlot; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CarDescription <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsRented>k__BackingField; //Field offset: 0x30

	public CarDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasCargo
	{
		 get { } //Length: 70
	}

	public bool HasFreeCargoSlot
	{
		 get { } //Length: 70
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsRented
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarInventoryModel(int carId, CarDescription description, IPrimitiveModel<Boolean> hasCargo, IPrimitiveModel<Boolean> hasFreeCargoSlot, bool isRented) { }

	[CompilerGenerated]
	public CarDescription get_Description() { }

	public bool get_HasCargo() { }

	public bool get_HasFreeCargoSlot() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public bool get_IsRented() { }

}

