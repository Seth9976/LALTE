using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010B RID: 267
public class NavMeshPolygon : MonoBehaviour
{
	// Token: 0x04000DEE RID: 3566
	public List<Vector3> points = new List<Vector3>(4);

	// Token: 0x04000DEF RID: 3567
	public float editorSnapping = 0.25f;

	// Token: 0x04000DF0 RID: 3568
	public float crease;
}
