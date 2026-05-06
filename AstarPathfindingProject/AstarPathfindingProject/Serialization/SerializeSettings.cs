using System;

namespace Pathfinding.Serialization
{
	// Token: 0x020000AD RID: 173
	public class SerializeSettings
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00033C07 File Offset: 0x00031E07
		public static SerializeSettings Settings
		{
			get
			{
				return new SerializeSettings
				{
					nodes = false
				};
			}
		}

		// Token: 0x040004A4 RID: 1188
		public bool nodes = true;

		// Token: 0x040004A5 RID: 1189
		[Obsolete("There is no support for pretty printing the json anymore")]
		public bool prettyPrint;

		// Token: 0x040004A6 RID: 1190
		public bool editorSettings;
	}
}
