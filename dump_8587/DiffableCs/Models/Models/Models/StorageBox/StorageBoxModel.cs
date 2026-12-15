namespace Models.Models.StorageBox;

public class StorageBoxModel
{
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <StorageBoxOpenedModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly StorageSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DescriptionModel<LocationStorageDescription> <DescriptionModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly StorageBoxInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly StorageBoxDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BreachStateEntityModel <BreachStateEntityModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x48

	public BreachStateEntityModel BreachStateEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DescriptionModel<LocationStorageDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractableObjectOpenedModel StorageBoxOpenedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxModel(StorageSlotDescription slotDescription, StorageBoxData data) { }

	[CompilerGenerated]
	public BreachStateEntityModel get_BreachStateEntityModel() { }

	[CompilerGenerated]
	public DescriptionModel<LocationStorageDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public StorageBoxDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public StorageBoxInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public StorageSlotDescription get_SlotDescription() { }

	[CompilerGenerated]
	public InteractableObjectOpenedModel get_StorageBoxOpenedModel() { }

}

