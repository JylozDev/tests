namespace Game.Battle.Trunk.Cargo;

public class SelectedCargoModel
{
	[CompilerGenerated]
	private CargoDescription <Cargo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector2 <Size>k__BackingField; //Field offset: 0x18

	public private CargoDescription Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 Size
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public SelectedCargoModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public CargoDescription get_Cargo() { }

	[CompilerGenerated]
	public Vector2 get_Size() { }

	[CompilerGenerated]
	private void set_Cargo(CargoDescription value) { }

	[CompilerGenerated]
	private void set_Size(Vector2 value) { }

	public void SetCargo(CargoDescription cargo, Vector2 size) { }

}

