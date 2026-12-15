namespace Models.Models.PhysicsEntitySubStepSnapshots;

public class PhysicsEntitySubStepSnapshotsModel
{
	private PhysicsEntitySubStepSnapshotsData[] _data; //Field offset: 0x10
	private int _count; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 4
	}

	public PhysicsEntitySubStepSnapshotsModel(int capacity = 3) { }

	public int Add() { }

	public void Clear() { }

	public PhysicsEntitySubStepSnapshotsData Get(int index) { }

	public int get_Count() { }

}

