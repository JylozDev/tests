namespace Models.Models.VehicleTransform;

public class VehicleTransformModel : IPositionModel
{
	private readonly IPrimitiveData<Vector3> _position; //Field offset: 0x10
	private readonly IPrimitiveData<Vector4> _orientation; //Field offset: 0x18
	private readonly Vector3 _centerOfMassToPivotOffsetInLocalSpace; //Field offset: 0x20
	private readonly Vector3 _pivotToCenterOfMassOffsetInLocalSpace; //Field offset: 0x2C
	private Vector3 _centerOfMassPosition; //Field offset: 0x38
	private Quaternion _centerOfMassOrientation; //Field offset: 0x44
	private Vector3 _centerOfMassPivotBasedPosition; //Field offset: 0x54
	private Vector4 _centerOfMassPivotBasedOrientationAsVector4; //Field offset: 0x60

	public Quaternion CenterOfMassOrientation
	{
		 get { } //Length: 61
	}

	public Vector4 CenterOfMassOrientationAsVector4
	{
		 get { } //Length: 120
	}

	public Vector3 CenterOfMassPosition
	{
		 get { } //Length: 69
	}

	public Quaternion PivotWorldOrientation
	{
		 get { } //Length: 260
	}

	public Vector4 PivotWorldOrientationAsVector4
	{
		 get { } //Length: 199
	}

	public Vector3 PivotWorldPosition
	{
		 get { } //Length: 207
	}

	public override float X
	{
		 get { } //Length: 173
	}

	public override float Y
	{
		 get { } //Length: 174
	}

	public override float Z
	{
		 get { } //Length: 174
	}

	public VehicleTransformModel(IPrimitiveData<Vector3> position, IPrimitiveData<Vector4> orientation, in Vector3 centerOfMassToPivotOffsetInLocalSpace, in Vector3 pivotToCenterOfMassOffsetInLocalSpace) { }

	public Vector3 CalculateCenterOfMassForPivot(in Vector3 position, in Quaternion orientation) { }

	public Vector3 CalculatePivotForCenterOfMass(in Vector3 position, in Quaternion orientation) { }

	public Quaternion get_CenterOfMassOrientation() { }

	public Vector4 get_CenterOfMassOrientationAsVector4() { }

	public Vector3 get_CenterOfMassPosition() { }

	public Quaternion get_PivotWorldOrientation() { }

	public Vector4 get_PivotWorldOrientationAsVector4() { }

	public Vector3 get_PivotWorldPosition() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

	private bool IsNeedUpdateCenterOfMass() { }

	private void RecalculateCenterOfMass() { }

	private void RecalculatePivot() { }

	public void SetCenterOfMassWorldOrientation(in Quaternion orientation) { }

	public void SetCenterOfMassWorldPosition(in Vector3 position) { }

	public void SetCenterOfMassWorldTransform(in Vector3 position, in Quaternion orientation) { }

	public void SetPivotWorldOrientation(in Quaternion orientation) { }

	public void SetPivotWorldPosition(in Vector3 position) { }

	public void SetPivotWorldTransform(in Vector3 position, in Quaternion orientation) { }

	private void TryRecalculateCenterOfMass() { }

}

