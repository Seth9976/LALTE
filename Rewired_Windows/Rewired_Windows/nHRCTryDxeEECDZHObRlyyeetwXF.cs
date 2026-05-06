using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000139 RID: 313
internal static class nHRCTryDxeEECDZHObRlyyeetwXF
{
	// Token: 0x06000AEE RID: 2798 RVA: 0x0002D184 File Offset: 0x0002B384
	public unsafe static int GwmWsJyeJhrdDHNrYMNbMKpQWHMs(CAwdMwtCthcKjXmEmlLjcJodQBjy[] A_0, ref int A_1, int A_2)
	{
		int num;
		fixed (CAwdMwtCthcKjXmEmlLjcJodQBjy[] array = A_0)
		{
			void* ptr;
			if (A_0 == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = (void*)(&array[0]);
			}
			fixed (int* ptr2 = &A_1)
			{
				void* ptr3 = (void*)ptr2;
				num = nHRCTryDxeEECDZHObRlyyeetwXF.jbokljufzAAYGJsqaWEMlQGRqdvV(ptr, ptr3, A_2);
			}
		}
		return num;
	}

	// Token: 0x06000AEF RID: 2799
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputDeviceList")]
	private unsafe static extern int jbokljufzAAYGJsqaWEMlQGRqdvV(void*, void*, int);

	// Token: 0x06000AF0 RID: 2800 RVA: 0x0002D1BC File Offset: 0x0002B3BC
	public unsafe static int wqUUfuVsSiFYnxKinqnqAUkbpLkK(EwVIlRzcokHGPxNjVVbSsSRQJALb[] A_0, ref int A_1, int A_2)
	{
		int num;
		fixed (EwVIlRzcokHGPxNjVVbSsSRQJALb[] array = A_0)
		{
			void* ptr;
			if (A_0 == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = (void*)(&array[0]);
			}
			fixed (int* ptr2 = &A_1)
			{
				void* ptr3 = (void*)ptr2;
				num = nHRCTryDxeEECDZHObRlyyeetwXF.DUejVFRbSdiNVbRLWSYsAFRLdkYU(ptr, ptr3, A_2);
			}
		}
		return num;
	}

	// Token: 0x06000AF1 RID: 2801
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRegisteredRawInputDevices")]
	private unsafe static extern int DUejVFRbSdiNVbRLWSYsAFRLdkYU(void*, void*, int);

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0002D1F4 File Offset: 0x0002B3F4
	public unsafe static int wCdMyBvgOfffZabbdEkPuJQvapYE(IntPtr A_0, empOJMBJYuhnKfpixhymctZPvFIp A_1, IntPtr A_2, ref int A_3)
	{
		int num;
		fixed (int* ptr = &A_3)
		{
			void* ptr2 = (void*)ptr;
			num = nHRCTryDxeEECDZHObRlyyeetwXF.cBLpAZFIXOMLSTwzlxJbBJmBdQzP((void*)A_0, (int)A_1, (void*)A_2, ptr2);
		}
		return num;
	}

	// Token: 0x06000AF3 RID: 2803
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputDeviceInfoW")]
	private unsafe static extern int cBLpAZFIXOMLSTwzlxJbBJmBdQzP(void*, int, void*, void*);

	// Token: 0x06000AF4 RID: 2804 RVA: 0x0002D21C File Offset: 0x0002B41C
	public unsafe static iIEIluMazGLsFoJOTPqWxecwUbky pctBynUXMYvavNJUMrxhHbrpBQtM(EwVIlRzcokHGPxNjVVbSsSRQJALb[] A_0, int A_1, int A_2)
	{
		iIEIluMazGLsFoJOTPqWxecwUbky iIEIluMazGLsFoJOTPqWxecwUbky;
		fixed (EwVIlRzcokHGPxNjVVbSsSRQJALb[] array = A_0)
		{
			void* ptr;
			if (A_0 == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = (void*)(&array[0]);
			}
			iIEIluMazGLsFoJOTPqWxecwUbky = nHRCTryDxeEECDZHObRlyyeetwXF.YlwtaENGtJnurAFFHdcLDAcEFoHZA(ptr, A_1, A_2);
		}
		return iIEIluMazGLsFoJOTPqWxecwUbky;
	}

	// Token: 0x06000AF5 RID: 2805
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "RegisterRawInputDevices")]
	private unsafe static extern iIEIluMazGLsFoJOTPqWxecwUbky YlwtaENGtJnurAFFHdcLDAcEFoHZA(void*, int, int);

	// Token: 0x06000AF6 RID: 2806 RVA: 0x0002D24C File Offset: 0x0002B44C
	public unsafe static int MmHZNKOasRpYLiAOvjGCoDSbNJNL(yFgBvddnftZHGlAoIfCrwdJMTGiR[] A_0, ref int A_1, int A_2)
	{
		int num;
		fixed (yFgBvddnftZHGlAoIfCrwdJMTGiR[] array = A_0)
		{
			void* ptr;
			if (A_0 == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = (void*)(&array[0]);
			}
			fixed (int* ptr2 = &A_1)
			{
				void* ptr3 = (void*)ptr2;
				num = nHRCTryDxeEECDZHObRlyyeetwXF.eVofXNjvpzVkZgoXCbakFJZoIQpg(ptr, ptr3, A_2);
			}
		}
		return num;
	}

	// Token: 0x06000AF7 RID: 2807
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputBuffer")]
	private unsafe static extern int eVofXNjvpzVkZgoXCbakFJZoIQpg(void*, void*, int);

	// Token: 0x06000AF8 RID: 2808 RVA: 0x0002D284 File Offset: 0x0002B484
	public unsafe static int xwsnJokUCzNmeBGYlxrEfIBlaNReA(IntPtr A_0, jmMEtSbqECMmCEjgPwwJQlQfqEBR A_1, IntPtr A_2, ref int A_3, int A_4)
	{
		int num;
		fixed (int* ptr = &A_3)
		{
			void* ptr2 = (void*)ptr;
			num = nHRCTryDxeEECDZHObRlyyeetwXF.XAXAKSdsldqLsJHXjjyWglOGhzIw((void*)A_0, (int)A_1, (void*)A_2, ptr2, A_4);
		}
		return num;
	}

	// Token: 0x06000AF9 RID: 2809
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputData")]
	private unsafe static extern int XAXAKSdsldqLsJHXjjyWglOGhzIw(void*, int, void*, void*, int);
}
