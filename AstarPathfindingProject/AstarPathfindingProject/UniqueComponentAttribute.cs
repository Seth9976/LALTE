using System;

namespace Pathfinding
{
	// Token: 0x02000081 RID: 129
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class UniqueComponentAttribute : Attribute
	{
		// Token: 0x040003CF RID: 975
		public string tag;
	}
}
