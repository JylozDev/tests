namespace Models.Models.LootModel;

public interface ILootModel
{

	public IPrimitiveModel<CharacterBagDescription> BagDescription
	{
		 get { } //Length: 0
	}

	public int Id
	{
		 get { } //Length: 0
	}

	public IPositionModel InteractPositionModel
	{
		 get { } //Length: 0
	}

	public bool LootChanged
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public PhysicsAwakeObserverModel PhysicsAwakeObserver
	{
		 get { } //Length: 0
	}

	public ISimpleDotPhysicsSourceModel PhysicsSource
	{
		 get { } //Length: 0
	}

	public ISimpleDotPhysicsStateModel PhysicsState
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<PlayerRoleDescription> Role
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Int32> SpawnTickIndex
	{
		 get { } //Length: 0
	}

	public ITransformModel Transform
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<CharacterBagDescription> get_BagDescription() { }

	public int get_Id() { }

	public IPositionModel get_InteractPositionModel() { }

	public bool get_LootChanged() { }

	public PhysicsAwakeObserverModel get_PhysicsAwakeObserver() { }

	public ISimpleDotPhysicsSourceModel get_PhysicsSource() { }

	public ISimpleDotPhysicsStateModel get_PhysicsState() { }

	public IPrimitiveModel<PlayerRoleDescription> get_Role() { }

	public IPrimitiveModel<Int32> get_SpawnTickIndex() { }

	public ITransformModel get_Transform() { }

	public void set_LootChanged(bool value) { }

}

