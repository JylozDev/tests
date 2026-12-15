namespace Models.Models.CapsuleColliderParamsModel;

public class ReplicatedCapsuleColliderParamsModel : ICapsuleColliderParamsModel
{
	private readonly IPrimitiveData<Single> _radius; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _length; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _distanceToGround; //Field offset: 0x20

	public override float DistanceToGround
	{
		 get { } //Length: 70
	}

	public override float Length
	{
		 get { } //Length: 70
	}

	public override float Radius
	{
		 get { } //Length: 70
	}

	public ReplicatedCapsuleColliderParamsModel(IPrimitiveData<Single> radius, IPrimitiveData<Single> length, IPrimitiveData<Single> distanceToGround) { }

	public override float get_DistanceToGround() { }

	public override float get_Length() { }

	public override float get_Radius() { }

	public override void SetParams(float radius, float length, float distanceToGround) { }

}

