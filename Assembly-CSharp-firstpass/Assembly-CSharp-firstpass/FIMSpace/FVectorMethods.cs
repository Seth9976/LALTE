using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000205 RID: 517
	public static class FVectorMethods
	{
		// Token: 0x06000F77 RID: 3959 RVA: 0x0002910A File Offset: 0x0002730A
		public static Vector3 RandomVector(float rangeA, float rangeB)
		{
			return new Vector3(global::UnityEngine.Random.Range(rangeA, rangeB), global::UnityEngine.Random.Range(rangeA, rangeB), global::UnityEngine.Random.Range(rangeA, rangeB));
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00029126 File Offset: 0x00027326
		public static float VectorSum(Vector3 vector)
		{
			return vector.x + vector.y + vector.z;
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0002913C File Offset: 0x0002733C
		public static Vector3 RandomVectorNoY(float rangeA, float rangeB)
		{
			return new Vector3(global::UnityEngine.Random.Range(rangeA, rangeB), 0f, global::UnityEngine.Random.Range(rangeA, rangeB));
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00029158 File Offset: 0x00027358
		public static Vector3 RandomVectorMinMax(float min, float max)
		{
			float num = 1f;
			if (global::UnityEngine.Random.Range(0, 2) == 1)
			{
				num = -1f;
			}
			float num2 = 1f;
			if (global::UnityEngine.Random.Range(0, 2) == 1)
			{
				num2 = -1f;
			}
			float num3 = 1f;
			if (global::UnityEngine.Random.Range(0, 2) == 1)
			{
				num3 = -1f;
			}
			return new Vector3(global::UnityEngine.Random.Range(min, max) * num, global::UnityEngine.Random.Range(min, max) * num2, global::UnityEngine.Random.Range(min, max) * num3);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x000291C8 File Offset: 0x000273C8
		public static Vector3 RandomVectorNoYMinMax(float min, float max)
		{
			float num = 1f;
			if (global::UnityEngine.Random.Range(0, 2) == 1)
			{
				num = -1f;
			}
			float num2 = 1f;
			if (global::UnityEngine.Random.Range(0, 2) == 1)
			{
				num2 = -1f;
			}
			return new Vector3(global::UnityEngine.Random.Range(min, max) * num, 0f, global::UnityEngine.Random.Range(min, max) * num2);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00029220 File Offset: 0x00027420
		public static Vector3 GetUIPositionFromWorldPosition(Vector3 position, Camera camera, RectTransform canvas)
		{
			Vector3 vector = camera.WorldToViewportPoint(position);
			vector.x *= canvas.sizeDelta.x;
			vector.y *= canvas.sizeDelta.y;
			vector.x -= canvas.sizeDelta.x * canvas.pivot.x;
			vector.y -= canvas.sizeDelta.y * canvas.pivot.y;
			return vector;
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x000292A6 File Offset: 0x000274A6
		public static Vector2 XOZ(this Vector3 toBeFlattened)
		{
			return new Vector2(toBeFlattened.x, toBeFlattened.z);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x000292B9 File Offset: 0x000274B9
		public static Vector3 XOZ(this Vector3 toBeFlattened, float yValue = 0f)
		{
			return new Vector3(toBeFlattened.x, yValue, toBeFlattened.z);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x000292CD File Offset: 0x000274CD
		public static float DistanceTopDown(Vector3 from, Vector3 to)
		{
			return Vector2.Distance(from.XOZ(), to.XOZ());
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x000292E0 File Offset: 0x000274E0
		public static float DistanceTopDownManhattan(Vector3 from, Vector3 to)
		{
			return Mathf.Abs(from.x - to.x) + Mathf.Abs(from.z - to.z);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00029308 File Offset: 0x00027508
		public static float BoundsSizeOnAxis(this Bounds bounds, Vector3 normalized)
		{
			return Vector3.Scale(bounds.size, normalized).magnitude;
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0002932C File Offset: 0x0002752C
		public static Vector3 ChooseDominantAxis(Vector3 axis)
		{
			Vector3 vector = new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z));
			if (vector.x > vector.y)
			{
				if (vector.z > vector.x)
				{
					return new Vector3(0f, 0f, (axis.z > 0f) ? 1f : (-1f));
				}
				return new Vector3((axis.x > 0f) ? 1f : (-1f), 0f, 0f);
			}
			else
			{
				if (vector.z > vector.y)
				{
					return new Vector3(0f, 0f, (axis.z > 0f) ? 1f : (-1f));
				}
				return new Vector3(0f, (axis.y > 0f) ? 1f : (-1f), 0f);
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0002942E File Offset: 0x0002762E
		public static Vector3 GetRounded(Vector3 dir)
		{
			return new Vector3(Mathf.Round(dir.x), Mathf.Round(dir.y), Mathf.Round(dir.z));
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00029456 File Offset: 0x00027656
		public static Vector3 GetCounterAxis(Vector3 axis)
		{
			return new Vector3(axis.z, axis.x, axis.y);
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0002946F File Offset: 0x0002766F
		public static Color GetAxisColor(Vector3 axis, float alpha = 0.75f)
		{
			return new Color(axis.z, axis.x, axis.y, alpha);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x0002948C File Offset: 0x0002768C
		public static Vector3 FlattenVector(Vector3 v, float to = 90f)
		{
			v.x = Mathf.Round(v.x / to) * to;
			v.y = Mathf.Round(v.y / to) * to;
			v.z = Mathf.Round(v.z / to) * to;
			return v;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000294DC File Offset: 0x000276DC
		public static Vector3 FlattenVectorFlr(Vector3 v, float to = 90f)
		{
			v.x = Mathf.Floor(v.x / to) * to;
			v.y = Mathf.Floor(v.y / to) * to;
			v.z = Mathf.Floor(v.z / to) * to;
			return v;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x0002952C File Offset: 0x0002772C
		public static Vector3 FlattenVectorCeil(Vector3 v, float to = 90f)
		{
			v.x = Mathf.Ceil(v.x / to) * to;
			v.y = Mathf.Ceil(v.y / to) * to;
			v.z = Mathf.Ceil(v.z / to) * to;
			return v;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0002957C File Offset: 0x0002777C
		public static Vector3 FlattenVector(Vector3 v, Vector3 to)
		{
			v.x = Mathf.Round(v.x / to.x) * to.x;
			v.y = Mathf.Round(v.y / to.y) * to.y;
			v.z = Mathf.Round(v.z / to.z) * to.z;
			return v;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x000295EA File Offset: 0x000277EA
		public static Vector3Int V3toV3Int(Vector3 v)
		{
			return new Vector3Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00029614 File Offset: 0x00027814
		public static Vector3 FlattenNormal(Quaternion orientation, Vector3? forward = null, float to = 90f)
		{
			Vector3 vector = ((forward == null) ? Vector3.forward : forward.Value);
			return Quaternion.Euler(FVectorMethods.FlattenVector(orientation.eulerAngles, to)) * vector;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00029651 File Offset: 0x00027851
		public static Vector3 EqualVector(float valueAll)
		{
			return new Vector3(valueAll, valueAll, valueAll);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0002965B File Offset: 0x0002785B
		public static Quaternion FlattenRotation(Quaternion orientation, float to = 90f)
		{
			return Quaternion.Euler(FVectorMethods.FlattenVector(orientation.eulerAngles, to));
		}
	}
}
