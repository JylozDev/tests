namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleCollidersDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly TransformHitBoxDescription <TransformHitBoxDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CompoundShape <CollidersShapeRelativeToPivot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxLocalPositionRelativeToPivot>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxSize>k__BackingField; //Field offset: 0x3C
	private CollidersDescription _garageSlotColliders; //Field offset: 0x48

	public Vector3 BoundingBoxLocalPositionRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 BoundingBoxSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public CompoundShape CollidersShapeRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollidersDescription GarageSlotColliders
	{
		 get { } //Length: 63
	}

	public TransformHitBoxDescription TransformHitBoxDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleCollidersDescription(string id, int index, TransformHitBoxDescription transformHitBoxDescription, CompoundShape collidersShapeRelativeToPivot, in Vector3 boundingBoxLocalPositionRelativeToPivot, in Vector3 boundingBoxSize) { }

	private CollidersDescription CalculateGarageSlotColliders() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxLocalPositionRelativeToPivot() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxSize() { }

	[CompilerGenerated]
	public CompoundShape get_CollidersShapeRelativeToPivot() { }

	public CollidersDescription get_GarageSlotColliders() { }

	[CompilerGenerated]
	public TransformHitBoxDescription get_TransformHitBoxDescription() { }

}

