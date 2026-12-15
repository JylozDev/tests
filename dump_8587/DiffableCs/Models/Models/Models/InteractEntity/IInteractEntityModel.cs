namespace Models.Models.InteractEntity;

public interface IInteractEntityModel
{

	public HashSet<PhysicsBodyId> Bodies
	{
		 get { } //Length: 0
	}

	public bool CheckInteractArea(Vector3 position) { }

	public HashSet<PhysicsBodyId> get_Bodies() { }

	public Vector3 GetPosition() { }

}

