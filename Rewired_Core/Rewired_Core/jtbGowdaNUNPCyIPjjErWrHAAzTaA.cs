using System;
using System.Reflection;
using Rewired;

// Token: 0x02000011 RID: 17
[DefaultMember("Item")]
internal struct jtbGowdaNUNPCyIPjjErWrHAAzTaA : IEquatable<jtbGowdaNUNPCyIPjjErWrHAAzTaA>
{
	// Token: 0x1700005F RID: 95
	// (get) Token: 0x0600012E RID: 302 RVA: 0x00011F00 File Offset: 0x00010100
	// (set) Token: 0x0600012F RID: 303 RVA: 0x00011F29 File Offset: 0x00010129
	private ModifierKey ayfqrNCqXSxHiObArMAqAekDfwDfA
	{
		get
		{
			if (A_1 <= 0)
			{
				return this.bGqjcqheUCHzmPcbCsHcuHVdHHqf;
			}
			if (A_1 == 1)
			{
				return this.YbYThfqfbkrBzaJszTExVlZyeQTX;
			}
			if (A_1 >= 2)
			{
				return this.cxweUvBJHITokqtSfYcMCYEIjwcD;
			}
			return this.bGqjcqheUCHzmPcbCsHcuHVdHHqf;
		}
		set
		{
			if (A_1 <= 0)
			{
				this.bGqjcqheUCHzmPcbCsHcuHVdHHqf = value;
			}
			if (A_1 == 1)
			{
				this.YbYThfqfbkrBzaJszTExVlZyeQTX = value;
			}
			if (A_1 >= 2)
			{
				this.cxweUvBJHITokqtSfYcMCYEIjwcD = value;
			}
		}
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00011F4C File Offset: 0x0001014C
	public jtbGowdaNUNPCyIPjjErWrHAAzTaA(ModifierKey A_1, ModifierKey A_2, ModifierKey A_3)
	{
		this.bGqjcqheUCHzmPcbCsHcuHVdHHqf = A_1;
		this.YbYThfqfbkrBzaJszTExVlZyeQTX = A_2;
		this.cxweUvBJHITokqtSfYcMCYEIjwcD = A_3;
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00011F63 File Offset: 0x00010163
	public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
	{
		if (this.bGqjcqheUCHzmPcbCsHcuHVdHHqf != ModifierKey.None)
		{
			this.bGqjcqheUCHzmPcbCsHcuHVdHHqf = ModifierKey.None;
		}
		if (this.YbYThfqfbkrBzaJszTExVlZyeQTX != ModifierKey.None)
		{
			this.YbYThfqfbkrBzaJszTExVlZyeQTX = ModifierKey.None;
		}
		if (this.cxweUvBJHITokqtSfYcMCYEIjwcD != ModifierKey.None)
		{
			this.cxweUvBJHITokqtSfYcMCYEIjwcD = ModifierKey.None;
		}
	}

	// Token: 0x06000132 RID: 306 RVA: 0x000383EC File Offset: 0x000365EC
	public static jtbGowdaNUNPCyIPjjErWrHAAzTaA NhgcKNmXXKfpwVwNNcOugMTFwdnwA(ModifierKeyFlags A_0)
	{
		jtbGowdaNUNPCyIPjjErWrHAAzTaA jtbGowdaNUNPCyIPjjErWrHAAzTaA = default(jtbGowdaNUNPCyIPjjErWrHAAzTaA);
		int num = 0;
		if (Keyboard.ModifierKeyFlagsContain(A_0, ModifierKey.Control))
		{
			jtbGowdaNUNPCyIPjjErWrHAAzTaA.CrrPfRzaEKFaNQIROpDEYzychmrU(num++, ModifierKey.Control);
		}
		if (Keyboard.ModifierKeyFlagsContain(A_0, ModifierKey.Command))
		{
			jtbGowdaNUNPCyIPjjErWrHAAzTaA.CrrPfRzaEKFaNQIROpDEYzychmrU(num++, ModifierKey.Command);
		}
		if (Keyboard.ModifierKeyFlagsContain(A_0, ModifierKey.Alt))
		{
			jtbGowdaNUNPCyIPjjErWrHAAzTaA.CrrPfRzaEKFaNQIROpDEYzychmrU(num++, ModifierKey.Alt);
		}
		if (num >= 3)
		{
			return jtbGowdaNUNPCyIPjjErWrHAAzTaA;
		}
		if (Keyboard.ModifierKeyFlagsContain(A_0, ModifierKey.Shift))
		{
			jtbGowdaNUNPCyIPjjErWrHAAzTaA.CrrPfRzaEKFaNQIROpDEYzychmrU(num++, ModifierKey.Shift);
		}
		return jtbGowdaNUNPCyIPjjErWrHAAzTaA;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00011F92 File Offset: 0x00010192
	public bool Equals(jtbGowdaNUNPCyIPjjErWrHAAzTaA other)
	{
		return this.bGqjcqheUCHzmPcbCsHcuHVdHHqf == other.bGqjcqheUCHzmPcbCsHcuHVdHHqf && this.YbYThfqfbkrBzaJszTExVlZyeQTX == other.YbYThfqfbkrBzaJszTExVlZyeQTX && this.cxweUvBJHITokqtSfYcMCYEIjwcD == other.cxweUvBJHITokqtSfYcMCYEIjwcD;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00011FC0 File Offset: 0x000101C0
	public override bool JjWkTdQVETItmrgOeyhYQuTKZMeJ(object A_1)
	{
		return A_1 != null && A_1 is jtbGowdaNUNPCyIPjjErWrHAAzTaA && this.Equals((jtbGowdaNUNPCyIPjjErWrHAAzTaA)A_1);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00038464 File Offset: 0x00036664
	public override int jfZVtrXAOfVdgXFSafcbjXGiaaTwA()
	{
		return ((17 * 29 + this.bGqjcqheUCHzmPcbCsHcuHVdHHqf.GetHashCode()) * 29 + this.YbYThfqfbkrBzaJszTExVlZyeQTX.GetHashCode()) * 29 + this.cxweUvBJHITokqtSfYcMCYEIjwcD.GetHashCode();
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00011F92 File Offset: 0x00010192
	public static bool UusLimuPmdegZdtcjmsoCMBujHtib(jtbGowdaNUNPCyIPjjErWrHAAzTaA A_0, jtbGowdaNUNPCyIPjjErWrHAAzTaA A_1)
	{
		return A_0.bGqjcqheUCHzmPcbCsHcuHVdHHqf == A_1.bGqjcqheUCHzmPcbCsHcuHVdHHqf && A_0.YbYThfqfbkrBzaJszTExVlZyeQTX == A_1.YbYThfqfbkrBzaJszTExVlZyeQTX && A_0.cxweUvBJHITokqtSfYcMCYEIjwcD == A_1.cxweUvBJHITokqtSfYcMCYEIjwcD;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00011FDB File Offset: 0x000101DB
	public static bool gJYynvhQjjBGhTsHEIgdFOrxGgIJ(jtbGowdaNUNPCyIPjjErWrHAAzTaA A_0, jtbGowdaNUNPCyIPjjErWrHAAzTaA A_1)
	{
		return !jtbGowdaNUNPCyIPjjErWrHAAzTaA.UusLimuPmdegZdtcjmsoCMBujHtib(A_0, A_1);
	}

	// Token: 0x04000060 RID: 96
	public ModifierKey bGqjcqheUCHzmPcbCsHcuHVdHHqf;

	// Token: 0x04000061 RID: 97
	public ModifierKey YbYThfqfbkrBzaJszTExVlZyeQTX;

	// Token: 0x04000062 RID: 98
	public ModifierKey cxweUvBJHITokqtSfYcMCYEIjwcD;
}
