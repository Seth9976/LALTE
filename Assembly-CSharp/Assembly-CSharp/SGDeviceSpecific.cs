using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class SGDeviceSpecific
{
	// Token: 0x1700000A RID: 10
	// (get) Token: 0x060002B0 RID: 688 RVA: 0x00013D0E File Offset: 0x00011F0E
	// (set) Token: 0x060002B1 RID: 689 RVA: 0x00013D16 File Offset: 0x00011F16
	public int SCREEN_WIDTH { get; private set; }

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060002B2 RID: 690 RVA: 0x00013D1F File Offset: 0x00011F1F
	// (set) Token: 0x060002B3 RID: 691 RVA: 0x00013D27 File Offset: 0x00011F27
	public int SCREEN_HEIGHT { get; private set; }

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x060002B4 RID: 692 RVA: 0x00013D30 File Offset: 0x00011F30
	// (set) Token: 0x060002B5 RID: 693 RVA: 0x00013D38 File Offset: 0x00011F38
	public int UI_SCREEN_HEIGHT { get; private set; }

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060002B6 RID: 694 RVA: 0x00013D41 File Offset: 0x00011F41
	// (set) Token: 0x060002B7 RID: 695 RVA: 0x00013D49 File Offset: 0x00011F49
	public int UI_SCREEN_WIDTH { get; private set; }

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x00013D52 File Offset: 0x00011F52
	// (set) Token: 0x060002B9 RID: 697 RVA: 0x00013D5A File Offset: 0x00011F5A
	public float UI_SCREEN_RESOLUTION_SCALER { get; private set; }

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060002BA RID: 698 RVA: 0x00013D63 File Offset: 0x00011F63
	// (set) Token: 0x060002BB RID: 699 RVA: 0x00013D6B File Offset: 0x00011F6B
	public int MINIVIEW_WIDTH { get; private set; }

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060002BC RID: 700 RVA: 0x00013D74 File Offset: 0x00011F74
	// (set) Token: 0x060002BD RID: 701 RVA: 0x00013D7C File Offset: 0x00011F7C
	public int MINIVIEW_HEIGHT { get; private set; }

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060002BE RID: 702 RVA: 0x00013D85 File Offset: 0x00011F85
	public float MINIVIEW_ASPECT
	{
		get
		{
			if (this.m_fCustomMiniViewAspect <= 0f)
			{
				return 1f;
			}
			return this.m_fCustomMiniViewAspect;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x060002BF RID: 703 RVA: 0x00013DA0 File Offset: 0x00011FA0
	public GameplaySettings.MiniViewResolution MINIVIEW_RESOLUTION
	{
		get
		{
			return this.m_nMiniViewResolution;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x060002C0 RID: 704 RVA: 0x00013DA8 File Offset: 0x00011FA8
	// (set) Token: 0x060002C1 RID: 705 RVA: 0x00013DB0 File Offset: 0x00011FB0
	public int GAMEVIEW_WIDTH { get; private set; }

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x060002C2 RID: 706 RVA: 0x00013DB9 File Offset: 0x00011FB9
	// (set) Token: 0x060002C3 RID: 707 RVA: 0x00013DC1 File Offset: 0x00011FC1
	public int GAMEVIEW_HEIGHT { get; private set; }

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060002C4 RID: 708 RVA: 0x00013DCA File Offset: 0x00011FCA
	// (set) Token: 0x060002C5 RID: 709 RVA: 0x00013DD2 File Offset: 0x00011FD2
	public float GAMEVIEW_RESOLUTION_SCALER
	{
		get
		{
			return this.m_fGameViewResolutionScaler;
		}
		private set
		{
			this.m_fGameViewResolutionScaler = value;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060002C6 RID: 710 RVA: 0x00013DDB File Offset: 0x00011FDB
	// (set) Token: 0x060002C7 RID: 711 RVA: 0x00013DE3 File Offset: 0x00011FE3
	public float GAMEVIEW_ASPECT_16_9_SCALER { get; private set; }

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x060002C8 RID: 712 RVA: 0x00013DEC File Offset: 0x00011FEC
	// (set) Token: 0x060002C9 RID: 713 RVA: 0x00013DF4 File Offset: 0x00011FF4
	public float SCREEN_RESOLUTION_SCALER { get; private set; }

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x060002CA RID: 714 RVA: 0x00013DFD File Offset: 0x00011FFD
	// (set) Token: 0x060002CB RID: 715 RVA: 0x00013E05 File Offset: 0x00012005
	public float MINI_VIEW_UI_RESOLUTION_SCALER { get; private set; }

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060002CC RID: 716 RVA: 0x00013E0E File Offset: 0x0001200E
	public int GAMEVIEW_RENDER_WIDTH
	{
		get
		{
			return this.m_nGameViewRenderWidth;
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060002CD RID: 717 RVA: 0x00013E16 File Offset: 0x00012016
	public int GAMEVIEW_RENDER_HEIGHT
	{
		get
		{
			return this.m_nGameViewRenderHeight;
		}
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00013E20 File Offset: 0x00012020
	public void Init()
	{
		Resolution[] resolutions = Screen.resolutions;
		for (int i = 0; i < resolutions.Length; i++)
		{
			if (this.GetSupportedResolutionIndex(resolutions[i].width, resolutions[i].height) == -1)
			{
				SGDeviceSpecific.VIDEORESOLUTION videoresolution = new SGDeviceSpecific.VIDEORESOLUTION();
				videoresolution.nWidth = resolutions[i].width;
				videoresolution.nHeight = resolutions[i].height;
				videoresolution.sOptionText = videoresolution.nWidth.ToString() + " x " + videoresolution.nHeight.ToString();
				this.m_hSupportedResolutions.Add(videoresolution);
			}
		}
		if (this.m_hSupportedResolutions.Count == 0)
		{
			this.m_hSupportedResolutions.Add(new SGDeviceSpecific.VIDEORESOLUTION(1024, 768, "1024 x 768"));
			this.m_hSupportedResolutions.Add(new SGDeviceSpecific.VIDEORESOLUTION(1280, 720, "1280 x 720"));
			this.m_hSupportedResolutions.Add(new SGDeviceSpecific.VIDEORESOLUTION(1920, 1080, "1920 x 1080"));
			this.m_hSupportedResolutions.Add(new SGDeviceSpecific.VIDEORESOLUTION(2560, 1440, "2560 x 1440"));
			this.m_hSupportedResolutions.Add(new SGDeviceSpecific.VIDEORESOLUTION(3440, 1440, "3440 x 1440"));
		}
		else if (this.m_hSupportedResolutions.Count < 5)
		{
			int num = 0;
			while (this.m_hSupportedResolutions.Count < 5)
			{
				this.m_hSupportedResolutions.Add(this.m_hSupportedResolutions[num++ % this.m_hSupportedResolutions.Count]);
			}
		}
		this.SetValues();
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00013FC0 File Offset: 0x000121C0
	public void SetMiniViewSize(int nSize, GameplaySettings.MiniViewResolution nMiniViewResolution)
	{
		if (this.m_nMiniViewSize != nSize || this.m_nCustomMiniViewWidth != 0 || this.m_nCustomMiniViewHeight != 0)
		{
			this.m_nMiniViewSize = nSize;
			this.m_nMiniViewResolution = nMiniViewResolution;
			this.m_nCustomMiniViewWidth = (this.m_nCustomMiniViewHeight = 0);
			this.m_bValuesDirty = true;
		}
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0001400C File Offset: 0x0001220C
	public void SetCustomMiniViewSize(int nCustomMiniViewWidth, int nCustomMiniViewHeight, GameplaySettings.MiniViewResolution nMiniViewResolution)
	{
		if (this.m_fCustomMiniViewAspect != 0f || this.m_nCustomMiniViewWidth != nCustomMiniViewWidth || this.m_nCustomMiniViewHeight != nCustomMiniViewHeight)
		{
			this.m_bValuesDirty = true;
			this.m_fCustomMiniViewAspect = 0f;
			this.m_nCustomMiniViewWidth = nCustomMiniViewWidth;
			this.m_nCustomMiniViewHeight = nCustomMiniViewHeight;
			this.m_nMiniViewResolution = nMiniViewResolution;
		}
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00014060 File Offset: 0x00012260
	public void SetCustomMiniViewAspect(float fAspect)
	{
		if (this.m_fCustomMiniViewAspect != fAspect || this.m_nCustomMiniViewWidth != 0 || this.m_nCustomMiniViewHeight != 0)
		{
			this.m_fCustomMiniViewAspect = fAspect;
			this.m_nCustomMiniViewWidth = (this.m_nCustomMiniViewHeight = 0);
			this.m_bValuesDirty = true;
		}
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x000140A4 File Offset: 0x000122A4
	public void SetCustomGameViewSize(int nCustomGameViewWidth, int nCustomGameViewHeight, SGDeviceSpecific.CustomResolutionHandling nResolutionHandling)
	{
		if (this.m_fCustomAspectRatio != 0f || this.m_nCustomGameViewWidth != nCustomGameViewWidth || this.m_nCustomGameViewHeight != nCustomGameViewHeight || this.m_bValuesDirty || this.m_nResolutionHandling != nResolutionHandling)
		{
			this.m_bValuesDirty = true;
			this.m_fCustomAspectRatio = 0f;
			this.m_nCustomGameViewWidth = nCustomGameViewWidth;
			this.m_nNativeWidth = nCustomGameViewWidth;
			this.m_nCustomGameViewHeight = nCustomGameViewHeight;
			this.m_nNativeHeight = nCustomGameViewHeight;
			this.m_nResolutionHandling = nResolutionHandling;
		}
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x0001411C File Offset: 0x0001231C
	public void SetCustomGameViewAspect(float fAspect, int nNativeWidth, int nNativeHeight, SGDeviceSpecific.CustomResolutionHandling nResolutionHandling)
	{
		if (this.m_fCustomAspectRatio != fAspect || this.m_nCustomGameViewWidth != 0 || this.m_nCustomGameViewHeight != 0 || this.m_bValuesDirty || this.m_nResolutionHandling != nResolutionHandling)
		{
			this.m_bValuesDirty = true;
			this.m_fCustomAspectRatio = fAspect;
			this.m_nNativeWidth = nNativeWidth;
			this.m_nNativeHeight = nNativeHeight;
			this.m_nResolutionHandling = nResolutionHandling;
			this.m_nCustomGameViewWidth = (this.m_nCustomGameViewHeight = 0);
		}
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00014188 File Offset: 0x00012388
	public void ResetCustomValues()
	{
		if (this.m_fCustomAspectRatio != 0f || this.m_nCustomGameViewWidth != 0 || this.m_nCustomGameViewHeight != 0)
		{
			this.m_bValuesDirty = true;
			this.m_fCustomAspectRatio = 0f;
			this.m_nNativeWidth = (this.m_nNativeHeight = 0);
			this.m_nCustomGameViewWidth = (this.m_nCustomGameViewHeight = 0);
		}
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x000141E4 File Offset: 0x000123E4
	private void SetValues()
	{
		this.SCREEN_WIDTH = Screen.width;
		this.SCREEN_HEIGHT = Screen.height;
		this.GAMEVIEW_WIDTH = this.SCREEN_WIDTH;
		this.GAMEVIEW_HEIGHT = this.SCREEN_HEIGHT;
		int num = this.SCREEN_WIDTH;
		int num2 = this.SCREEN_HEIGHT;
		float num3 = 1.7777778f;
		if ((float)num > (float)num2 * num3)
		{
			num = Mathf.FloorToInt((float)num2 * num3);
		}
		else
		{
			float num4 = (float)num / ((float)num2 * num3);
			num2 = Mathf.FloorToInt((float)num2 * num4);
		}
		this.UI_SCREEN_WIDTH = num;
		this.UI_SCREEN_HEIGHT = num2;
		this.UI_SCREEN_RESOLUTION_SCALER = (float)num2 / 1080f;
		float num5 = ((this.m_nCustomGameViewWidth > 0 && this.m_nCustomGameViewHeight > 0) ? ((float)this.m_nCustomGameViewWidth / (float)this.m_nCustomGameViewHeight) : this.m_fCustomAspectRatio);
		int screen_WIDTH = this.SCREEN_WIDTH;
		int num6 = this.SCREEN_HEIGHT;
		if (this.m_nResolutionHandling == SGDeviceSpecific.CustomResolutionHandling.Relative1080p_DocumentClamp && num5 > 0f)
		{
			float num7 = 240f;
			float num8 = ((float)num6 * num5 * (1080f / (float)num6) + num7) / 1080f;
			if ((float)screen_WIDTH < (float)num6 * num8)
			{
				num6 = Mathf.RoundToInt((float)screen_WIDTH / num8);
			}
		}
		if (num5 > 0f)
		{
			Rect rectWithAspect = SGHelpers.GetRectWithAspect(new Rect(0f, 0f, (float)screen_WIDTH, (float)num6), num5);
			this.GAMEVIEW_WIDTH = Mathf.RoundToInt(rectWithAspect.width);
			this.GAMEVIEW_HEIGHT = Mathf.RoundToInt(rectWithAspect.height);
			if (this.m_nNativeWidth > 0 && this.m_nNativeHeight > 0 && this.m_nResolutionHandling == SGDeviceSpecific.CustomResolutionHandling.AbsoluteIntegerScaleGameView)
			{
				int num9 = Mathf.Max(1, Mathf.FloorToInt((float)this.GAMEVIEW_HEIGHT / (float)this.m_nNativeHeight));
				this.GAMEVIEW_WIDTH = this.m_nNativeWidth * num9;
				this.GAMEVIEW_HEIGHT = this.m_nNativeHeight * num9;
			}
		}
		this.GAMEVIEW_WIDTH -= this.GAMEVIEW_WIDTH % 2;
		this.GAMEVIEW_HEIGHT -= this.GAMEVIEW_HEIGHT % 2;
		if (this.m_nCustomGameViewWidth > 0 && this.m_nCustomGameViewHeight > 0)
		{
			float num10 = (float)this.m_nCustomGameViewWidth / (float)this.m_nCustomGameViewHeight;
			Rect rect;
			if (this.m_nResolutionHandling == SGDeviceSpecific.CustomResolutionHandling.AbsoluteIntegerScaleGameView)
			{
				rect = SGHelpers.GetRectWithAspect(new Rect(0f, 0f, (float)this.m_nCustomGameViewWidth, (float)this.m_nCustomGameViewHeight), num10);
			}
			else
			{
				float num11 = (float)this.m_nCustomGameViewHeight / 1080f;
				if (this.GAMEVIEW_HEIGHT > 1080)
				{
					num11 *= 1080f / (float)this.GAMEVIEW_HEIGHT;
				}
				rect = SGHelpers.GetRectWithAspect(new Rect(0f, 0f, (float)screen_WIDTH * num11, (float)num6 * num11), num10);
			}
			this.m_nGameViewRenderWidth = Mathf.RoundToInt(rect.width);
			this.m_nGameViewRenderHeight = Mathf.RoundToInt(rect.height);
			this.m_nGameViewRenderWidth -= this.m_nGameViewRenderWidth % 2;
			this.m_nGameViewRenderHeight -= this.m_nGameViewRenderHeight % 2;
		}
		else
		{
			this.m_nGameViewRenderWidth = this.GAMEVIEW_WIDTH;
			this.m_nGameViewRenderHeight = this.GAMEVIEW_HEIGHT;
		}
		this.GAMEVIEW_RESOLUTION_SCALER = (float)this.m_nGameViewRenderHeight / 1080f;
		this.GAMEVIEW_ASPECT_16_9_SCALER = (float)this.GAMEVIEW_WIDTH / (float)this.GAMEVIEW_HEIGHT / 1.7777778f;
		this.SCREEN_RESOLUTION_SCALER = (float)this.SCREEN_HEIGHT / 1080f;
		float num12 = 96f * this.SCREEN_RESOLUTION_SCALER / (float)this.SCREEN_WIDTH;
		float num13 = 104f * this.SCREEN_RESOLUTION_SCALER / (float)this.SCREEN_HEIGHT;
		Mathf.Max((float)this.m_nMiniViewSize * this.SCREEN_RESOLUTION_SCALER, 1f);
		float num14 = Mathf.Max((float)this.m_nMiniViewSize * this.SCREEN_RESOLUTION_SCALER, 1f);
		float num15 = ((this.m_fCustomMiniViewAspect > 0f) ? this.m_fCustomMiniViewAspect : (-1f));
		Rect rectWithAspect2 = SGHelpers.GetRectWithAspect(new Rect(0f, 0f, num14, num14), num15);
		if (this.m_nCustomMiniViewWidth != 0 && this.m_nCustomMiniViewHeight != 0)
		{
			int nCustomMiniViewWidth = this.m_nCustomMiniViewWidth;
			num14 = (float)this.m_nCustomMiniViewHeight;
			num15 = (float)this.m_nCustomMiniViewWidth / Mathf.Max((float)this.m_nCustomMiniViewHeight, 1f);
			rectWithAspect2 = new Rect(0f, 0f, (float)this.m_nCustomMiniViewWidth, (float)this.m_nCustomMiniViewHeight);
		}
		int num16 = Mathf.RoundToInt(rectWithAspect2.width);
		int num17 = Mathf.RoundToInt(rectWithAspect2.height);
		num16 -= num16 % 2;
		num17 -= num17 % 2;
		this.MINIVIEW_WIDTH = Mathf.Max(num16, 1);
		this.MINIVIEW_HEIGHT = Mathf.Max(num17, 1);
		this.MINI_VIEW_UI_RESOLUTION_SCALER = (float)this.MINIVIEW_HEIGHT / 1080f;
		this.m_bValuesDirty = false;
		UIElement.OnResolutionChanged(this);
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00014678 File Offset: 0x00012878
	public Vector2 GetScreenPixelPosFromGameViewPixelPos(Vector2 vGameViewPixelPos, bool bClampToScreen = false)
	{
		float num = (float)Screen.width;
		float num2 = (float)Screen.height;
		vGameViewPixelPos.x += num * 0.5f - (float)this.GAMEVIEW_WIDTH * 0.5f;
		vGameViewPixelPos.y += num2 * 0.5f - (float)this.GAMEVIEW_HEIGHT * 0.5f;
		if (bClampToScreen)
		{
			vGameViewPixelPos.x = Mathf.Clamp(vGameViewPixelPos.x, 0f, num);
			vGameViewPixelPos.y = Mathf.Clamp(vGameViewPixelPos.y, 0f, num2);
		}
		return vGameViewPixelPos;
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00014707 File Offset: 0x00012907
	public bool IsResolutionChanged()
	{
		bool flag = this.SCREEN_WIDTH != Screen.width || this.SCREEN_HEIGHT != Screen.height || this.m_bValuesDirty;
		if (flag)
		{
			this.SetValues();
		}
		return flag;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00014735 File Offset: 0x00012935
	public void TriggerResolutionChangeCallback()
	{
		if (this.OnResolutionChanged != null)
		{
			this.OnResolutionChanged();
		}
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x0001474C File Offset: 0x0001294C
	public int GetSupportedResolutionIndex(int nWidth, int nHeight)
	{
		int num = -1;
		for (int i = 0; i < this.m_hSupportedResolutions.Count; i++)
		{
			if (nWidth == this.m_hSupportedResolutions[i].nWidth && nHeight == this.m_hSupportedResolutions[i].nHeight)
			{
				num = i;
				break;
			}
		}
		return num;
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0001479E File Offset: 0x0001299E
	public SGDeviceSpecific.VIDEORESOLUTION GetSupportedResolution(int nRelativeIndex)
	{
		while (nRelativeIndex < 0)
		{
			nRelativeIndex += this.m_hSupportedResolutions.Count;
		}
		return this.m_hSupportedResolutions[nRelativeIndex % this.m_hSupportedResolutions.Count];
	}

	// Token: 0x04000511 RID: 1297
	private float m_fGameViewResolutionScaler = 1f;

	// Token: 0x04000515 RID: 1301
	private float m_fCustomAspectRatio;

	// Token: 0x04000516 RID: 1302
	private int m_nCustomGameViewWidth;

	// Token: 0x04000517 RID: 1303
	private int m_nCustomGameViewHeight;

	// Token: 0x04000518 RID: 1304
	private int m_nGameViewRenderWidth;

	// Token: 0x04000519 RID: 1305
	private int m_nGameViewRenderHeight;

	// Token: 0x0400051A RID: 1306
	private int m_nNativeWidth;

	// Token: 0x0400051B RID: 1307
	private int m_nNativeHeight;

	// Token: 0x0400051C RID: 1308
	private SGDeviceSpecific.CustomResolutionHandling m_nResolutionHandling;

	// Token: 0x0400051D RID: 1309
	private int m_nMiniViewSize = 400;

	// Token: 0x0400051E RID: 1310
	private GameplaySettings.MiniViewResolution m_nMiniViewResolution = GameplaySettings.MiniViewResolution.Low;

	// Token: 0x0400051F RID: 1311
	private int m_nCustomMiniViewWidth;

	// Token: 0x04000520 RID: 1312
	private int m_nCustomMiniViewHeight;

	// Token: 0x04000521 RID: 1313
	private float m_fCustomMiniViewAspect;

	// Token: 0x04000522 RID: 1314
	private bool m_bValuesDirty;

	// Token: 0x04000523 RID: 1315
	private List<SGDeviceSpecific.VIDEORESOLUTION> m_hSupportedResolutions = new List<SGDeviceSpecific.VIDEORESOLUTION>();

	// Token: 0x04000524 RID: 1316
	public SGDeviceSpecific.OnResolutionChangedCallback OnResolutionChanged;

	// Token: 0x0200022A RID: 554
	public class VIDEORESOLUTION
	{
		// Token: 0x06001B1F RID: 6943 RVA: 0x000E0D3B File Offset: 0x000DEF3B
		public VIDEORESOLUTION()
		{
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000E0D64 File Offset: 0x000DEF64
		public VIDEORESOLUTION(int nWidth, int nHeight, string sOptionText)
		{
			this.nWidth = nWidth;
			this.nHeight = nHeight;
			this.sOptionText = sOptionText;
		}

		// Token: 0x040020A8 RID: 8360
		public int nWidth = 1920;

		// Token: 0x040020A9 RID: 8361
		public int nHeight = 1080;

		// Token: 0x040020AA RID: 8362
		public string sOptionText = "1920 x 1080";
	}

	// Token: 0x0200022B RID: 555
	public enum CustomResolutionHandling
	{
		// Token: 0x040020AC RID: 8364
		Relative1080p,
		// Token: 0x040020AD RID: 8365
		AbsoluteIntegerScaleGameView,
		// Token: 0x040020AE RID: 8366
		Relative1080p_DocumentClamp
	}

	// Token: 0x0200022C RID: 556
	// (Invoke) Token: 0x06001B22 RID: 6946
	public delegate void OnResolutionChangedCallback();
}
