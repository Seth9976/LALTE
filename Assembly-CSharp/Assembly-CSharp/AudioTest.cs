using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class AudioTest : MonoBehaviour
{
	// Token: 0x06000003 RID: 3 RVA: 0x000020E4 File Offset: 0x000002E4
	private void Awake()
	{
		this.m_hAudioSource = base.GetComponent<AudioSource>();
		this.m_hAudioSource.pitch = 1f;
		this.m_hAudioSource.volume = 1f;
		this.m_hAudioSource.panStereo = 0f;
		this.m_hAudioSource.spatialBlend = 0f;
		this.m_hAudioSource.reverbZoneMix = 1f;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002150 File Offset: 0x00000350
	private void Update()
	{
		this.m_fTimeSincePlay += Time.deltaTime;
		if (this.m_fTimeSincePlay > this.timeBetween)
		{
			this.m_fTimeSincePlay -= this.timeBetween;
			if (this.audioPreset.CanPlay())
			{
				this.audioPreset.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			if (this.clipList.Count > 0)
			{
				this.m_nLastPlayIndex++;
				this.m_nLastPlayIndex %= this.clipList.Count;
				this.m_hAudioSource.clip = this.clipList[this.m_nLastPlayIndex];
				this.m_hAudioSource.time = 0f;
				this.m_hAudioSource.Play();
			}
		}
	}

	// Token: 0x0400000F RID: 15
	[Min(0.1f)]
	public float timeBetween = 0.5f;

	// Token: 0x04000010 RID: 16
	[Header("Select audiopreset")]
	public SGScriptAudio audioPreset = new SGScriptAudio();

	// Token: 0x04000011 RID: 17
	[Header("Or a list of clips")]
	public List<AudioClip> clipList;

	// Token: 0x04000012 RID: 18
	private int m_nLastPlayIndex = -1;

	// Token: 0x04000013 RID: 19
	private float m_fTimeSincePlay;

	// Token: 0x04000014 RID: 20
	private AudioSource m_hAudioSource;
}
