using System;
using System.Text;

// Token: 0x0200022F RID: 559
internal static class uyyExcQCLLZLXhkELDHddVouejNuA
{
	// Token: 0x06000E22 RID: 3618 RVA: 0x0000A7B4 File Offset: 0x000089B4
	public static string KzCgiGnkMyYMdzPJSquLspGUtOrl(this byte[] A_0)
	{
		string @string = Encoding.UTF8.GetString(A_0);
		return @string.Remove(@string.IndexOf('\0'));
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x0000A7CD File Offset: 0x000089CD
	public static string tZqdsCDUnavoYlEHMKoOPrBGmcTib(this byte[] A_0)
	{
		string @string = Encoding.Unicode.GetString(A_0);
		return @string.Remove(@string.IndexOf('\0'));
	}
}
