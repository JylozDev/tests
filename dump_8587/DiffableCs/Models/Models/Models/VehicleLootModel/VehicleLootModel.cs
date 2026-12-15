namespace Models.Models.VehicleLootModel;

public class VehicleLootModel : IVehicleLootModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <SpawnTickIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ITransformModel <Transform>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <LootChanged>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ISimpleDotPhysicsSourceModel <PhysicsSource>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ISimpleDotPhysicsStateModel <PhysicsState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PhysicsAwakeObserverModel <PhysicsAwakeObserver>k__BackingField; //Field offset: 0x50

	public override IPrimitiveModel<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public override IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool LootChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override PhysicsAwakeObserverModel PhysicsAwakeObserver
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ISimpleDotPhysicsSourceModel PhysicsSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ISimpleDotPhysicsStateModel PhysicsState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Int32> SpawnTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ITransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleLootModel(int id, VehicleLootData data) { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public override int get_Id() { }

	[CompilerGenerated]
	public override IPositionModel get_InteractPositionModel() { }

	[CompilerGenerated]
	public override bool get_LootChanged() { }

	[CompilerGenerated]
	public override PhysicsAwakeObserverModel get_PhysicsAwakeObserver() { }

	[CompilerGenerated]
	public override ISimpleDotPhysicsSourceModel get_PhysicsSource() { }

	[CompilerGenerated]
	public override ISimpleDotPhysicsStateModel get_PhysicsState() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Int32> get_SpawnTickIndex() { }

	[CompilerGenerated]
	public override ITransformModel get_Transform() { }

	[CompilerGenerated]
	public override void set_LootChanged(bool value) { }

}

