using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001AB RID: 427
	[Serializable]
	public class Constraints
	{
		// Token: 0x06000B81 RID: 2945 RVA: 0x0000E7B6 File Offset: 0x0000C9B6
		public bool IsValid()
		{
			return this.transform != null;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
		public void Initiate(Transform transform)
		{
			this.transform = transform;
			this.position = transform.position;
			this.rotation = transform.eulerAngles;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
		public void Update()
		{
			if (!this.IsValid())
			{
				return;
			}
			if (this.target != null)
			{
				this.position = this.target.position;
			}
			this.transform.position += this.positionOffset;
			if (this.positionWeight > 0f)
			{
				this.transform.position = Vector3.Lerp(this.transform.position, this.position, this.positionWeight);
			}
			if (this.target != null)
			{
				this.rotation = this.target.eulerAngles;
			}
			this.transform.rotation = Quaternion.Euler(this.rotationOffset) * this.transform.rotation;
			if (this.rotationWeight > 0f)
			{
				this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.Euler(this.rotation), this.rotationWeight);
			}
		}

		// Token: 0x040007E7 RID: 2023
		public Transform transform;

		// Token: 0x040007E8 RID: 2024
		public Transform target;

		// Token: 0x040007E9 RID: 2025
		public Vector3 positionOffset;

		// Token: 0x040007EA RID: 2026
		public Vector3 position;

		// Token: 0x040007EB RID: 2027
		[Range(0f, 1f)]
		public float positionWeight;

		// Token: 0x040007EC RID: 2028
		public Vector3 rotationOffset;

		// Token: 0x040007ED RID: 2029
		public Vector3 rotation;

		// Token: 0x040007EE RID: 2030
		[Range(0f, 1f)]
		public float rotationWeight;
	}
}
