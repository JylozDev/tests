namespace Utils.TweenAnimation;

public interface ITweenAnimation
{

	public float Duration
	{
		 get { } //Length: 0
	}

	public bool IsPlaying
	{
		 get { } //Length: 0
	}

	public bool Loop
	{
		 get { } //Length: 0
	}

	public bool LoopReverted
	{
		 get { } //Length: 0
	}

	public bool PingPong
	{
		 get { } //Length: 0
	}

	public bool PingPongReverted
	{
		 get { } //Length: 0
	}

	public float get_Duration() { }

	public bool get_IsPlaying() { }

	public bool get_Loop() { }

	public bool get_LoopReverted() { }

	public bool get_PingPong() { }

	public bool get_PingPongReverted() { }

	public void Play() { }

	public void PlayReversed() { }

	public void SetProgress(float progress) { }

	public void Stop() { }

}

