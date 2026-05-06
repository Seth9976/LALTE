using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000027 RID: 39
[CreateAssetMenu(fileName = "New Audio Preset", menuName = "Perspective Asset/Audio Preset", order = -500)]
public class AudioPreset : ScriptableObject
{
	// Token: 0x06000153 RID: 339 RVA: 0x0000D5FA File Offset: 0x0000B7FA
	public static bool IsWithinLoopSpan(float fTime, float fLength, float fLoopStart, float fLoopEnd)
	{
		return fTime >= fLoopStart - 0.016666668f && fTime + fLength <= fLoopEnd + 0.016666668f;
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000D618 File Offset: 0x0000B818
	public static bool IsPlayingAcrossLoopSpan(float fTime, float fLength, float fLoopStart, float fLoopEnd, out float fLoopOverlap)
	{
		bool flag = fTime <= fLoopStart + 0.016666668f && fTime + fLength >= fLoopEnd - 0.016666668f;
		if (flag)
		{
			fLoopOverlap = fTime + fLength - fLoopEnd;
			if (Mathf.Abs(fLoopStart - fTime) > 0.016666668f || fLoopOverlap >= fLength * 0.5f)
			{
				fLoopOverlap = 0f;
				return flag;
			}
		}
		else
		{
			fLoopOverlap = 0f;
		}
		return flag;
	}

	// Token: 0x06000155 RID: 341 RVA: 0x0000D678 File Offset: 0x0000B878
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public void PlayStation_OnPlayOnceBegin()
	{
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0000D67A File Offset: 0x0000B87A
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public void PlayStation_OnPlayOnceEnd()
	{
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000D67C File Offset: 0x0000B87C
	public bool HasPlayOnControllerOverrides()
	{
		return false;
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000D67F File Offset: 0x0000B87F
	public AudioPreset.PlayEvent.Clip GetNextClipInPlayEvent(int nPlayEventIndex)
	{
		if (nPlayEventIndex < 0 || nPlayEventIndex >= this.hPlayEvents.Count)
		{
			return null;
		}
		return this.hPlayEvents[nPlayEventIndex].GetNextClip();
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
	public float GetTotalLength()
	{
		float num = 0f;
		int i = 0;
		int count = this.hPlayEvents.Count;
		while (i < count)
		{
			AudioPreset.PlayEvent playEvent = this.hPlayEvents[i];
			float longestClipLength = playEvent.GetLongestClipLength();
			if (longestClipLength > 0f)
			{
				num = Mathf.Max(num, playEvent.fDelay + longestClipLength);
			}
			i++;
		}
		return num;
	}

	// Token: 0x040003CD RID: 973
	[SGClampFloat(0f, 1f)]
	public float fGlobalVolume = 1f;

	// Token: 0x040003CE RID: 974
	[SGClampFloat(0f, 1.1f)]
	public float fGlobalReverb = 1f;

	// Token: 0x040003CF RID: 975
	public AudioPreset.Flags flags;

	// Token: 0x040003D0 RID: 976
	public bool bLoopAutoSpan = true;

	// Token: 0x040003D1 RID: 977
	public float fLoopStart = -1f;

	// Token: 0x040003D2 RID: 978
	public float fLoopEnd = -1f;

	// Token: 0x040003D3 RID: 979
	public bool bLoopRandomPlayback;

	// Token: 0x040003D4 RID: 980
	public string caption;

	// Token: 0x040003D5 RID: 981
	public float captionDelay;

	// Token: 0x040003D6 RID: 982
	public float captionDisplayTime;

	// Token: 0x040003D7 RID: 983
	public SGRumblePreset rumbleLoop;

	// Token: 0x040003D8 RID: 984
	public List<AudioPreset.PlayEvent> hPlayEvents = new List<AudioPreset.PlayEvent>();

	// Token: 0x020001F8 RID: 504
	public enum Flags
	{
		// Token: 0x04001FD5 RID: 8149
		None,
		// Token: 0x04001FD6 RID: 8150
		WantsControllerPlayback
	}

	// Token: 0x020001F9 RID: 505
	[Serializable]
	public class PlayEvent
	{
		// Token: 0x06001A52 RID: 6738 RVA: 0x000DEB2A File Offset: 0x000DCD2A
		[Conditional("UNITY_PS4")]
		[Conditional("UNITY_PS5")]
		[Conditional("UNITY_EDITOR")]
		public void PlayStation_OnPlayOnceBegin()
		{
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x000DEB2C File Offset: 0x000DCD2C
		[Conditional("UNITY_PS4")]
		[Conditional("UNITY_PS5")]
		[Conditional("UNITY_EDITOR")]
		public void PlayStation_OnPlayOnceEnd()
		{
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000DEB30 File Offset: 0x000DCD30
		public AudioPreset.PlayEvent.Clip GetNextClip()
		{
			if (this.hClips.Count > 1)
			{
				if (this.m_hRandomIndices.Count != this.hClips.Count)
				{
					this.m_nIterator = 0;
					this.m_hRandomIndices.Clear();
					for (int i = 0; i < this.hClips.Count; i++)
					{
						this.m_hRandomIndices.Add(i);
					}
					this.m_hRandomIndices.Shuffle<int>();
				}
				if (this.m_nIterator == this.m_hRandomIndices.Count)
				{
					int num = this.m_hRandomIndices[this.m_nIterator - 1];
					this.m_hRandomIndices.Shuffle<int>();
					while (this.m_hRandomIndices[0] == num)
					{
						this.m_hRandomIndices.Shuffle<int>();
					}
					this.m_nIterator = 0;
				}
				List<AudioPreset.PlayEvent.Clip> list = this.hClips;
				List<int> hRandomIndices = this.m_hRandomIndices;
				int nIterator = this.m_nIterator;
				this.m_nIterator = nIterator + 1;
				return list[hRandomIndices[nIterator]];
			}
			return this.hClips[0];
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x000DEC30 File Offset: 0x000DCE30
		public bool IsRepeatable(float fLoopStart, float fLoopEnd)
		{
			if (this.hClips.Count > 1)
			{
				return false;
			}
			float longestClipLength = this.GetLongestClipLength();
			return longestClipLength > 0f && Mathf.Abs(this.fDelay - fLoopStart) <= 0.016666668f && this.fDelay + longestClipLength < fLoopEnd + 0.016666668f;
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x000DEC84 File Offset: 0x000DCE84
		public float GetLongestClipLength()
		{
			float num = 0f;
			for (int i = 0; i < this.hClips.Count; i++)
			{
				if (this.hClips[i].GetClipLength() > num)
				{
					num = this.hClips[i].GetClipLength();
				}
			}
			return num;
		}

		// Token: 0x04001FD7 RID: 8151
		[Min(0f)]
		public float fDelay;

		// Token: 0x04001FD8 RID: 8152
		public AudioPreset.PlayEvent.EventFeature nEventFeature;

		// Token: 0x04001FD9 RID: 8153
		public AudioPreset.PlayEvent.EventFlags nEventFlags;

		// Token: 0x04001FDA RID: 8154
		public List<AudioPreset.PlayEvent.Clip> hClips = new List<AudioPreset.PlayEvent.Clip>();

		// Token: 0x04001FDB RID: 8155
		public SGRumblePreset hRumblePreset;

		// Token: 0x04001FDC RID: 8156
		private int m_nIterator;

		// Token: 0x04001FDD RID: 8157
		private List<int> m_hRandomIndices = new List<int>();

		// Token: 0x020004DC RID: 1244
		[Serializable]
		public class Clip
		{
			// Token: 0x0600215D RID: 8541 RVA: 0x000FBCC0 File Offset: 0x000F9EC0
			public bool IsSilent()
			{
				return this.hSound != null && this.fVolumeMin < 0.001f && this.fVolumeMax < 0.001f;
			}

			// Token: 0x0600215E RID: 8542 RVA: 0x000FBCEC File Offset: 0x000F9EEC
			public float GetClipLength()
			{
				if (!(this.hSound != null))
				{
					return 0f;
				}
				return this.hSound.length;
			}

			// Token: 0x04002E5E RID: 11870
			public AudioClip hSound;

			// Token: 0x04002E5F RID: 11871
			public float fPitchMin = 1f;

			// Token: 0x04002E60 RID: 11872
			public float fPitchMax = 1f;

			// Token: 0x04002E61 RID: 11873
			public float fVolumeMin = 1f;

			// Token: 0x04002E62 RID: 11874
			public float fVolumeMax = 1f;

			// Token: 0x04002E63 RID: 11875
			public float fPanning;

			// Token: 0x04002E64 RID: 11876
			public float fFadeIn;

			// Token: 0x04002E65 RID: 11877
			public float fFadeOut;
		}

		// Token: 0x020004DD RID: 1245
		public enum EventFlags
		{
			// Token: 0x04002E67 RID: 11879
			None,
			// Token: 0x04002E68 RID: 11880
			WantsControllerPlayback
		}

		// Token: 0x020004DE RID: 1246
		public enum EventFeature
		{
			// Token: 0x04002E6A RID: 11882
			None,
			// Token: 0x04002E6B RID: 11883
			Repeat,
			// Token: 0x04002E6C RID: 11884
			PlayOnce,
			// Token: 0x04002E6D RID: 11885
			NoFadeDuringOverlap
		}
	}
}
