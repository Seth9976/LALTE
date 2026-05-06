using System;
using UnityEngine;

// Token: 0x02000029 RID: 41
[CreateAssetMenu(fileName = "New Music Preset", menuName = "Perspective Asset/Music Preset", order = -500)]
public class MusicPreset : ScriptableObject
{
	// Token: 0x0600015C RID: 348 RVA: 0x0000D7C6 File Offset: 0x0000B9C6
	public bool IsPlayOnAwake()
	{
		return this.playOnAwake;
	}

	// Token: 0x040003DF RID: 991
	public AudioPreset mainTrack;

	// Token: 0x040003E0 RID: 992
	public AudioPreset subTrack;

	// Token: 0x040003E1 RID: 993
	public bool playOnAwake;
}
