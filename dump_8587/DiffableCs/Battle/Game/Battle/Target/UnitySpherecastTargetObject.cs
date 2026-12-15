namespace Game.Battle.Target;

public class UnitySpherecastTargetObject : ITargetObject
{
	[CompilerGenerated]
	private TargetName <TargetName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TargetHintObject <TargetHintObject>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Collider[] <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly UnityRaycastTargetOptions <Options>k__BackingField; //Field offset: 0x28

	public Collider[] Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnityRaycastTargetOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TargetHintObject TargetHintObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TargetName TargetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public UnitySpherecastTargetObject(Collider collider, TargetName targetName, UnityRaycastTargetOptions options) { }

	public UnitySpherecastTargetObject(Collider[] colliders, TargetName targetName, UnityRaycastTargetOptions options) { }

	public UnitySpherecastTargetObject(Collider[] colliders, TargetName targetName, UnityRaycastTargetOptions options, TargetHintObject targetHintObject) { }

	[CompilerGenerated]
	public Collider[] get_Colliders() { }

	[CompilerGenerated]
	public UnityRaycastTargetOptions get_Options() { }

	[CompilerGenerated]
	public override TargetHintObject get_TargetHintObject() { }

	[CompilerGenerated]
	public override TargetName get_TargetName() { }

	[CompilerGenerated]
	public override void set_TargetName(TargetName value) { }

}

