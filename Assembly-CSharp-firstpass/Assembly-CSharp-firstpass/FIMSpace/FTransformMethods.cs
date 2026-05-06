using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000204 RID: 516
	public static class FTransformMethods
	{
		// Token: 0x06000F71 RID: 3953 RVA: 0x00028ED4 File Offset: 0x000270D4
		public static Transform FindChildByNameInDepth(string name, Transform transform, bool findInDeactivated = true, string[] additionalContains = null)
		{
			if (transform.name == name)
			{
				return transform;
			}
			foreach (Transform transform2 in transform.GetComponentsInChildren<Transform>(findInDeactivated))
			{
				if (transform2.name.ToLower().Contains(name.ToLower()))
				{
					bool flag = false;
					if (additionalContains == null || additionalContains.Length == 0)
					{
						flag = true;
					}
					else
					{
						for (int j = 0; j < additionalContains.Length; j++)
						{
							if (transform2.name.ToLower().Contains(additionalContains[j].ToLower()))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						return transform2;
					}
				}
			}
			return null;
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00028F68 File Offset: 0x00027168
		public static List<T> FindComponentsInAllChildren<T>(Transform transformToSearchIn, bool includeInactive = false) where T : Component
		{
			List<T> list = new List<T>();
			foreach (T t in transformToSearchIn.GetComponents<T>())
			{
				if (t)
				{
					list.Add(t);
				}
			}
			Transform[] componentsInChildren = transformToSearchIn.GetComponentsInChildren<Transform>(includeInactive);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				T component = componentsInChildren[i].GetComponent<T>();
				if (component)
				{
					list.Add(component);
				}
			}
			return list;
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00028FE8 File Offset: 0x000271E8
		public static T FindComponentInAllChildren<T>(Transform transformToSearchIn) where T : Component
		{
			Transform[] componentsInChildren = transformToSearchIn.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				T component = componentsInChildren[i].GetComponent<T>();
				if (component)
				{
					return component;
				}
			}
			return default(T);
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0002902C File Offset: 0x0002722C
		public static T FindComponentInAllParents<T>(Transform transformToSearchIn) where T : Component
		{
			Transform transform = transformToSearchIn.parent;
			for (int i = 0; i < 100; i++)
			{
				T component = transform.GetComponent<T>();
				if (component)
				{
					return component;
				}
				transform = transform.parent;
				if (transform == null)
				{
					return default(T);
				}
			}
			return default(T);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00029088 File Offset: 0x00027288
		public static void ChangeActiveChildrenInside(Transform parentOfThem, bool active)
		{
			for (int i = 0; i < parentOfThem.childCount; i++)
			{
				parentOfThem.GetChild(i).gameObject.SetActive(active);
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000290B8 File Offset: 0x000272B8
		public static void ChangeActiveThroughParentTo(Transform start, Transform end, bool active, bool changeParentsChildrenActivation = false)
		{
			start.gameObject.SetActive(active);
			Transform transform = start.parent;
			for (int i = 0; i < 100; i++)
			{
				if (transform == end)
				{
					return;
				}
				if (transform == null)
				{
					return;
				}
				if (changeParentsChildrenActivation)
				{
					FTransformMethods.ChangeActiveChildrenInside(transform, active);
				}
				transform = transform.parent;
			}
		}
	}
}
