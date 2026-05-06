using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x020001A0 RID: 416
	public class TriggerEventBroadcaster : MonoBehaviour
	{
		// Token: 0x06000B36 RID: 2870 RVA: 0x0000D52D File Offset: 0x0000B72D
		private void OnTriggerEnter(Collider collider)
		{
			if (this.target != null)
			{
				this.target.SendMessage("OnTriggerEnter", collider, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0000D54F File Offset: 0x0000B74F
		private void OnTriggerStay(Collider collider)
		{
			if (this.target != null)
			{
				this.target.SendMessage("OnTriggerStay", collider, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0000D571 File Offset: 0x0000B771
		private void OnTriggerExit(Collider collider)
		{
			if (this.target != null)
			{
				this.target.SendMessage("OnTriggerExit", collider, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x040007BD RID: 1981
		public GameObject target;
	}
}
