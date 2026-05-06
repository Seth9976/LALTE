using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000083 RID: 131
	public abstract class VersionedMonoBehaviour : MonoBehaviour, ISerializationCallbackReceiver, IVersionedMonoBehaviourInternal
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x000273CF File Offset: 0x000255CF
		protected virtual void Awake()
		{
			if (Application.isPlaying)
			{
				this.version = this.OnUpgradeSerializedData(int.MaxValue, true);
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x000273EA File Offset: 0x000255EA
		protected virtual void Reset()
		{
			this.version = this.OnUpgradeSerializedData(int.MaxValue, true);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000273FE File Offset: 0x000255FE
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00027400 File Offset: 0x00025600
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			int num = this.OnUpgradeSerializedData(this.version, false);
			if (num >= 0)
			{
				this.version = num;
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00027426 File Offset: 0x00025626
		protected virtual int OnUpgradeSerializedData(int version, bool unityThread)
		{
			return 1;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0002742C File Offset: 0x0002562C
		void IVersionedMonoBehaviourInternal.UpgradeFromUnityThread()
		{
			int num = this.OnUpgradeSerializedData(this.version, true);
			if (num < 0)
			{
				throw new Exception();
			}
			this.version = num;
		}

		// Token: 0x040003D0 RID: 976
		[SerializeField]
		[HideInInspector]
		private int version;
	}
}
