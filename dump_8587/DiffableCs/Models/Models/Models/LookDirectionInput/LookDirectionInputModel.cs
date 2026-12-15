namespace Models.Models.LookDirectionInput;

public class LookDirectionInputModel
{
	private float _x; //Field offset: 0x10
	private float _y; //Field offset: 0x14
	private bool _contains; //Field offset: 0x18

	public bool Contains
	{
		 get { } //Length: 5
	}

	public float X
	{
		 get { } //Length: 6
	}

	public float Y
	{
		 get { } //Length: 6
	}

	public LookDirectionInputModel() { }

	public void Clear() { }

	public bool get_Contains() { }

	public float get_X() { }

	public float get_Y() { }

	public void Set(float x, float y) { }

}

