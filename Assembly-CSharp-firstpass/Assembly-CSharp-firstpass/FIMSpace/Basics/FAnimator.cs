using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x0200020E RID: 526
	public class FAnimator
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x0002CFA5 File Offset: 0x0002B1A5
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x0002CFAD File Offset: 0x0002B1AD
		public string CurrentAnimation { get; private set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0002CFB6 File Offset: 0x0002B1B6
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x0002CFBE File Offset: 0x0002B1BE
		public string PreviousAnimation { get; private set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x0002CFC7 File Offset: 0x0002B1C7
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x0002CFCF File Offset: 0x0002B1CF
		public int Layer { get; private set; }

		// Token: 0x06001006 RID: 4102 RVA: 0x0002CFD8 File Offset: 0x0002B1D8
		public FAnimator(Animator animator, int layer = 0)
		{
			this.Animator = animator;
			this.CurrentAnimation = "";
			this.PreviousAnimation = "";
			this.Layer = layer;
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0002D004 File Offset: 0x0002B204
		public bool ContainsClip(string clipName, bool exactClipName = false)
		{
			if (!this.Animator)
			{
				Debug.LogError("No animator!");
				return false;
			}
			string text = "";
			if (!exactClipName)
			{
				if (this.Animator.StateExists(clipName, this.Layer))
				{
					text = clipName;
				}
				else if (this.Animator.StateExists(clipName.CapitalizeFirstLetter(), 0))
				{
					text = clipName.CapitalizeFirstLetter();
				}
				else if (this.Animator.StateExists(clipName.ToLower(), this.Layer))
				{
					text = clipName.ToLower();
				}
				else if (this.Animator.StateExists(clipName.ToUpper(), this.Layer))
				{
					text = clipName.ToUpper();
				}
			}
			else if (this.Animator.StateExists(clipName, this.Layer))
			{
				text = clipName;
			}
			if (text == "")
			{
				Debug.LogWarning("Clip with name " + clipName + " not exists in animator from game object " + this.Animator.gameObject.name);
				return false;
			}
			return true;
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0002D0F7 File Offset: 0x0002B2F7
		public void CrossFadeInFixedTime(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			this.RefreshClipMemory(clip);
			if (startOver)
			{
				this.Animator.CrossFadeInFixedTime(clip, transitionTime, this.Layer, timeOffset);
				return;
			}
			if (!this.IsPlaying(clip))
			{
				this.Animator.CrossFadeInFixedTime(clip, transitionTime, this.Layer, timeOffset);
			}
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0002D136 File Offset: 0x0002B336
		public void CrossFade(string clip, float transitionTime = 0.25f, float timeOffset = 0f, bool startOver = false)
		{
			this.RefreshClipMemory(clip);
			if (startOver)
			{
				this.Animator.CrossFade(clip, transitionTime, this.Layer, timeOffset);
				return;
			}
			if (!this.IsPlaying(clip))
			{
				this.Animator.CrossFade(clip, transitionTime, this.Layer, timeOffset);
			}
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0002D175 File Offset: 0x0002B375
		private void RefreshClipMemory(string name)
		{
			if (name != this.CurrentAnimation)
			{
				this.PreviousAnimation = this.CurrentAnimation;
				this.CurrentAnimation = name;
			}
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0002D198 File Offset: 0x0002B398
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

		// Token: 0x0600100C RID: 4108 RVA: 0x0002D1E0 File Offset: 0x0002B3E0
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

		// Token: 0x0600100D RID: 4109 RVA: 0x0002D228 File Offset: 0x0002B428
		internal bool IsPlaying(string clip)
		{
			if (this.Animator.IsInTransition(this.Layer))
			{
				if (this.Animator.GetNextAnimatorStateInfo(this.Layer).shortNameHash == Animator.StringToHash(clip))
				{
					return true;
				}
			}
			else if (this.Animator.GetCurrentAnimatorStateInfo(this.Layer).shortNameHash == Animator.StringToHash(clip))
			{
				return true;
			}
			return false;
		}

		// Token: 0x04000AE5 RID: 2789
		public readonly Animator Animator;
	}
}
