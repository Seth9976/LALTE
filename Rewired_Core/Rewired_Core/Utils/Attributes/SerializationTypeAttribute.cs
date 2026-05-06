using System;

namespace Rewired.Utils.Attributes
{
	// Token: 0x020004F6 RID: 1270
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	[AttributeUsage(4, AllowMultiple = true, Inherited = true)]
	public class SerializationTypeAttribute : Attribute
	{
		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060033E0 RID: 13280 RVA: 0x00036A4B File Offset: 0x00034C4B
		public SerializationTypeAttribute.SerializationType serializationType
		{
			get
			{
				return this._serializationType;
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x00036A53 File Offset: 0x00034C53
		public SerializationTypeAttribute(SerializationTypeAttribute.SerializationType A_1)
		{
			this._serializationType = A_1;
		}

		// Token: 0x04001D37 RID: 7479
		private SerializationTypeAttribute.SerializationType _serializationType;

		// Token: 0x020004F7 RID: 1271
		public enum SerializationType
		{
			// Token: 0x04001D39 RID: 7481
			Default,
			// Token: 0x04001D3A RID: 7482
			Object
		}
	}
}
