namespace Models.Models.SimpleDotPhysicsSourceModel;

public interface ISimpleDotPhysicsSourceModel
{

	public Vector3 SourcePosition
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long SourceTs
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Vector3 SourceVelocity
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Vector3 get_SourcePosition() { }

	public long get_SourceTs() { }

	public Vector3 get_SourceVelocity() { }

	public void set_SourcePosition(Vector3 value) { }

	public void set_SourceTs(long value) { }

	public void set_SourceVelocity(Vector3 value) { }

}

