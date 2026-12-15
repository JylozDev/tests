namespace Models.Physics.PhysicsInertiaTensorCalculator;

public interface IPhysicsInertiaTensorCalculator
{

	public void AddShape(PhysicsShapesData data, ShapeType type, int id, in Vector3 translation, in Quaternion rotation) { }

	public void GetInvertedResult(float density, in Span<Single>& result) { }

	public void GetResult(float density, in Span<Single>& result) { }

	public void InitializeNewCalculation() { }

}

