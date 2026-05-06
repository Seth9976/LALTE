using System;

namespace System.Net
{
	/// <summary>Specifies the security protocols that are supported by the Schannel security package.</summary>
	// Token: 0x02000596 RID: 1430
	[Flags]
	public enum SecurityProtocolType
	{
		// Token: 0x040019A7 RID: 6567
		SystemDefault = 0,
		/// <summary>Specifies the Secure Socket Layer (SSL) 3.0 security protocol.</summary>
		// Token: 0x040019A8 RID: 6568
		Ssl3 = 48,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.0 security protocol.</summary>
		// Token: 0x040019A9 RID: 6569
		Tls = 192,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.1 security protocol.</summary>
		// Token: 0x040019AA RID: 6570
		Tls11 = 768,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.2 security protocol.</summary>
		// Token: 0x040019AB RID: 6571
		Tls12 = 3072,
		// Token: 0x040019AC RID: 6572
		Tls13 = 12288
	}
}
