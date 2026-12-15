namespace Models.Physics.BroadPhase.BroadPhaseContacts;

public class BroadPhaseContacts : IBroadPhaseContacts
{
	private const int _nullPointer = -1; //Field offset: 0x0

	public BroadPhaseContacts() { }

	public override int Add(PhysicsLinkedListData<BroadPhaseContactData> data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int flags) { }

	public override void Remove(PhysicsLinkedListData<BroadPhaseContactData> data, int contactId) { }

}

