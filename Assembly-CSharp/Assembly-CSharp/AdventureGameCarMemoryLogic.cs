using System;
using UnityEngine;

// Token: 0x020000BB RID: 187
public class AdventureGameCarMemoryLogic : AdventureGameCustomLogic
{
	// Token: 0x060008B6 RID: 2230 RVA: 0x0003BC58 File Offset: 0x00039E58
	public override void OnScenarioShow()
	{
		int num;
		int num2;
		int num3;
		AdventureGameCarLogic.GetBlinkCount(out num, out num2, out num3);
		this.m_nRadioKnobChannel[0] = num - 1;
		this.m_nRadioKnobChannel[1] = num2 - 1;
		this.m_nRadioKnobChannel[2] = num3 - 1;
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x0003BC94 File Offset: 0x00039E94
	private Texture2D GetChannelTexture(int nChannel)
	{
		Texture2D texture2D = Texture2D.whiteTexture;
		if (nChannel < this.radioButtons.Length && this.radioButtons[nChannel] != null)
		{
			texture2D = this.radioButtons[nChannel];
		}
		return texture2D;
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x0003BCCC File Offset: 0x00039ECC
	public override void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
		int i = 0;
		int num = this.radioButtonHotspots.Length;
		while (i < num)
		{
			if (this.radioButtonHotspots[i] != null)
			{
				hUIElement.QueueRenderTextureAtHotSpot(this.radioButtonHotspots[i], this.GetChannelTexture(this.m_nRadioKnobChannel[i]), 1, AdventureGameRenderMode.None);
			}
			i++;
		}
		if (this.radioDialTexture != null)
		{
			Vector3 vector = Vector3.Lerp(AdventureGameCarLogic.l_vMinRadioDialPos, AdventureGameCarLogic.l_vMaxRadioDialPos, (float)(this.m_nRadioKnobChannel[0] + this.m_nRadioKnobChannel[1] + this.m_nRadioKnobChannel[2]) / 21f);
			vector.x = Mathf.Floor(vector.x);
			hUIElement.QueueRenderTexture(vector, this.radioDialTexture, 1, AdventureGameRenderMode.None);
		}
	}

	// Token: 0x0400094E RID: 2382
	public AdventureGameHotSpot[] radioButtonHotspots = new AdventureGameHotSpot[3];

	// Token: 0x0400094F RID: 2383
	public Texture2D radioDialTexture;

	// Token: 0x04000950 RID: 2384
	public Texture2D[] radioButtons = new Texture2D[8];

	// Token: 0x04000951 RID: 2385
	private int[] m_nRadioKnobChannel = new int[3];
}
