using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000188 RID: 392
	public class GenericBaker : Baker
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x000089C8 File Offset: 0x00006BC8
		private void Awake()
		{
			Transform[] componentsInChildren = this.root.GetComponentsInChildren<Transform>();
			this.children = new BakerTransform[0];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!this.IsIgnored(componentsInChildren[i]))
				{
					Array.Resize<BakerTransform>(ref this.children, this.children.Length + 1);
					bool flag = componentsInChildren[i] == this.rootNode;
					if (flag)
					{
						this.rootChildIndex = this.children.Length - 1;
					}
					this.children[this.children.Length - 1] = new BakerTransform(componentsInChildren[i], this.root, this.BakePosition(componentsInChildren[i]), flag);
				}
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00008A66 File Offset: 0x00006C66
		protected override Transform GetCharacterRoot()
		{
			return this.root;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00008A70 File Offset: 0x00006C70
		protected override void OnStartBaking()
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				this.children[i].Reset();
				if (i == this.rootChildIndex)
				{
					this.children[i].SetRelativeSpace(this.root.position, this.root.rotation);
				}
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00008ACC File Offset: 0x00006CCC
		protected override void OnSetLoopFrame(float time)
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				this.children[i].AddLoopFrame(time);
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00008AFC File Offset: 0x00006CFC
		protected override void OnSetCurves(ref AnimationClip clip)
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				this.children[i].SetCurves(ref clip);
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00008B2C File Offset: 0x00006D2C
		protected override void OnSetKeyframes(float time, bool lastFrame)
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				this.children[i].SetKeyframes(time);
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00008B5C File Offset: 0x00006D5C
		private bool IsIgnored(Transform t)
		{
			for (int i = 0; i < this.ignoreList.Length; i++)
			{
				if (t == this.ignoreList[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00008B90 File Offset: 0x00006D90
		private bool BakePosition(Transform t)
		{
			for (int i = 0; i < this.bakePositionList.Length; i++)
			{
				if (t == this.bakePositionList[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400072C RID: 1836
		[Tooltip("If true, produced AnimationClips will be marked as Legacy and usable with the Legacy animation system.")]
		public bool markAsLegacy;

		// Token: 0x0400072D RID: 1837
		[Tooltip("Root Transform of the hierarchy to bake.")]
		public Transform root;

		// Token: 0x0400072E RID: 1838
		[Tooltip("Root Node used for root motion.")]
		public Transform rootNode;

		// Token: 0x0400072F RID: 1839
		[Tooltip("List of Transforms to ignore, rotation curves will not be baked for these Transforms.")]
		public Transform[] ignoreList;

		// Token: 0x04000730 RID: 1840
		[Tooltip("LocalPosition curves will be baked for these Transforms only. If you are baking a character, the pelvis bone should be added to this array.")]
		public Transform[] bakePositionList;

		// Token: 0x04000731 RID: 1841
		private BakerTransform[] children = new BakerTransform[0];

		// Token: 0x04000732 RID: 1842
		private BakerTransform rootChild;

		// Token: 0x04000733 RID: 1843
		private int rootChildIndex = -1;
	}
}
