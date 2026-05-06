using System;

namespace UnityEngine.Formats.Fbx.Exporter
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	internal struct StringPair
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public string FBXObjectName
		{
			get
			{
				return this.m_fbxObjectName;
			}
			set
			{
				this.m_fbxObjectName = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
		public string UnityObjectName
		{
			get
			{
				return this.m_unityObjectName;
			}
			set
			{
				this.m_unityObjectName = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private string m_fbxObjectName;

		// Token: 0x04000002 RID: 2
		private string m_unityObjectName;
	}
}
