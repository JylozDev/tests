namespace Game.Shared;

public class BattleLoadScreen : ILoadScreen
{
	[CompilerGenerated]
	private Byte[] <SessionGuid>k__BackingField; //Field offset: 0x10

	public override bool NeedWaitReady
	{
		 get { } //Length: 3
	}

	private Byte[] SessionGuid
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleLoadScreen() { }

	public virtual bool Equals(object obj) { }

	private bool Equals(BattleLoadScreen other) { }

	public override bool get_NeedWaitReady() { }

	[CompilerGenerated]
	private Byte[] get_SessionGuid() { }

	public virtual int GetHashCode() { }

	public static bool MatchesSession(ILoadScreen screen, Byte[] sessionGuid) { }

	[CompilerGenerated]
	private void set_SessionGuid(Byte[] value) { }

	public void SetSessionGuid(Byte[] sessionGuid) { }

	public virtual string ToString() { }

}

