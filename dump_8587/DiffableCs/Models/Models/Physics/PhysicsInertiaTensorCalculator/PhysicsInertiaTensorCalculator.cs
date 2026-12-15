namespace Models.Physics.PhysicsInertiaTensorCalculator;

public class PhysicsInertiaTensorCalculator : IPhysicsInertiaTensorCalculator
{
	private readonly Single[] _totalInertiaTensorMatrix; //Field offset: 0x10

	public PhysicsInertiaTensorCalculator() { }

	public void AddShape(PhysicsShapesData data, ShapeType type, int id, in Vector3 translation, in Quaternion rotation) { }

	public void GetInvertedResult(float density, in Span<Single>& result) { }

	private void GetLocalBoxInertiaTensorMatrix(in BoxShapeData data, float volume, in Span<Single>& result) { }

	private void GetLocalHullInertiaTensorMatrix(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, float volume, in Span<Single>& result) { }

	private void GetLocalRoundedBoxInertiaTensorMatrix(in RoundedBoxShapeData data, float volume, in Span<Single>& result) { }

	private void GetLocalShapeInertiaTensorMatrix(PhysicsShapesData data, ShapeType type, int id, float volume, in Span<Single>& result) { }

	public void GetResult(float density, in Span<Single>& result) { }

	public override void InitializeNewCalculation() { }

	private override void Models.Physics.PhysicsInertiaTensorCalculator.IPhysicsInertiaTensorCalculator.AddShape(PhysicsShapesData data, ShapeType type, int id, in Vector3 translation, in Quaternion rotation) { }

	private override void Models.Physics.PhysicsInertiaTensorCalculator.IPhysicsInertiaTensorCalculator.GetInvertedResult(float density, in Span<Single>& result) { }

	private override void Models.Physics.PhysicsInertiaTensorCalculator.IPhysicsInertiaTensorCalculator.GetResult(float density, in Span<Single>& result) { }

}

