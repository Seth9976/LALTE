using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200002A RID: 42
[CreateAssetMenu(fileName = "New React Preset", menuName = "Perspective Asset/React Preset", order = -500)]
public class ReactPreset : ScriptableObject
{
	// Token: 0x0600015E RID: 350 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
	public float GetTotalDuration()
	{
		float num = 0f;
		if (this.hReactEvents.Count > 0)
		{
			for (int i = 0; i < this.hReactEvents.Count; i++)
			{
				float num2 = this.hReactEvents[i].hReact.delay + this.hReactEvents[i].hReact.duration;
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000D844 File Offset: 0x0000BA44
	public float GetShortestDelay()
	{
		float num = 0f;
		if (this.hReactEvents.Count > 0)
		{
			num = float.MaxValue;
			for (int i = 0; i < this.hReactEvents.Count; i++)
			{
				if (this.hReactEvents[i].hReact.delay < num)
				{
					num = this.hReactEvents[i].hReact.delay;
				}
			}
		}
		return num;
	}

	// Token: 0x040003E2 RID: 994
	public List<ReactPreset.ReactEvent> hReactEvents = new List<ReactPreset.ReactEvent>();

	// Token: 0x02000200 RID: 512
	[Serializable]
	public class ReactEvent
	{
		// Token: 0x04001FF2 RID: 8178
		public string sDesc = string.Empty;

		// Token: 0x04001FF3 RID: 8179
		public React hReact = new React();

		// Token: 0x04001FF4 RID: 8180
		public SGScriptAudio hSound = new SGScriptAudio();
	}
}
