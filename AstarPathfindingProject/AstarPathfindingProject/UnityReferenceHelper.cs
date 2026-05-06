using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200009A RID: 154
	[ExecuteInEditMode]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_unity_reference_helper.php")]
	public class UnityReferenceHelper : MonoBehaviour
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x0002C66B File Offset: 0x0002A86B
		public string GetGUID()
		{
			return this.guid;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0002C673 File Offset: 0x0002A873
		public void Awake()
		{
			this.Reset();
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0002C67C File Offset: 0x0002A87C
		public void Reset()
		{
			if (string.IsNullOrEmpty(this.guid))
			{
				this.guid = Pathfinding.Util.Guid.NewGuid().ToString();
				Debug.Log("Created new GUID - " + this.guid, this);
				return;
			}
			if (base.gameObject.scene.name != null)
			{
				foreach (UnityReferenceHelper unityReferenceHelper in global::UnityEngine.Object.FindObjectsOfType(typeof(UnityReferenceHelper)) as UnityReferenceHelper[])
				{
					if (unityReferenceHelper != this && this.guid == unityReferenceHelper.guid)
					{
						this.guid = Pathfinding.Util.Guid.NewGuid().ToString();
						Debug.Log("Created new GUID - " + this.guid, this);
						return;
					}
				}
			}
		}

		// Token: 0x04000425 RID: 1061
		[HideInInspector]
		[SerializeField]
		private string guid;
	}
}
