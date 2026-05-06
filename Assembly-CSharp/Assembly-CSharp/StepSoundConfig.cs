using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000025 RID: 37
[Serializable]
public class StepSoundConfig
{
	// Token: 0x0600014E RID: 334 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
	public SGScriptAudio GetStepSound(SGAudioSettings.StepSoundProfile nProfile)
	{
		SGScriptAudio sgscriptAudio = null;
		if (nProfile > SGAudioSettings.StepSoundProfile.ROOMPARENT && nProfile < (SGAudioSettings.StepSoundProfile)this.m_hStepSounds.Count)
		{
			sgscriptAudio = this.m_hStepSounds[(int)nProfile];
		}
		return sgscriptAudio;
	}

	// Token: 0x040003C4 RID: 964
	[SerializeField]
	private bool m_bExpanded;

	// Token: 0x040003C5 RID: 965
	[SerializeField]
	private List<SGScriptAudio> m_hStepSounds = new List<SGScriptAudio>();
}
