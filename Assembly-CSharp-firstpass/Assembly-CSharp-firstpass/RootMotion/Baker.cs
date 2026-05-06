using System;
using UnityEngine;
using UnityEngine.Playables;

namespace RootMotion
{
	// Token: 0x02000187 RID: 391
	[HelpURL("http://www.root-motion.com/finalikdox/html/page3.html")]
	[AddComponentMenu("Scripts/RootMotion/Baker")]
	public abstract class Baker : MonoBehaviour
	{
		// Token: 0x06000A58 RID: 2648 RVA: 0x000088F4 File Offset: 0x00006AF4
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page3.html");
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00008900 File Offset: 0x00006B00
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_baker.html");
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0000890C File Offset: 0x00006B0C
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00008918 File Offset: 0x00006B18
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00008924 File Offset: 0x00006B24
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0000892C File Offset: 0x00006B2C
		public bool isBaking { get; private set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00008935 File Offset: 0x00006B35
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0000893D File Offset: 0x00006B3D
		public float bakingProgress { get; private set; }

		// Token: 0x06000A60 RID: 2656
		protected abstract Transform GetCharacterRoot();

		// Token: 0x06000A61 RID: 2657
		protected abstract void OnStartBaking();

		// Token: 0x06000A62 RID: 2658
		protected abstract void OnSetLoopFrame(float time);

		// Token: 0x06000A63 RID: 2659
		protected abstract void OnSetCurves(ref AnimationClip clip);

		// Token: 0x06000A64 RID: 2660
		protected abstract void OnSetKeyframes(float time, bool lastFrame);

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00008946 File Offset: 0x00006B46
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x0000894E File Offset: 0x00006B4E
		private protected float clipLength { protected get; private set; }

		// Token: 0x06000A67 RID: 2663 RVA: 0x00008957 File Offset: 0x00006B57
		public void BakeClip()
		{
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00008959 File Offset: 0x00006B59
		public void StartBaking()
		{
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0000895B File Offset: 0x00006B5B
		public void StopBaking()
		{
		}

		// Token: 0x0400071E RID: 1822
		[Tooltip("In AnimationClips, AnimationStates or PlayableDirector mode - the frame rate at which the animation clip will be sampled. In Realtime mode - the frame rate at which the pose will be sampled. With the latter, the frame rate is not guaranteed if the player is not able to reach it.")]
		[Range(1f, 90f)]
		public int frameRate = 30;

		// Token: 0x0400071F RID: 1823
		[Tooltip("Maximum allowed error for keyframe reduction.")]
		[Range(0f, 0.1f)]
		public float keyReductionError = 0.01f;

		// Token: 0x04000720 RID: 1824
		[Tooltip("AnimationClips mode can be used to bake a batch of AnimationClips directly without the need of setting up an AnimatorController. AnimationStates mode is useful for when you need to set up a more complex rig with layers and AvatarMasks in Mecanim. PlayableDirector mode bakes a Timeline. Realtime mode is for continuous baking of gameplay, ragdoll phsysics or PuppetMaster dynamics.")]
		public Baker.Mode mode;

		// Token: 0x04000721 RID: 1825
		[Tooltip("AnimationClips to bake.")]
		public AnimationClip[] animationClips = new AnimationClip[0];

		// Token: 0x04000722 RID: 1826
		[Tooltip("The name of the AnimationStates to bake (must be on the base layer) in the Animator above (Right-click on this component header and select 'Find Animation States' to have Baker fill those in automatically, required that state names match with the names of the clips used in them).")]
		public string[] animationStates = new string[0];

		// Token: 0x04000723 RID: 1827
		[Tooltip("Sets the baked animation clip to loop time and matches the last frame keys with the first. Note that when overwriting a previously baked clip, AnimationClipSettings will be copied from the existing clip.")]
		public bool loop = true;

		// Token: 0x04000724 RID: 1828
		[Tooltip("The folder to save the baked AnimationClips to.")]
		public string saveToFolder = "Assets";

		// Token: 0x04000725 RID: 1829
		[Tooltip("String that will be added to each clip or animation state name for the saved clip. For example if your animation state/clip names were 'Idle' and 'Walk', then with '_Baked' as Append Name, the Baker will create 'Idle_Baked' and 'Walk_Baked' animation clips.")]
		public string appendName = "_Baked";

		// Token: 0x04000726 RID: 1830
		[Tooltip("Name of the created AnimationClip file.")]
		public string saveName = "Baked Clip";

		// Token: 0x04000729 RID: 1833
		[SerializeField]
		[HideInInspector]
		public Animator animator;

		// Token: 0x0400072A RID: 1834
		[SerializeField]
		[HideInInspector]
		public PlayableDirector director;

		// Token: 0x0200025F RID: 607
		[Serializable]
		public enum Mode
		{
			// Token: 0x04000B7B RID: 2939
			AnimationClips,
			// Token: 0x04000B7C RID: 2940
			AnimationStates,
			// Token: 0x04000B7D RID: 2941
			PlayableDirector,
			// Token: 0x04000B7E RID: 2942
			Realtime
		}
	}
}
