using System;

namespace Pathfinding
{
	// Token: 0x02000050 RID: 80
	internal interface IPathInternals
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003DB RID: 987
		PathHandler PathHandler { get; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003DC RID: 988
		// (set) Token: 0x060003DD RID: 989
		bool Pooled { get; set; }

		// Token: 0x060003DE RID: 990
		void AdvanceState(PathState s);

		// Token: 0x060003DF RID: 991
		void OnEnterPool();

		// Token: 0x060003E0 RID: 992
		void Reset();

		// Token: 0x060003E1 RID: 993
		void ReturnPath();

		// Token: 0x060003E2 RID: 994
		void PrepareBase(PathHandler handler);

		// Token: 0x060003E3 RID: 995
		void Prepare();

		// Token: 0x060003E4 RID: 996
		void Initialize();

		// Token: 0x060003E5 RID: 997
		void Cleanup();

		// Token: 0x060003E6 RID: 998
		void CalculateStep(long targetTick);

		// Token: 0x060003E7 RID: 999
		string DebugString(PathLog logMode);
	}
}
