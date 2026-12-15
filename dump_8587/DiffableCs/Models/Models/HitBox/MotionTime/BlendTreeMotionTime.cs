namespace Models.HitBox.MotionTime;

public class BlendTreeMotionTime : EnumItem
{
	private static readonly Enum<BlendTreeMotionTime> _enum; //Field offset: 0x0
	public static readonly BlendTreeMotionTime AverageFrame; //Field offset: 0x8
	public static readonly BlendTreeMotionTime AnimationClip; //Field offset: 0x10
	public static readonly BlendTreeMotionTime AnimationClipLoop; //Field offset: 0x18
	public static readonly BlendTreeMotionTime ArrestedIn; //Field offset: 0x20
	public static readonly BlendTreeMotionTime ArrestedOut; //Field offset: 0x28
	public static readonly BlendTreeMotionTime Arresting; //Field offset: 0x30
	public static readonly BlendTreeMotionTime ArrestingInterrupt; //Field offset: 0x38
	public static readonly BlendTreeMotionTime BecomeRobberPreCast; //Field offset: 0x40
	public static readonly BlendTreeMotionTime BecomeRobberPostCast; //Field offset: 0x48
	public static readonly BlendTreeMotionTime EmotionPreCast; //Field offset: 0x50
	public static readonly BlendTreeMotionTime EmotionCast; //Field offset: 0x58
	public static readonly BlendTreeMotionTime Knockdown; //Field offset: 0x60
	public static readonly BlendTreeMotionTime KnockoutIn; //Field offset: 0x68
	public static readonly BlendTreeMotionTime KnockoutOut; //Field offset: 0x70
	public static readonly BlendTreeMotionTime Reviving; //Field offset: 0x78
	public static readonly BlendTreeMotionTime UseItemPreCast; //Field offset: 0x80
	public static readonly BlendTreeMotionTime UseItemPostCast; //Field offset: 0x88
	public static readonly BlendTreeMotionTime ForceArrest; //Field offset: 0x90
	public static readonly BlendTreeMotionTime ArrestedInKnockout; //Field offset: 0x98
	private readonly Func<Int64, BattleCharacterModel, Single> _calculateFunc; //Field offset: 0x20

	public static ReadOnlyEnum<BlendTreeMotionTime> Enum
	{
		 get { } //Length: 78
	}

	private static BlendTreeMotionTime() { }

	private BlendTreeMotionTime(string id, Func<Int64, BattleCharacterModel, Single> calculateFunc) { }

	public float Calculate(long now, BattleCharacterModel character) { }

	public static ReadOnlyEnum<BlendTreeMotionTime> get_Enum() { }

}

