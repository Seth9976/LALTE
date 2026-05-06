using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x02000184 RID: 388
internal abstract class LAJPRNzLVAVBVNGChdabLrksNxtr<\u0001, \u0002, \u0003> : FxLVYTyCURCrHWUkznVyLzMhKiPv where \u0001 : class, pfEkINwKGJZTmlVgLWoXJJevscQy<\u0002, \u0003>, new() where \u0002 : struct where \u0003 : struct, qRIYyMzEUYSTwSemkiJVwmItHrSEA
{
	// Token: 0x06000B7C RID: 2940 RVA: 0x0000940C File Offset: 0x0000760C
	protected LAJPRNzLVAVBVNGChdabLrksNxtr(IntPtr A_1)
		: base(A_1)
	{
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x0002E0A8 File Offset: 0x0002C2A8
	protected LAJPRNzLVAVBVNGChdabLrksNxtr(byvVUBNcCwiOuAjAkDeRcCOKUYisA A_1, Guid A_2)
		: base(A_1, A_2)
	{
		LNpbhUpElFPSUyRyHJMbMNWGykJi lnpbhUpElFPSUyRyHJMbMNWGykJi = this.FIANVJAVEhimJapyBgSWJRvICqwZ();
		base.jGFVEGQiMtRPyxSlWsmKTuDPPPAP(lnpbhUpElFPSUyRyHJMbMNWGykJi);
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x0002E0D8 File Offset: 0x0002C2D8
	public unsafe \u0003[] ELyaFPGZhtyNRVICnWMXbLYHCitcb()
	{
		\u0003[] array = LAJPRNzLVAVBVNGChdabLrksNxtr<\u0001, \u0002, \u0003>.nCTQCGsOWJYLKlSdIkaeVOLLgMSB;
		int num = ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<vknzBJqhhTcTYhGJvRqsRnDrGSqA>();
		int num2 = -1;
		base.QjOblSBpOksmRORNaXQmvOXUduHlA(num, IntPtr.Zero, ref num2, 1);
		if (num2 == 0)
		{
			return array;
		}
		vknzBJqhhTcTYhGJvRqsRnDrGSqA* ptr;
		checked
		{
			ptr = stackalloc vknzBJqhhTcTYhGJvRqsRnDrGSqA[unchecked((UIntPtr)num2) * (UIntPtr)sizeof(vknzBJqhhTcTYhGJvRqsRnDrGSqA)];
			base.QjOblSBpOksmRORNaXQmvOXUduHlA(num, (IntPtr)((void*)ptr), ref num2, 0);
			if (num2 == 0)
			{
				return array;
			}
			array = new \u0003[num2];
		}
		for (int i = 0; i < num2; i++)
		{
			\u0003 u = new \u0003();
			u.vGTJFHRuNmaHsCFFdSlPlaXZimk = ptr[i].mPqykyDhUWDJEEXpbMisHZbSHgBQA;
			u.kpgIPrapgiFQfecDGwfvrTjmxEyBA = ptr[i].dyfCdAdbYtcGeaFcbLaQEGUlFWbKc;
			u.sINkHxKbPMImofyLvTAAsrkFOfxB = ptr[i].yoBFpgAxEmWSEIiLRYkhLuNhZBMOA;
			u.SdWykhdLomxmbpsEEuRSFbRHhztJ = ptr[i].SdWykhdLomxmbpsEEuRSFbRHhztJ;
			array[i] = u;
		}
		return array;
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x00009420 File Offset: 0x00007620
	public void lTNDKJTuIDeRDBVmqeNTdhsuxNRz(\u0001 A_1)
	{
		this.qyrdgJsdQgMwJxThSycuqlvAWKyD(ref A_1);
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x0002E1D0 File Offset: 0x0002C3D0
	public \u0001 qyrdgJsdQgMwJxThSycuqlvAWKyD()
	{
		\u0001 u = new \u0001();
		this.qyrdgJsdQgMwJxThSycuqlvAWKyD(ref u);
		return u;
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x0002E1EC File Offset: 0x0002C3EC
	public unsafe void qyrdgJsdQgMwJxThSycuqlvAWKyD(ref \u0001 A_1)
	{
		int num = ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<\u0002>();
		byte* ptr = stackalloc byte[(UIntPtr)(num * 2)];
		base.IEgcgChhdwDVLkMKIIaSUHgZyTQK(num, (IntPtr)((void*)ptr));
		\u0001 u = A_1;
		u.MarshalFrom((IntPtr)((void*)ptr));
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x0000942A File Offset: 0x0000762A
	public FNtRhiSCirDcdfOZTMTcvKPZAaFl klenRevGYyLLBxCEApXhboqoFaBs(string A_1)
	{
		return base.xmpRcapvQQLLUETGTXClZpfNTUjE(this.umBdAMigQGSbapVrvwDxwgdmAcQGA(A_1).mPqykyDhUWDJEEXpbMisHZbSHgBQA, elrYfwXpWKytoEABcAOkpItjhkgi.Byoffset);
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x0000943F File Offset: 0x0000763F
	public UAqiRejrrurgKDNJbZKAMBCPfzzZA VyNChcuZsQqObVvXskBqGrLTKxQf(string A_1)
	{
		return new UAqiRejrrurgKDNJbZKAMBCPfzzZA(this, this.umBdAMigQGSbapVrvwDxwgdmAcQGA(A_1).mPqykyDhUWDJEEXpbMisHZbSHgBQA, elrYfwXpWKytoEABcAOkpItjhkgi.Byoffset);
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x0002E230 File Offset: 0x0002C430
	private ZSYiYmKjcdpcTawssDutnaIaCTxcA umBdAMigQGSbapVrvwDxwgdmAcQGA(string A_1)
	{
		ZSYiYmKjcdpcTawssDutnaIaCTxcA zsyiYmKjcdpcTawssDutnaIaCTxcA;
		if (!this.ijhswpTmXBmfKpljBpUEhfBvoCRN.TryGetValue(A_1, ref zsyiYmKjcdpcTawssDutnaIaCTxcA))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid name [{0}]. Must be in [{1}]", new object[]
			{
				A_1,
				ZiNOaFrniKUMktGdWABLCwLpDOLWA.KkhfMhigmwqOdGFoCBAsYUOMwehhB(";", this.ijhswpTmXBmfKpljBpUEhfBvoCRN.Keys)
			}));
		}
		return zsyiYmKjcdpcTawssDutnaIaCTxcA;
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0002E288 File Offset: 0x0002C488
	private LNpbhUpElFPSUyRyHJMbMNWGykJi FIANVJAVEhimJapyBgSWJRvICqwZ()
	{
		if (this.wCnzVSgehkDWjhDbLhOFfakUeWMM == null)
		{
			if (typeof(XCplRnLlfuSIBIGbjuNlApHRbnLg).IsAssignableFrom(typeof(\u0002)))
			{
				XCplRnLlfuSIBIGbjuNlApHRbnLg xcplRnLlfuSIBIGbjuNlApHRbnLg = (XCplRnLlfuSIBIGbjuNlApHRbnLg)((object)new \u0002());
				this.wCnzVSgehkDWjhDbLhOFfakUeWMM = new LNpbhUpElFPSUyRyHJMbMNWGykJi(xcplRnLlfuSIBIGbjuNlApHRbnLg.sBylmCYTeXpjPeYiZCknlbGuAZIM)
				{
					ydzpriziaDiFQAxdCiVVqkWaBBnjA = ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<\u0002>(),
					iXRevRMreUsteehiMzUYOPPXDbeiA = xcplRnLlfuSIBIGbjuNlApHRbnLg.iXRevRMreUsteehiMzUYOPPXDbeiA
				};
			}
			else
			{
				object[] customAttributes = typeof(\u0002).GetCustomAttributes(typeof(JeKgMSQKPKhxPBTuIPMmWVRUheGK), false);
				if (customAttributes.Length != 1)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The structure [{0}] must be marked with DataFormatAttribute or provide a IDataFormatProvider", new object[] { typeof(\u0002).FullName }));
				}
				this.wCnzVSgehkDWjhDbLhOFfakUeWMM = new LNpbhUpElFPSUyRyHJMbMNWGykJi(((JeKgMSQKPKhxPBTuIPMmWVRUheGK)customAttributes[0]).sBylmCYTeXpjPeYiZCknlbGuAZIM)
				{
					ydzpriziaDiFQAxdCiVVqkWaBBnjA = ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<\u0002>()
				};
				List<ZSYiYmKjcdpcTawssDutnaIaCTxcA> list = new List<ZSYiYmKjcdpcTawssDutnaIaCTxcA>();
				foreach (FieldInfo fieldInfo in typeof(\u0002).GetFields(52))
				{
					object[] customAttributes2 = fieldInfo.GetCustomAttributes(typeof(UbCwQiFFnjSxISaIShkQuXlbeIyn), false);
					if (customAttributes2.Length != 0)
					{
						int num = Marshal.OffsetOf(typeof(\u0002), fieldInfo.Name).ToInt32();
						int num2 = Marshal.SizeOf(fieldInfo.FieldType);
						int num3 = num;
						int num4 = 0;
						foreach (UbCwQiFFnjSxISaIShkQuXlbeIyn ubCwQiFFnjSxISaIShkQuXlbeIyn in customAttributes2)
						{
							num4 += ((ubCwQiFFnjSxISaIShkQuXlbeIyn.waofYztHCGAKUUaZFYQkZDNbNGOn == 0) ? 1 : ubCwQiFFnjSxISaIShkQuXlbeIyn.waofYztHCGAKUUaZFYQkZDNbNGOn);
						}
						int num5 = num2 / num4;
						if (num5 * num4 != num2)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Field [{0}] has incompatible size [{1}] and number of DataObjectAttributes [{2}]", new object[]
							{
								fieldInfo.Name,
								(double)num2 / (double)num4,
								num4
							}));
						}
						int num6 = 0;
						foreach (UbCwQiFFnjSxISaIShkQuXlbeIyn ubCwQiFFnjSxISaIShkQuXlbeIyn2 in customAttributes2)
						{
							num4 = ((ubCwQiFFnjSxISaIShkQuXlbeIyn2.waofYztHCGAKUUaZFYQkZDNbNGOn == 0) ? 1 : ubCwQiFFnjSxISaIShkQuXlbeIyn2.waofYztHCGAKUUaZFYQkZDNbNGOn);
							for (int l = 0; l < num4; l++)
							{
								ZSYiYmKjcdpcTawssDutnaIaCTxcA zsyiYmKjcdpcTawssDutnaIaCTxcA = new ZSYiYmKjcdpcTawssDutnaIaCTxcA(string.IsNullOrEmpty(ubCwQiFFnjSxISaIShkQuXlbeIyn2.aXwFJAqqHQTsnjkYzhSLaoKsstxT) ? Guid.Empty : new Guid(ubCwQiFFnjSxISaIShkQuXlbeIyn2.aXwFJAqqHQTsnjkYzhSLaoKsstxT), num3, ubCwQiFFnjSxISaIShkQuXlbeIyn2.YPSYLSEYTTSoQaQLyPnEoNjsCtTM, ubCwQiFFnjSxISaIShkQuXlbeIyn2.sBylmCYTeXpjPeYiZCknlbGuAZIM, ubCwQiFFnjSxISaIShkQuXlbeIyn2.LIcdkVfpfkkLEPZvJNqUBHQJBSNiA);
								string text = (string.IsNullOrEmpty(ubCwQiFFnjSxISaIShkQuXlbeIyn2.uuauIZaVyjtUOPkuEUasBTziGYSd) ? fieldInfo.Name : ubCwQiFFnjSxISaIShkQuXlbeIyn2.uuauIZaVyjtUOPkuEUasBTziGYSd);
								text = ((num4 == 1) ? text : (text + num6.ToString()));
								zsyiYmKjcdpcTawssDutnaIaCTxcA.uuauIZaVyjtUOPkuEUasBTziGYSd = text;
								list.Add(zsyiYmKjcdpcTawssDutnaIaCTxcA);
								num3 += num5;
								num6++;
							}
						}
					}
				}
				this.wCnzVSgehkDWjhDbLhOFfakUeWMM.iXRevRMreUsteehiMzUYOPPXDbeiA = list.ToArray();
			}
			for (int m = 0; m < this.wCnzVSgehkDWjhDbLhOFfakUeWMM.iXRevRMreUsteehiMzUYOPPXDbeiA.Length; m++)
			{
				ZSYiYmKjcdpcTawssDutnaIaCTxcA zsyiYmKjcdpcTawssDutnaIaCTxcA2 = this.wCnzVSgehkDWjhDbLhOFfakUeWMM.iXRevRMreUsteehiMzUYOPPXDbeiA[m];
				if (this.ijhswpTmXBmfKpljBpUEhfBvoCRN.ContainsKey(zsyiYmKjcdpcTawssDutnaIaCTxcA2.uuauIZaVyjtUOPkuEUasBTziGYSd))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Incorrect field name [{0}]. Field name must be unique", new object[] { zsyiYmKjcdpcTawssDutnaIaCTxcA2.uuauIZaVyjtUOPkuEUasBTziGYSd }));
				}
				this.ijhswpTmXBmfKpljBpUEhfBvoCRN.Add(zsyiYmKjcdpcTawssDutnaIaCTxcA2.uuauIZaVyjtUOPkuEUasBTziGYSd, zsyiYmKjcdpcTawssDutnaIaCTxcA2);
			}
		}
		return this.wCnzVSgehkDWjhDbLhOFfakUeWMM;
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x0002E5EC File Offset: 0x0002C7EC
	private unsafe void ZMofqFyRnQwcuWJmCGvmHzyZmlpN(LNpbhUpElFPSUyRyHJMbMNWGykJi A_1)
	{
		LNpbhUpElFPSUyRyHJMbMNWGykJi.xmddaKKbluVwhJSHmQWyxxmUorvX xmddaKKbluVwhJSHmQWyxxmUorvX = default(LNpbhUpElFPSUyRyHJMbMNWGykJi.xmddaKKbluVwhJSHmQWyxxmUorvX);
		A_1.GwCvTQrkdTHflPYQYQFeZgbiOPMH(ref xmddaKKbluVwhJSHmQWyxxmUorvX);
		string name = typeof(\u0002).Name;
		Console.WriteLine("{0}.dwSize     {1}", name, xmddaKKbluVwhJSHmQWyxxmUorvX.VFolonXzZkMvggjtauVfqdJZNzOT);
		Console.WriteLine("{0}.dwObjSize  {1}", name, xmddaKKbluVwhJSHmQWyxxmUorvX.BpASqnOCcECQyiYWTREOvdkipRDgA);
		Console.WriteLine("{0}.dwFlags    {1} ({2})", name, (int)xmddaKKbluVwhJSHmQWyxxmUorvX.sBylmCYTeXpjPeYiZCknlbGuAZIM, xmddaKKbluVwhJSHmQWyxxmUorvX.sBylmCYTeXpjPeYiZCknlbGuAZIM);
		Console.WriteLine("{0}.dwDataSize {1}", name, xmddaKKbluVwhJSHmQWyxxmUorvX.ydzpriziaDiFQAxdCiVVqkWaBBnjA);
		Console.WriteLine("{0}.dwNumObjs  {1}", name, xmddaKKbluVwhJSHmQWyxxmUorvX.qEpAFlyQQwWoIqpoychcQUYjzZYD);
		Console.WriteLine("{4,32};{0,38};{1,8},{2,8};{3,8}", new object[] { "Guid", "Offset", "Type", "Flags", "Name" });
		ZSYiYmKjcdpcTawssDutnaIaCTxcA.sZLPpjuATPvDhQAoqaxwCciBkuufA* ptr = (ZSYiYmKjcdpcTawssDutnaIaCTxcA.sZLPpjuATPvDhQAoqaxwCciBkuufA*)(void*)xmddaKKbluVwhJSHmQWyxxmUorvX.cUSpYhQAddVLeNzEIjjprKMGSzel;
		for (int i = 0; i < xmddaKKbluVwhJSHmQWyxxmUorvX.qEpAFlyQQwWoIqpoychcQUYjzZYD; i++)
		{
			ZSYiYmKjcdpcTawssDutnaIaCTxcA.sZLPpjuATPvDhQAoqaxwCciBkuufA sZLPpjuATPvDhQAoqaxwCciBkuufA = ptr[i];
			string text = ((sZLPpjuATPvDhQAoqaxwCciBkuufA.vcYCRLBgKjBKqrgNgiOyaCNuPmCu == IntPtr.Zero) ? "" : ((Guid*)(void*)sZLPpjuATPvDhQAoqaxwCciBkuufA.vcYCRLBgKjBKqrgNgiOyaCNuPmCu)->ToString());
			Console.WriteLine("{5,32};{0,38};{1,8},{2:X8};{3:X8} ({4})", new object[]
			{
				text,
				sZLPpjuATPvDhQAoqaxwCciBkuufA.mPqykyDhUWDJEEXpbMisHZbSHgBQA,
				sZLPpjuATPvDhQAoqaxwCciBkuufA.OZZapMhlhfJRtEcokvdNbCQiScWH,
				(int)sZLPpjuATPvDhQAoqaxwCciBkuufA.sBylmCYTeXpjPeYiZCknlbGuAZIM,
				sZLPpjuATPvDhQAoqaxwCciBkuufA.sBylmCYTeXpjPeYiZCknlbGuAZIM,
				A_1.iXRevRMreUsteehiMzUYOPPXDbeiA[i].uuauIZaVyjtUOPkuEUasBTziGYSd
			});
		}
		Console.WriteLine();
	}

	// Token: 0x040017D0 RID: 6096
	private LNpbhUpElFPSUyRyHJMbMNWGykJi wCnzVSgehkDWjhDbLhOFfakUeWMM;

	// Token: 0x040017D1 RID: 6097
	private readonly Dictionary<string, ZSYiYmKjcdpcTawssDutnaIaCTxcA> ijhswpTmXBmfKpljBpUEhfBvoCRN = new Dictionary<string, ZSYiYmKjcdpcTawssDutnaIaCTxcA>();

	// Token: 0x040017D2 RID: 6098
	private static readonly \u0003[] nCTQCGsOWJYLKlSdIkaeVOLLgMSB = new \u0003[0];
}
