namespace Models.Physics.BroadPhase.BroadPhaseContacts;

public interface IBroadPhaseContacts
{

	public int Add(PhysicsLinkedListData<BroadPhaseContactData> data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int flags) { }

	public void Remove(PhysicsLinkedListData<BroadPhaseContactData> data, int contactId) { }

}

