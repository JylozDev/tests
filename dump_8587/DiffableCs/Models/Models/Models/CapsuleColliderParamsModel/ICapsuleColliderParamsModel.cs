namespace Models.Models.CapsuleColliderParamsModel;

public interface ICapsuleColliderParamsModel
{

	public float DistanceToGround
	{
		 get { } //Length: 0
	}

	public float Length
	{
		 get { } //Length: 0
	}

	public float Radius
	{
		 get { } //Length: 0
	}

	public float get_DistanceToGround() { }

	public float get_Length() { }

	public float get_Radius() { }

	public void SetParams(float radius, float length, float distanceToGround) { }

}

