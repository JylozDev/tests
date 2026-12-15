namespace UnityEngine;

[NativeHeader("Modules/Animation/HumanTrait.h")]
public class HumanTrait
{

	public static int BoneCount
	{
		 get { } //Length: 42
	}

	public static String[] BoneName
	{
		[NativeMethod("MonoBoneNames")]
		 get { } //Length: 42
	}

	public static int get_BoneCount() { }

	[NativeMethod("MonoBoneNames")]
	public static String[] get_BoneName() { }

	internal static int GetBoneIndexFromMono(int humanId) { }

	[NativeMethod("GetBoneIndexFromMono")]
	private static int Internal_GetBoneIndexFromMono(int humanId) { }

	[NativeMethod("RequiredBone")]
	private static bool Internal_RequiredBone(int i) { }

	public static bool RequiredBone(int i) { }

}

