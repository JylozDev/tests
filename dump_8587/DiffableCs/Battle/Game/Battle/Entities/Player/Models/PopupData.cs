namespace Game.Battle.Entities.Player.Models;

public struct PopupData
{
	[CompilerGenerated]
	private bool <IsRight>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsBadPrediction>k__BackingField; //Field offset: 0x1
	[CompilerGenerated]
	private bool <IsHead>k__BackingField; //Field offset: 0x2
	[CompilerGenerated]
	private bool <IsArmor>k__BackingField; //Field offset: 0x3
	[CompilerGenerated]
	private bool <IsImmune>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private float <AnimRndX>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private float <AnimRndY>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <RemoveTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Damage>k__BackingField; //Field offset: 0x28

	public float AnimRndX
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float AnimRndY
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public private int Damage
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsArmor
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsBadPrediction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsHead
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsImmune
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsRight
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public private Vector3 Position
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public long RemoveTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public float get_AnimRndX() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_AnimRndY() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Damage() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsArmor() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsBadPrediction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsHead() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsImmune() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsRight() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_RemoveTime() { }

	[CompilerGenerated]
	public void set_AnimRndX(float value) { }

	[CompilerGenerated]
	public void set_AnimRndY(float value) { }

	[CompilerGenerated]
	private void set_Damage(int value) { }

	[CompilerGenerated]
	private void set_IsArmor(bool value) { }

	[CompilerGenerated]
	private void set_IsBadPrediction(bool value) { }

	[CompilerGenerated]
	private void set_IsHead(bool value) { }

	[CompilerGenerated]
	private void set_IsImmune(bool value) { }

	[CompilerGenerated]
	public void set_IsRight(bool value) { }

	[CompilerGenerated]
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_RemoveTime(long value) { }

	public void SetDamageData(bool isRight, bool isBadPrediction, bool isHead, bool isArmor, bool isImmune, Vector3 position, int damage) { }

}

