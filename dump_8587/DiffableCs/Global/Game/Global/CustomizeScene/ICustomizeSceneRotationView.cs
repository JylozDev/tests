namespace Game.Global.CustomizeScene;

public interface ICustomizeSceneRotationView
{

	public float InertiaTime
	{
		 get { } //Length: 0
	}

	public AnimationCurve ResetRotationCurve
	{
		 get { } //Length: 0
	}

	public float ResetRotationDuration
	{
		 get { } //Length: 0
	}

	public float RotationSensitivity
	{
		 get { } //Length: 0
	}

	public float SmoothTime
	{
		 get { } //Length: 0
	}

	public float get_InertiaTime() { }

	public AnimationCurve get_ResetRotationCurve() { }

	public float get_ResetRotationDuration() { }

	public float get_RotationSensitivity() { }

	public float get_SmoothTime() { }

}

