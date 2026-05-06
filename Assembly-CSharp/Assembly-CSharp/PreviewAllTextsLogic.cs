using System;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class PreviewAllTextsLogic : MonoBehaviour
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000177 RID: 375 RVA: 0x0000E17A File Offset: 0x0000C37A
	public static PreviewAllTextsLogic Instance
	{
		get
		{
			return PreviewAllTextsLogic.l_hInstance;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000178 RID: 376 RVA: 0x0000E181 File Offset: 0x0000C381
	public static bool IsInitiated
	{
		get
		{
			return PreviewAllTextsLogic.l_hInstance != null;
		}
	}

	// Token: 0x0400042F RID: 1071
	private static PreviewAllTextsLogic l_hInstance;
}
