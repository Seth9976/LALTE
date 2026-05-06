using System;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000493 RID: 1171
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class DualThreadLowLevelInputEventQueue : IDisposable
	{
		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002F3C RID: 12092 RVA: 0x000325C9 File Offset: 0x000307C9
		public uint lastProcessedEventId
		{
			get
			{
				return this.PhZxfJmXkDGZqEsVfEZjlgoBnuAo;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002F3D RID: 12093 RVA: 0x000B4D3C File Offset: 0x000B2F3C
		public int count
		{
			get
			{
				object obj = this.aRFpXQjcRYMUPPcTwJgOfexChhobA;
				int count;
				lock (obj)
				{
					count = this.jsPoDojYNLcYAsQmPHlmIUaGySKb.Count;
				}
				return count;
			}
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000B4D7C File Offset: 0x000B2F7C
		public DualThreadLowLevelInputEventQueue(int A_1, int A_2, int A_3, int A_4)
		{
			this.jsPoDojYNLcYAsQmPHlmIUaGySKb = new LowLevelInputEventQueue(A_1, A_2, A_3, A_4);
			this.YJYoXJFdfVYvQwJcDAGYQlCQshzH = new LowLevelInputEventQueue(A_1, A_2, A_3, A_4);
			this.aRFpXQjcRYMUPPcTwJgOfexChhobA = new object();
			this.RspkOWiejxDkVnlDnmGgtWEsOlcn = new DualThreadLowLevelInputEventQueue.tFyONNEYJYMbxdrsgeRcmcymuojH(this.aRFpXQjcRYMUPPcTwJgOfexChhobA);
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000325D1 File Offset: 0x000307D1
		public DualThreadLowLevelInputEventQueue.INewEventWrapper T_CreateEvent()
		{
			this.RspkOWiejxDkVnlDnmGgtWEsOlcn.Lock();
			this.RspkOWiejxDkVnlDnmGgtWEsOlcn.item = this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.CreateEvent();
			return this.RspkOWiejxDkVnlDnmGgtWEsOlcn;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000B4DCC File Offset: 0x000B2FCC
		public void Update()
		{
			object obj = this.aRFpXQjcRYMUPPcTwJgOfexChhobA;
			lock (obj)
			{
				this.jsPoDojYNLcYAsQmPHlmIUaGySKb.CopyNewEventsFrom(this.YJYoXJFdfVYvQwJcDAGYQlCQshzH);
			}
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000B4E10 File Offset: 0x000B3010
		public void Clear()
		{
			object obj = this.aRFpXQjcRYMUPPcTwJgOfexChhobA;
			lock (obj)
			{
				this.StopProcessingEvents();
				this.jsPoDojYNLcYAsQmPHlmIUaGySKb.Clear();
				this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.Clear();
			}
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000B4E60 File Offset: 0x000B3060
		public bool ProcessNewEvents()
		{
			if (this.EEKoMyXttkcfpWbJKUshGfMhLwMr == 0)
			{
				this.Update();
				int num = this.jsPoDojYNLcYAsQmPHlmIUaGySKb.FindNextIndex(this.PhZxfJmXkDGZqEsVfEZjlgoBnuAo);
				if (num < 0)
				{
					this.currentEvent = default(LowLevelInputEvent);
					return false;
				}
				this.EEKoMyXttkcfpWbJKUshGfMhLwMr = num;
				this.zBPYhjhxKjenIGTvSPMCkWaWDVnV = true;
				this.LrEZOOyzuUrNifbxytqLiFScQiSO = this.jsPoDojYNLcYAsQmPHlmIUaGySKb.Count;
			}
			if (this.EEKoMyXttkcfpWbJKUshGfMhLwMr >= this.LrEZOOyzuUrNifbxytqLiFScQiSO)
			{
				this.currentEvent = default(LowLevelInputEvent);
				this.zBPYhjhxKjenIGTvSPMCkWaWDVnV = false;
				this.EEKoMyXttkcfpWbJKUshGfMhLwMr = 0;
				return false;
			}
			if (this.jsPoDojYNLcYAsQmPHlmIUaGySKb.TryGetNext(this.EEKoMyXttkcfpWbJKUshGfMhLwMr, out this.currentEvent))
			{
				this.PhZxfJmXkDGZqEsVfEZjlgoBnuAo = this.currentEvent.GetId();
				this.EEKoMyXttkcfpWbJKUshGfMhLwMr++;
				return true;
			}
			this.currentEvent = default(LowLevelInputEvent);
			this.zBPYhjhxKjenIGTvSPMCkWaWDVnV = false;
			this.EEKoMyXttkcfpWbJKUshGfMhLwMr = 0;
			return false;
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000325FA File Offset: 0x000307FA
		public void StopProcessingEvents()
		{
			this.zBPYhjhxKjenIGTvSPMCkWaWDVnV = false;
			this.EEKoMyXttkcfpWbJKUshGfMhLwMr = 0;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000B4F40 File Offset: 0x000B3140
		public void ImportAll(DualThreadLowLevelInputEventQueue other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (other == this)
			{
				return;
			}
			object obj = this.aRFpXQjcRYMUPPcTwJgOfexChhobA;
			lock (obj)
			{
				object obj2 = other.aRFpXQjcRYMUPPcTwJgOfexChhobA;
				lock (obj2)
				{
					this.jsPoDojYNLcYAsQmPHlmIUaGySKb.CopyAllFrom(other.jsPoDojYNLcYAsQmPHlmIUaGySKb);
					this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.CopyAllFrom(other.YJYoXJFdfVYvQwJcDAGYQlCQshzH);
					this.PhZxfJmXkDGZqEsVfEZjlgoBnuAo = other.PhZxfJmXkDGZqEsVfEZjlgoBnuAo;
					this.zBPYhjhxKjenIGTvSPMCkWaWDVnV = other.zBPYhjhxKjenIGTvSPMCkWaWDVnV;
					this.LrEZOOyzuUrNifbxytqLiFScQiSO = other.LrEZOOyzuUrNifbxytqLiFScQiSO;
					this.EEKoMyXttkcfpWbJKUshGfMhLwMr = other.EEKoMyXttkcfpWbJKUshGfMhLwMr;
				}
			}
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x0003260A File Offset: 0x0003080A
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000B4FF8 File Offset: 0x000B31F8
		~DualThreadLowLevelInputEventQueue()
		{
			this.Dispose(false);
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000B5028 File Offset: 0x000B3228
		protected void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				object obj = this.aRFpXQjcRYMUPPcTwJgOfexChhobA;
				lock (obj)
				{
					this.jsPoDojYNLcYAsQmPHlmIUaGySKb.Dispose();
					this.YJYoXJFdfVYvQwJcDAGYQlCQshzH.Dispose();
				}
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x04001BE4 RID: 7140
		private readonly LowLevelInputEventQueue jsPoDojYNLcYAsQmPHlmIUaGySKb;

		// Token: 0x04001BE5 RID: 7141
		private readonly LowLevelInputEventQueue YJYoXJFdfVYvQwJcDAGYQlCQshzH;

		// Token: 0x04001BE6 RID: 7142
		private readonly object aRFpXQjcRYMUPPcTwJgOfexChhobA;

		// Token: 0x04001BE7 RID: 7143
		private uint PhZxfJmXkDGZqEsVfEZjlgoBnuAo;

		// Token: 0x04001BE8 RID: 7144
		private bool zBPYhjhxKjenIGTvSPMCkWaWDVnV;

		// Token: 0x04001BE9 RID: 7145
		private int LrEZOOyzuUrNifbxytqLiFScQiSO;

		// Token: 0x04001BEA RID: 7146
		private int EEKoMyXttkcfpWbJKUshGfMhLwMr;

		// Token: 0x04001BEB RID: 7147
		private DualThreadLowLevelInputEventQueue.tFyONNEYJYMbxdrsgeRcmcymuojH RspkOWiejxDkVnlDnmGgtWEsOlcn;

		// Token: 0x04001BEC RID: 7148
		public LowLevelInputEvent currentEvent;

		// Token: 0x04001BED RID: 7149
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

		// Token: 0x02000494 RID: 1172
		private class tFyONNEYJYMbxdrsgeRcmcymuojH : LockedObject<LowLevelInputEvent>, IDisposable, DualThreadLowLevelInputEventQueue.INewEventWrapper
		{
			// Token: 0x17000A3C RID: 2620
			// (get) Token: 0x06002F48 RID: 12104 RVA: 0x00032619 File Offset: 0x00030819
			// (set) Token: 0x06002F49 RID: 12105 RVA: 0x00032621 File Offset: 0x00030821
			public LowLevelInputEvent Event
			{
				get
				{
					return this.item;
				}
				set
				{
					this.item = value;
				}
			}

			// Token: 0x06002F4A RID: 12106 RVA: 0x0003262A File Offset: 0x0003082A
			public tFyONNEYJYMbxdrsgeRcmcymuojH(object A_1)
				: base(A_1)
			{
			}
		}

		// Token: 0x02000495 RID: 1173
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		public interface INewEventWrapper : IDisposable
		{
			// Token: 0x17000A3D RID: 2621
			// (get) Token: 0x06002F4B RID: 12107
			// (set) Token: 0x06002F4C RID: 12108
			LowLevelInputEvent Event { get; set; }
		}
	}
}
