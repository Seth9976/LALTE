using System;
using Rewired;
using Rewired.Platforms;
using Rewired.Utils;

// Token: 0x020001F9 RID: 505
internal class nwoycjZxFvlmJHOCdBDcaJSmvusR
{
	// Token: 0x06001841 RID: 6209 RVA: 0x0007B828 File Offset: 0x00079A28
	public void CekXrqooVHBsNZKJTZmcznqylLfJ()
	{
		byte[] array = this.KSpyjgkTMBlubbHYnqiKklQABlrJA.ToByteArray();
		Platform effectivePlatform = UnityTools.effectivePlatform;
		int num;
		int num2;
		if (effectivePlatform != Platform.Windows)
		{
			if (effectivePlatform != Platform.OSX)
			{
				if (effectivePlatform != Platform.Linux)
				{
					throw new NotImplementedException();
				}
				num = 4;
				num2 = 8;
			}
			else
			{
				num = 0;
				num2 = 8;
			}
		}
		else
		{
			num = 0;
			num2 = 2;
		}
		this.fglzmfEOoyPgfuHMnpMozEEojdev = (int)BitConverter.ToUInt16(array, num);
		this.LRHglKcJIkjcRnZGpubRXPvWqLOH = (int)BitConverter.ToUInt16(array, num2);
		this.jSInFgIqAEzryjkNVxBboZYUAWHm = new PidVid((ushort)this.LRHglKcJIkjcRnZGpubRXPvWqLOH, (ushort)this.fglzmfEOoyPgfuHMnpMozEEojdev);
		this.aIaaDwCipdQbuRCqWJQJHaCbJoLFA = MiscTools.CreateGuidHashSHA1(this.EJnjLfCGtslkjbotBInCviqMVcNV + this.jSInFgIqAEzryjkNVxBboZYUAWHm.ToString() + this.ghpOrUdHulVFvxJzRJbtvBjJgwGHA.ToString());
		if (string.IsNullOrEmpty(this.cYlSikivReuEbpwKiXNaSazvYBVe))
		{
			this.cYlSikivReuEbpwKiXNaSazvYBVe = this.EJnjLfCGtslkjbotBInCviqMVcNV;
		}
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x0007B8EC File Offset: 0x00079AEC
	public override string CFkORLyqqSbsltjGygjoOQMOMZnI()
	{
		string text = "" + "joystickIndex = " + this.YzVTmTwOrxQxLqzdgInNRXYTGcZB.ToString() + "\n" + "joystickId = " + this.ghpOrUdHulVFvxJzRJbtvBjJgwGHA.ToString() + "\n" + "isGameController = " + this.PZlXeZvYmaTPviSkMAKgzSucLcuc.ToString() + "\n" + "hardwareName = " + this.EJnjLfCGtslkjbotBInCviqMVcNV + "\n" + "friendlyName = " + this.cYlSikivReuEbpwKiXNaSazvYBVe + "\n";
		string text2 = "sdlJoystickGuid = ";
		Guid guid = this.KSpyjgkTMBlubbHYnqiKklQABlrJA;
		string text3 = text + text2 + guid.ToString() + "\n";
		string text4 = "sdlDeviceGuid = ";
		guid = this.YwpRiXiXELrhwAtuNpaPGoomZwBu;
		string text5 = text3 + text4 + guid.ToString() + "\n" + "buttonCount = " + this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb.ToString() + "\n" + "axisCount = " + this.zZjWwYZInyqUlrargVncKPWdDpefA.ToString() + "\n" + "hatCount = " + this.UvagAbLZugugcxuTRTWBBVyzPWOu.ToString() + "\n" + "ballCount = " + this.MdTCIfhXwmBGVDnWXlGLNjESXtihA.ToString() + "\n";
		string text6 = "pidVid = ";
		PidVid pidVid = this.jSInFgIqAEzryjkNVxBboZYUAWHm;
		string text7 = text5 + text6 + pidVid.ToString() + "\n";
		string text8 = "instanceGuid = ";
		guid = this.aIaaDwCipdQbuRCqWJQJHaCbJoLFA;
		return text7 + text8 + guid.ToString() + "\n" + "vendorId = " + this.fglzmfEOoyPgfuHMnpMozEEojdev.ToString() + "\n" + "productId = " + this.LRHglKcJIkjcRnZGpubRXPvWqLOH.ToString() + "\n";
	}

	// Token: 0x04000F08 RID: 3848
	public int YzVTmTwOrxQxLqzdgInNRXYTGcZB;

	// Token: 0x04000F09 RID: 3849
	public int ghpOrUdHulVFvxJzRJbtvBjJgwGHA;

	// Token: 0x04000F0A RID: 3850
	public bool PZlXeZvYmaTPviSkMAKgzSucLcuc;

	// Token: 0x04000F0B RID: 3851
	public string EJnjLfCGtslkjbotBInCviqMVcNV;

	// Token: 0x04000F0C RID: 3852
	public string cYlSikivReuEbpwKiXNaSazvYBVe;

	// Token: 0x04000F0D RID: 3853
	public Guid KSpyjgkTMBlubbHYnqiKklQABlrJA;

	// Token: 0x04000F0E RID: 3854
	public Guid YwpRiXiXELrhwAtuNpaPGoomZwBu;

	// Token: 0x04000F0F RID: 3855
	public int iDYAHgITsXYbPFbMGjEmOEpRCJqCb;

	// Token: 0x04000F10 RID: 3856
	public int zZjWwYZInyqUlrargVncKPWdDpefA;

	// Token: 0x04000F11 RID: 3857
	public int UvagAbLZugugcxuTRTWBBVyzPWOu;

	// Token: 0x04000F12 RID: 3858
	public int MdTCIfhXwmBGVDnWXlGLNjESXtihA;

	// Token: 0x04000F13 RID: 3859
	public PidVid jSInFgIqAEzryjkNVxBboZYUAWHm;

	// Token: 0x04000F14 RID: 3860
	public Guid aIaaDwCipdQbuRCqWJQJHaCbJoLFA;

	// Token: 0x04000F15 RID: 3861
	public int fglzmfEOoyPgfuHMnpMozEEojdev;

	// Token: 0x04000F16 RID: 3862
	public int LRHglKcJIkjcRnZGpubRXPvWqLOH;
}
