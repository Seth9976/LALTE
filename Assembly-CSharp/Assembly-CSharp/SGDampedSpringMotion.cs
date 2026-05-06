using System;
using UnityEngine;

// Token: 0x020000AB RID: 171
public static class SGDampedSpringMotion
{
	// Token: 0x06000796 RID: 1942 RVA: 0x0002EF1C File Offset: 0x0002D11C
	public static void CalcDampedSpringMotionParams(ref SGDampedSpringMotion.tDampedSpringMotionParams pOutParams, float deltaTime, float angularFrequency, float dampingRatio)
	{
		if (dampingRatio < 0f)
		{
			dampingRatio = 0f;
		}
		if (angularFrequency < 0f)
		{
			angularFrequency = 0f;
		}
		if (angularFrequency < 0.0001f)
		{
			pOutParams.m_posPosCoef = 1f;
			pOutParams.m_posVelCoef = 0f;
			pOutParams.m_velPosCoef = 0f;
			pOutParams.m_velVelCoef = 1f;
			return;
		}
		if (dampingRatio > 1.0001f)
		{
			float num = -angularFrequency * dampingRatio;
			float num2 = angularFrequency * Mathf.Sqrt(dampingRatio * dampingRatio - 1f);
			float num3 = num - num2;
			float num4 = num + num2;
			float num5 = Mathf.Exp(num3 * deltaTime);
			float num6 = Mathf.Exp(num4 * deltaTime);
			float num7 = 1f / (2f * num2);
			float num8 = num5 * num7;
			float num9 = num6 * num7;
			float num10 = num3 * num8;
			float num11 = num4 * num9;
			pOutParams.m_posPosCoef = num8 * num4 - num11 + num6;
			pOutParams.m_posVelCoef = -num8 + num9;
			pOutParams.m_velPosCoef = (num10 - num11 + num6) * num4;
			pOutParams.m_velVelCoef = -num10 + num11;
			return;
		}
		if (dampingRatio < 0.9999f)
		{
			float num12 = angularFrequency * dampingRatio;
			float num13 = angularFrequency * Mathf.Sqrt(1f - dampingRatio * dampingRatio);
			float num14 = Mathf.Exp(-num12 * deltaTime);
			float num15 = Mathf.Cos(num13 * deltaTime);
			float num16 = Mathf.Sin(num13 * deltaTime);
			float num17 = 1f / num13;
			float num18 = num14 * num16;
			float num19 = num14 * num15;
			float num20 = num14 * num12 * num16 * num17;
			pOutParams.m_posPosCoef = num19 + num20;
			pOutParams.m_posVelCoef = num18 * num17;
			pOutParams.m_velPosCoef = -num18 * num13 - num12 * num20;
			pOutParams.m_velVelCoef = num19 - num20;
			return;
		}
		float num21 = Mathf.Exp(-angularFrequency * deltaTime);
		float num22 = deltaTime * num21;
		float num23 = num22 * angularFrequency;
		pOutParams.m_posPosCoef = num23 + num21;
		pOutParams.m_posVelCoef = num22;
		pOutParams.m_velPosCoef = -angularFrequency * num23;
		pOutParams.m_velVelCoef = -num23 + num21;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0002F0EC File Offset: 0x0002D2EC
	public static void UpdateDampedSpringMotion(ref float pPos, ref float pVel, float equilibriumPos, ref SGDampedSpringMotion.tDampedSpringMotionParams motionParams)
	{
		float num = pPos - equilibriumPos;
		float num2 = pVel;
		pPos = num * motionParams.m_posPosCoef + num2 * motionParams.m_posVelCoef + equilibriumPos;
		pVel = num * motionParams.m_velPosCoef + num2 * motionParams.m_velVelCoef;
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x0002F129 File Offset: 0x0002D329
	public static void Update(ref Vector3 vCurrentPosition, ref Vector3 vVelocity, Vector3 vTargetPosition, float fAngularFrequency, float fDampeningRatio, float fDeltaTime)
	{
		SGDampedSpringMotion.CalcDampedSpringMotionParams(ref SGDampedSpringMotion.l_TempParams, fDeltaTime, fAngularFrequency, fDampeningRatio);
		SGDampedSpringMotion.Update(ref vCurrentPosition, ref vVelocity, vTargetPosition, ref SGDampedSpringMotion.l_TempParams);
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0002F148 File Offset: 0x0002D348
	public static void Update(ref Vector3 vCurrentPosition, ref Vector3 vVelocity, Vector3 vTargetPosition, ref SGDampedSpringMotion.tDampedSpringMotionParams motionParams)
	{
		SGDampedSpringMotion.UpdateDampedSpringMotion(ref vCurrentPosition.x, ref vVelocity.x, vTargetPosition.x, ref motionParams);
		SGDampedSpringMotion.UpdateDampedSpringMotion(ref vCurrentPosition.y, ref vVelocity.y, vTargetPosition.y, ref motionParams);
		SGDampedSpringMotion.UpdateDampedSpringMotion(ref vCurrentPosition.z, ref vVelocity.z, vTargetPosition.z, ref motionParams);
		if (vVelocity.magnitude < 0.001f && Vector3.Distance(vCurrentPosition, vTargetPosition) < 0.001f)
		{
			vVelocity = Vector3.zero;
			vCurrentPosition = vTargetPosition;
		}
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x0002F1CF File Offset: 0x0002D3CF
	public static void Update(ref Vector2 vCurrentPosition, ref Vector2 vVelocity, Vector2 vTargetPosition, float fAngularFrequency, float fDampeningRatio, float fDeltaTime)
	{
		SGDampedSpringMotion.CalcDampedSpringMotionParams(ref SGDampedSpringMotion.l_TempParams, fDeltaTime, fAngularFrequency, fDampeningRatio);
		SGDampedSpringMotion.Update(ref vCurrentPosition, ref vVelocity, vTargetPosition, ref SGDampedSpringMotion.l_TempParams);
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public static void Update(ref Vector2 vCurrentPosition, ref Vector2 vVelocity, Vector2 vTargetPosition, ref SGDampedSpringMotion.tDampedSpringMotionParams motionParams)
	{
		SGDampedSpringMotion.UpdateDampedSpringMotion(ref vCurrentPosition.x, ref vVelocity.x, vTargetPosition.x, ref motionParams);
		SGDampedSpringMotion.UpdateDampedSpringMotion(ref vCurrentPosition.y, ref vVelocity.y, vTargetPosition.y, ref motionParams);
		if (vVelocity.magnitude < 0.001f && Vector3.Distance(vCurrentPosition, vTargetPosition) < 0.001f)
		{
			vVelocity = Vector2.zero;
			vCurrentPosition = vTargetPosition;
		}
	}

	// Token: 0x04000863 RID: 2147
	private static SGDampedSpringMotion.tDampedSpringMotionParams l_TempParams;

	// Token: 0x0200029E RID: 670
	public struct tDampedSpringMotionParams
	{
		// Token: 0x04002333 RID: 9011
		public float m_posPosCoef;

		// Token: 0x04002334 RID: 9012
		public float m_posVelCoef;

		// Token: 0x04002335 RID: 9013
		public float m_velPosCoef;

		// Token: 0x04002336 RID: 9014
		public float m_velVelCoef;
	}
}
