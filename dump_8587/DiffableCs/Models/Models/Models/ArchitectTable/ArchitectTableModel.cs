namespace Models.Models.ArchitectTable;

public class ArchitectTableModel
{
	[CompilerGenerated]
	private readonly ArchitectTableDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ArchitectTableInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ArchitectTableDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x28

	public ArchitectTableDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ArchitectTableDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		 get { } //Length: 26
	}

	public ArchitectTableInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ArchitectTableModel(ArchitectTableDescription description) { }

	[CompilerGenerated]
	public ArchitectTableDescription get_Description() { }

	[CompilerGenerated]
	public ArchitectTableDestroyModel get_DestroyModel() { }

	public int get_Id() { }

	[CompilerGenerated]
	public ArchitectTableInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

}

