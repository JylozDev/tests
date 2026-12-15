namespace Models.Models.TransformModel;

public interface ITransformModel : IPositionModel, IRotationModel
{

	public void SetPosition(float x, float y, float z) { }

	public void SetPosition(in Vector3 position) { }

}

