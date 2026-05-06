using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x020000FD RID: 253
internal class vOtYTUiYIKUZbeYHKmNTDbjrjvXk : hnHxAgUmUvfrDXFWzgBzzIvvlAIv
{
	// Token: 0x170001AB RID: 427
	// (get) Token: 0x0600097D RID: 2429 RVA: 0x00008256 File Offset: 0x00006456
	// (set) Token: 0x0600097E RID: 2430 RVA: 0x0000825E File Offset: 0x0000645E
	public IntPtr[] qkshjzOVUdcZTvZaRqRgpPKCbVIhA { get; private set; }

	// Token: 0x0600097F RID: 2431 RVA: 0x0002AE50 File Offset: 0x00029050
	public void FawREQQHeBgfMkLmZBzCTsBvUlss(IGMHYdTVWgBBIiWHhbAclxIyitwD A_1)
	{
		A_1.kzArgZbpoFmxRsuYbJtNhtdjvcRN = this;
		Type type = A_1.GetType();
		Dictionary<Type, List<Type>> csaFjKAivkHdXHHWEXDoiMHjQvmP = vOtYTUiYIKUZbeYHKmNTDbjrjvXk.CsaFjKAivkHdXHHWEXDoiMHjQvmP;
		List<Type> list;
		lock (csaFjKAivkHdXHHWEXDoiMHjQvmP)
		{
			if (!vOtYTUiYIKUZbeYHKmNTDbjrjvXk.CsaFjKAivkHdXHHWEXDoiMHjQvmP.TryGetValue(type, ref list))
			{
				Type[] interfaces = type.GetInterfaces();
				list = new List<Type>();
				list.AddRange(interfaces);
				vOtYTUiYIKUZbeYHKmNTDbjrjvXk.CsaFjKAivkHdXHHWEXDoiMHjQvmP.Add(type, list);
				foreach (Type type2 in interfaces)
				{
					if (ZRgkWMqCXFErlwUudWnwHqesCtGJ.GywMuIIDSpvCbygKUXDNaSTjqUsv(type2) == null)
					{
						list.Remove(type2);
					}
					else
					{
						foreach (Type type3 in type2.GetInterfaces())
						{
							list.Remove(type3);
						}
					}
				}
			}
		}
		aoQEJxoKaQKaLqaVIoEyNyWJQCIK aoQEJxoKaQKaLqaVIoEyNyWJQCIK = null;
		foreach (Type type4 in list)
		{
			aoQEJxoKaQKaLqaVIoEyNyWJQCIK aoQEJxoKaQKaLqaVIoEyNyWJQCIK2 = (aoQEJxoKaQKaLqaVIoEyNyWJQCIK)Activator.CreateInstance(ZRgkWMqCXFErlwUudWnwHqesCtGJ.GywMuIIDSpvCbygKUXDNaSTjqUsv(type4).OZZapMhlhfJRtEcokvdNbCQiScWH);
			aoQEJxoKaQKaLqaVIoEyNyWJQCIK2.FawREQQHeBgfMkLmZBzCTsBvUlss(A_1);
			if (aoQEJxoKaQKaLqaVIoEyNyWJQCIK == null)
			{
				aoQEJxoKaQKaLqaVIoEyNyWJQCIK = aoQEJxoKaQKaLqaVIoEyNyWJQCIK2;
				this.orWgqHFDybMrwbyWIwTrEjPJAyjub.Add(UuFCvDhjvxaCUrrRrCIvokVLeEKg.NzYrinuXalCUADmYWwaQmjkoKcTX, aoQEJxoKaQKaLqaVIoEyNyWJQCIK);
			}
			this.orWgqHFDybMrwbyWIwTrEjPJAyjub.Add(ZiNOaFrniKUMktGdWABLCwLpDOLWA.bMvfGlLrzqswWvwSWYsbrjMVmYEG(type4), aoQEJxoKaQKaLqaVIoEyNyWJQCIK2);
			foreach (Type type5 in type4.GetInterfaces())
			{
				if (ZRgkWMqCXFErlwUudWnwHqesCtGJ.GywMuIIDSpvCbygKUXDNaSTjqUsv(type5) != null)
				{
					this.orWgqHFDybMrwbyWIwTrEjPJAyjub.Add(ZiNOaFrniKUMktGdWABLCwLpDOLWA.bMvfGlLrzqswWvwSWYsbrjMVmYEG(type5), aoQEJxoKaQKaLqaVIoEyNyWJQCIK2);
				}
			}
		}
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x00008267 File Offset: 0x00006467
	internal IntPtr BAcvsxIPVIcURcefFRzbxuezLexdA(Type A_1)
	{
		return this.BAcvsxIPVIcURcefFRzbxuezLexdA(ZiNOaFrniKUMktGdWABLCwLpDOLWA.bMvfGlLrzqswWvwSWYsbrjMVmYEG(A_1));
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x0002AFF0 File Offset: 0x000291F0
	internal IntPtr BAcvsxIPVIcURcefFRzbxuezLexdA(Guid A_1)
	{
		aoQEJxoKaQKaLqaVIoEyNyWJQCIK aoQEJxoKaQKaLqaVIoEyNyWJQCIK = this.YllxFJVcUbgeaccCxXQlKojTVjXEA(A_1);
		if (aoQEJxoKaQKaLqaVIoEyNyWJQCIK != null)
		{
			return aoQEJxoKaQKaLqaVIoEyNyWJQCIK.lAZLwWFlntmBotgaWznQtlHJlPXv;
		}
		return IntPtr.Zero;
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x0002B014 File Offset: 0x00029214
	internal aoQEJxoKaQKaLqaVIoEyNyWJQCIK YllxFJVcUbgeaccCxXQlKojTVjXEA(Guid A_1)
	{
		aoQEJxoKaQKaLqaVIoEyNyWJQCIK aoQEJxoKaQKaLqaVIoEyNyWJQCIK;
		this.orWgqHFDybMrwbyWIwTrEjPJAyjub.TryGetValue(A_1, ref aoQEJxoKaQKaLqaVIoEyNyWJQCIK);
		return aoQEJxoKaQKaLqaVIoEyNyWJQCIK;
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x0002B034 File Offset: 0x00029234
	protected override void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (A_1)
		{
			foreach (aoQEJxoKaQKaLqaVIoEyNyWJQCIK aoQEJxoKaQKaLqaVIoEyNyWJQCIK in this.orWgqHFDybMrwbyWIwTrEjPJAyjub.Values)
			{
				aoQEJxoKaQKaLqaVIoEyNyWJQCIK.Dispose();
			}
			this.orWgqHFDybMrwbyWIwTrEjPJAyjub.Clear();
			if (this.bIQiDDtAlCQlDzZTTUemhBJLhWbg != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.bIQiDDtAlCQlDzZTTUemhBJLhWbg);
				this.bIQiDDtAlCQlDzZTTUemhBJLhWbg = IntPtr.Zero;
			}
		}
	}

	// Token: 0x0400086E RID: 2158
	private readonly Dictionary<Guid, aoQEJxoKaQKaLqaVIoEyNyWJQCIK> orWgqHFDybMrwbyWIwTrEjPJAyjub = new Dictionary<Guid, aoQEJxoKaQKaLqaVIoEyNyWJQCIK>();

	// Token: 0x0400086F RID: 2159
	private static readonly Dictionary<Type, List<Type>> CsaFjKAivkHdXHHWEXDoiMHjQvmP = new Dictionary<Type, List<Type>>();

	// Token: 0x04000870 RID: 2160
	private IntPtr bIQiDDtAlCQlDzZTTUemhBJLhWbg;

	// Token: 0x04000871 RID: 2161
	[CompilerGenerated]
	private IntPtr[] KmZQJzNptuVkHcxhReTUfwCqnhrH;
}
