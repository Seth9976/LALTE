using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x0200020D RID: 525
	public class FAnimationClips : Dictionary<string, int>
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x0002CC80 File Offset: 0x0002AE80
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x0002CC88 File Offset: 0x0002AE88
		public string CurrentAnimation { get; private set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x0002CC91 File Offset: 0x0002AE91
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x0002CC99 File Offset: 0x0002AE99
		public string PreviousAnimation { get; private set; }

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0002CCA2 File Offset: 0x0002AEA2
		public FAnimationClips(Animator animator)
		{
			this.Animator = animator;
			this.CurrentAnimation = "";
			this.PreviousAnimation = "";
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0002CCC7 File Offset: 0x0002AEC7
		public void Add(string clipName, bool exactClipName = false)
		{
			this.AddClip(clipName, exactClipName);
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0002CCD1 File Offset: 0x0002AED1
		public void AddClip(string clipName, bool exactClipName = false)
		{
			this.AddClip(this.Animator, clipName, exactClipName);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0002CCE4 File Offset: 0x0002AEE4
		public void AddClip(Animator animator, string clipName, bool exactClipName = false)
		{
			if (!animator)
			{
				Debug.LogError("No animator!");
				return;
			}
			string text = "";
			if (!exactClipName)
			{
				if (animator.StateExists(clipName, this.Layer))
				{
					text = clipName;
				}
				else if (animator.StateExists(clipName.CapitalizeFirstLetter(), 0))
				{
					text = clipName.CapitalizeFirstLetter();
				}
				else if (animator.StateExists(clipName.ToLower(), this.Layer))
				{
					text = clipName.ToLower();
				}
				else if (animator.StateExists(clipName.ToUpper(), this.Layer))
				{
					text = clipName.ToUpper();
				}
			}
			else if (animator.StateExists(clipName, this.Layer))
			{
				text = clipName;
			}
			if (text == "")
			{
				Debug.LogWarning("Clip with name " + clipName + " not exists in animator from game object " + animator.gameObject.name);
				return;
			}
			if (!base.ContainsKey(clipName))
			{
				base.Add(clipName, Animator.StringToHash(text));
			}
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0002CDC8 File Offset: 0x0002AFC8
		public void CrossFadeInFixedTime(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			if (base.ContainsKey(clip))
			{
				this.RefreshClipMemory(clip);
				if (startOver)
				{
					this.Animator.CrossFadeInFixedTime(base[clip], transitionTime, this.Layer, timeOffset);
					return;
				}
				if (!this.IsPlaying(clip))
				{
					this.Animator.CrossFadeInFixedTime(base[clip], transitionTime, this.Layer, timeOffset);
				}
			}
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0002CE28 File Offset: 0x0002B028
		public void CrossFade(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			if (base.ContainsKey(clip))
			{
				this.RefreshClipMemory(clip);
				if (startOver)
				{
					this.Animator.CrossFade(base[clip], transitionTime, this.Layer, timeOffset);
					return;
				}
				if (!this.IsPlaying(clip))
				{
					this.Animator.CrossFade(base[clip], transitionTime, this.Layer, timeOffset);
				}
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0002CE87 File Offset: 0x0002B087
		private void RefreshClipMemory(string name)
		{
			if (name != this.CurrentAnimation)
			{
				this.PreviousAnimation = this.CurrentAnimation;
				this.CurrentAnimation = name;
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0002CEAC File Offset: 0x0002B0AC
		public void SetFloat(string parameter, float value = 0f, float deltaSpeed = 60f)
		{
			float num = this.Animator.GetFloat(parameter);
			if (deltaSpeed >= 60f)
			{
				num = value;
			}
			else
			{
				num = FLogicMethods.FLerp(num, value, Time.deltaTime * deltaSpeed, 0.01f);
			}
			this.Animator.SetFloat(parameter, num);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0002CEF4 File Offset: 0x0002B0F4
		public void SetFloatUnscaledDelta(string parameter, float value = 0f, float deltaSpeed = 60f)
		{
			float num = this.Animator.GetFloat(parameter);
			if (deltaSpeed >= 60f)
			{
				num = value;
			}
			else
			{
				num = FLogicMethods.FLerp(num, value, Time.unscaledDeltaTime * deltaSpeed, 0.01f);
			}
			this.Animator.SetFloat(parameter, num);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0002CF3C File Offset: 0x0002B13C
		internal bool IsPlaying(string clip)
		{
			if (this.Animator.IsInTransition(this.Layer))
			{
				if (this.Animator.GetNextAnimatorStateInfo(this.Layer).shortNameHash == base[clip])
				{
					return true;
				}
			}
			else if (this.Animator.GetCurrentAnimatorStateInfo(this.Layer).shortNameHash == base[clip])
			{
				return true;
			}
			return false;
		}

		// Token: 0x04000AE1 RID: 2785
		public readonly Animator Animator;

		// Token: 0x04000AE4 RID: 2788
		public int Layer;
	}
}
