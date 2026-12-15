namespace Models.Models.CharacterLaundering;

public class CharacterLaunderingModel
{
	private readonly CharacterLaunderingData _data; //Field offset: 0x10

	public int CleanAmount
	{
		 get { } //Length: 79
	}

	public int DirtyAmount
	{
		 get { } //Length: 79
	}

	public long LastTickTs
	{
		 get { } //Length: 79
	}

	public CharacterLaunderingModel(CharacterLaunderingData data) { }

	public void Clear() { }

	public int get_CleanAmount() { }

	public int get_DirtyAmount() { }

	public long get_LastTickTs() { }

	public void Set(int dirtyAmount, int cleanAmount, long lastTickTs) { }

}

