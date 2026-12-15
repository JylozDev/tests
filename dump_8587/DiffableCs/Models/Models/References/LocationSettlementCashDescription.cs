namespace Models.References;

[BinarySerializable]
public class LocationSettlementCashDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <TaxEntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <ConquestEntityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <CashPoint>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Vector3 <TaxPoint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <ConquestPoint>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <TaxInteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <ConquestInteractIgnoreStaticBodies>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly InteractDescription <TaxInteractDescription>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly InteractDescription <ConquestInteractDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly InteractDescription <CashInteractDescription>k__BackingField; //Field offset: 0x68

	public InteractDescription CashInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 CashPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int ConquestEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InteractDescription ConquestInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> ConquestInteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 ConquestPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int TaxEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InteractDescription TaxInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> TaxInteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 TaxPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationSettlementCashDescription(int entityId, int taxEntityId, int conquestEntityId, Vector3 cashPoint, Vector3 taxPoint, Vector3 conquestPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> taxInteractIgnoreStaticBodies, HashSet<PhysicsBodyId> conquestInteractIgnoreStaticBodies, InteractDescription taxInteractDescription, InteractDescription conquestInteractDescription, InteractDescription cashInteractDescription) { }

	[CompilerGenerated]
	public InteractDescription get_CashInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_CashPoint() { }

	[CompilerGenerated]
	public int get_ConquestEntityId() { }

	[CompilerGenerated]
	public InteractDescription get_ConquestInteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_ConquestInteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_ConquestPoint() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public int get_TaxEntityId() { }

	[CompilerGenerated]
	public InteractDescription get_TaxInteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_TaxInteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_TaxPoint() { }

}

