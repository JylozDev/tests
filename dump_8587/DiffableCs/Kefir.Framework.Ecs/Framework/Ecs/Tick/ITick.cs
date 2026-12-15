namespace Framework.Ecs.Tick;

public interface ITick
{

	public long ElapsedTime
	{
		 get { } //Length: 0
	}

	public long Period
	{
		 get { } //Length: 0
	}

	public long TickIndex
	{
		 get { } //Length: 0
	}

	public long Ts
	{
		 get { } //Length: 0
	}

	public long get_ElapsedTime() { }

	public long get_Period() { }

	public long get_TickIndex() { }

	public long get_Ts() { }

}

