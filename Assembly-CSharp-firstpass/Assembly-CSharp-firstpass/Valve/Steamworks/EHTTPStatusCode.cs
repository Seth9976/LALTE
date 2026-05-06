using System;

namespace Valve.Steamworks
{
	// Token: 0x020000C1 RID: 193
	public enum EHTTPStatusCode
	{
		// Token: 0x040002C1 RID: 705
		k_EHTTPStatusCodeInvalid,
		// Token: 0x040002C2 RID: 706
		k_EHTTPStatusCode100Continue = 100,
		// Token: 0x040002C3 RID: 707
		k_EHTTPStatusCode101SwitchingProtocols,
		// Token: 0x040002C4 RID: 708
		k_EHTTPStatusCode200OK = 200,
		// Token: 0x040002C5 RID: 709
		k_EHTTPStatusCode201Created,
		// Token: 0x040002C6 RID: 710
		k_EHTTPStatusCode202Accepted,
		// Token: 0x040002C7 RID: 711
		k_EHTTPStatusCode203NonAuthoritative,
		// Token: 0x040002C8 RID: 712
		k_EHTTPStatusCode204NoContent,
		// Token: 0x040002C9 RID: 713
		k_EHTTPStatusCode205ResetContent,
		// Token: 0x040002CA RID: 714
		k_EHTTPStatusCode206PartialContent,
		// Token: 0x040002CB RID: 715
		k_EHTTPStatusCode300MultipleChoices = 300,
		// Token: 0x040002CC RID: 716
		k_EHTTPStatusCode301MovedPermanently,
		// Token: 0x040002CD RID: 717
		k_EHTTPStatusCode302Found,
		// Token: 0x040002CE RID: 718
		k_EHTTPStatusCode303SeeOther,
		// Token: 0x040002CF RID: 719
		k_EHTTPStatusCode304NotModified,
		// Token: 0x040002D0 RID: 720
		k_EHTTPStatusCode305UseProxy,
		// Token: 0x040002D1 RID: 721
		k_EHTTPStatusCode307TemporaryRedirect = 307,
		// Token: 0x040002D2 RID: 722
		k_EHTTPStatusCode400BadRequest = 400,
		// Token: 0x040002D3 RID: 723
		k_EHTTPStatusCode401Unauthorized,
		// Token: 0x040002D4 RID: 724
		k_EHTTPStatusCode402PaymentRequired,
		// Token: 0x040002D5 RID: 725
		k_EHTTPStatusCode403Forbidden,
		// Token: 0x040002D6 RID: 726
		k_EHTTPStatusCode404NotFound,
		// Token: 0x040002D7 RID: 727
		k_EHTTPStatusCode405MethodNotAllowed,
		// Token: 0x040002D8 RID: 728
		k_EHTTPStatusCode406NotAcceptable,
		// Token: 0x040002D9 RID: 729
		k_EHTTPStatusCode407ProxyAuthRequired,
		// Token: 0x040002DA RID: 730
		k_EHTTPStatusCode408RequestTimeout,
		// Token: 0x040002DB RID: 731
		k_EHTTPStatusCode409Conflict,
		// Token: 0x040002DC RID: 732
		k_EHTTPStatusCode410Gone,
		// Token: 0x040002DD RID: 733
		k_EHTTPStatusCode411LengthRequired,
		// Token: 0x040002DE RID: 734
		k_EHTTPStatusCode412PreconditionFailed,
		// Token: 0x040002DF RID: 735
		k_EHTTPStatusCode413RequestEntityTooLarge,
		// Token: 0x040002E0 RID: 736
		k_EHTTPStatusCode414RequestURITooLong,
		// Token: 0x040002E1 RID: 737
		k_EHTTPStatusCode415UnsupportedMediaType,
		// Token: 0x040002E2 RID: 738
		k_EHTTPStatusCode416RequestedRangeNotSatisfiable,
		// Token: 0x040002E3 RID: 739
		k_EHTTPStatusCode417ExpectationFailed,
		// Token: 0x040002E4 RID: 740
		k_EHTTPStatusCode4xxUnknown,
		// Token: 0x040002E5 RID: 741
		k_EHTTPStatusCode429TooManyRequests = 429,
		// Token: 0x040002E6 RID: 742
		k_EHTTPStatusCode500InternalServerError = 500,
		// Token: 0x040002E7 RID: 743
		k_EHTTPStatusCode501NotImplemented,
		// Token: 0x040002E8 RID: 744
		k_EHTTPStatusCode502BadGateway,
		// Token: 0x040002E9 RID: 745
		k_EHTTPStatusCode503ServiceUnavailable,
		// Token: 0x040002EA RID: 746
		k_EHTTPStatusCode504GatewayTimeout,
		// Token: 0x040002EB RID: 747
		k_EHTTPStatusCode505HTTPVersionNotSupported,
		// Token: 0x040002EC RID: 748
		k_EHTTPStatusCode5xxUnknown = 599
	}
}
