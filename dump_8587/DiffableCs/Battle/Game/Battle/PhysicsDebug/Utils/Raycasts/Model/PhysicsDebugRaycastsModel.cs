namespace Game.Battle.PhysicsDebug.Utils.Raycasts.Model;

public class PhysicsDebugRaycastsModel
{
	private PhysicsLinkedListData<PhysicsDebugRaycastData> _raycasts; //Field offset: 0x10

	public PhysicsDebugRaycastsModel() { }

	public int AddRaycast(in Vector3 from, in Vector3 to, bool isContact) { }

	public void ClearRaycasts() { }

	public void OnDrawGizmos() { }

}

