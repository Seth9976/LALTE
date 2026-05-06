using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000206 RID: 518
	public abstract class FImp_ColliderData_Base
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0002966F File Offset: 0x0002786F
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x00029677 File Offset: 0x00027877
		public Transform Transform { get; protected set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00029680 File Offset: 0x00027880
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x00029688 File Offset: 0x00027888
		public Collider Collider { get; protected set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00029691 File Offset: 0x00027891
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x00029699 File Offset: 0x00027899
		public Collider2D Collider2D { get; protected set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x000296A2 File Offset: 0x000278A2
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x000296AA File Offset: 0x000278AA
		public bool IsStatic { get; private set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x000296B3 File Offset: 0x000278B3
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x000296BB File Offset: 0x000278BB
		public FImp_ColliderData_Base.EFColliderType ColliderType { get; protected set; }

		// Token: 0x06000F98 RID: 3992 RVA: 0x000296C4 File Offset: 0x000278C4
		public static FImp_ColliderData_Base GetColliderDataFor(Collider collider)
		{
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider)
			{
				return new FImp_ColliderData_Sphere(sphereCollider);
			}
			CapsuleCollider capsuleCollider = collider as CapsuleCollider;
			if (capsuleCollider)
			{
				return new FImp_ColliderData_Capsule(capsuleCollider);
			}
			BoxCollider boxCollider = collider as BoxCollider;
			if (boxCollider)
			{
				return new FImp_ColliderData_Box(boxCollider);
			}
			MeshCollider meshCollider = collider as MeshCollider;
			if (meshCollider)
			{
				return new FImp_ColliderData_Mesh(meshCollider);
			}
			return null;
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0002972C File Offset: 0x0002792C
		public static FImp_ColliderData_Base GetColliderDataFor(Collider2D collider)
		{
			CircleCollider2D circleCollider2D = collider as CircleCollider2D;
			if (circleCollider2D)
			{
				return new FImp_ColliderData_Sphere(circleCollider2D);
			}
			CapsuleCollider2D capsuleCollider2D = collider as CapsuleCollider2D;
			if (capsuleCollider2D)
			{
				return new FImp_ColliderData_Capsule(capsuleCollider2D);
			}
			BoxCollider2D boxCollider2D = collider as BoxCollider2D;
			if (boxCollider2D)
			{
				return new FImp_ColliderData_Box(boxCollider2D);
			}
			PolygonCollider2D polygonCollider2D = collider as PolygonCollider2D;
			if (polygonCollider2D)
			{
				return new FImp_ColliderData_Mesh(polygonCollider2D);
			}
			return null;
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00029792 File Offset: 0x00027992
		public virtual void RefreshColliderData()
		{
			if (this.Transform.gameObject.isStatic)
			{
				this.IsStatic = true;
				return;
			}
			this.IsStatic = false;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x000297B5 File Offset: 0x000279B5
		public virtual bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			if (this.Collider as SphereCollider)
			{
				Debug.Log("It shouldn't appear");
			}
			return false;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x000297D4 File Offset: 0x000279D4
		public virtual bool PushIfInside2D(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			return this.PushIfInside(ref point, pointRadius, pointOffset);
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000297DF File Offset: 0x000279DF
		public static bool VIsSame(Vector3 vec1, Vector3 vec2)
		{
			return vec1.x == vec2.x && vec1.y == vec2.y && vec1.z == vec2.z;
		}

		// Token: 0x04000AC2 RID: 2754
		public bool Is2D;

		// Token: 0x04000AC5 RID: 2757
		protected Vector3 previousPosition = Vector3.zero;

		// Token: 0x04000AC6 RID: 2758
		protected Quaternion previousRotation = Quaternion.identity;

		// Token: 0x04000AC7 RID: 2759
		protected Vector3 previousScale = Vector3.one;

		// Token: 0x020002A9 RID: 681
		public enum EFColliderType
		{
			// Token: 0x04000D96 RID: 3478
			Box,
			// Token: 0x04000D97 RID: 3479
			Sphere,
			// Token: 0x04000D98 RID: 3480
			Capsule,
			// Token: 0x04000D99 RID: 3481
			Mesh,
			// Token: 0x04000D9A RID: 3482
			Terrain
		}
	}
}
