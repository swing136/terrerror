using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class Curve
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000092C5 File Offset: 0x000074C5
		public bool IsConstant
		{
			get
			{
				return this.Keys.Count <= 1;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x000092D8 File Offset: 0x000074D8
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x000092E0 File Offset: 0x000074E0
		public CurveKeyCollection Keys { get; private set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x000092E9 File Offset: 0x000074E9
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x000092F1 File Offset: 0x000074F1
		public CurveLoopType PostLoop { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x000092FA File Offset: 0x000074FA
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00009302 File Offset: 0x00007502
		public CurveLoopType PreLoop { get; set; }

		// Token: 0x06000A74 RID: 2676 RVA: 0x0000930B File Offset: 0x0000750B
		public Curve()
		{
			this.Keys = new CurveKeyCollection();
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0000931E File Offset: 0x0000751E
		private Curve(CurveKeyCollection keys)
		{
			this.Keys = keys;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0000932D File Offset: 0x0000752D
		public Curve Clone()
		{
			return new Curve(this.Keys.Clone())
			{
				PreLoop = this.PreLoop,
				PostLoop = this.PostLoop
			};
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00009358 File Offset: 0x00007558
		public float Evaluate(float position)
		{
			if (this.Keys.Count == 0)
			{
				return 0f;
			}
			if (this.Keys.Count == 1)
			{
				return this.Keys[0].Value;
			}
			CurveKey curveKey = this.Keys[0];
			CurveKey curveKey2 = this.Keys[this.Keys.Count - 1];
			if (position < curveKey.Position)
			{
				switch (this.PreLoop)
				{
				case CurveLoopType.Constant:
					return curveKey.Value;
				case CurveLoopType.Cycle:
				{
					int numberOfCycle = this.GetNumberOfCycle(position);
					float position2 = position - (float)numberOfCycle * (curveKey2.Position - curveKey.Position);
					return this.GetCurvePosition(position2);
				}
				case CurveLoopType.CycleOffset:
				{
					int numberOfCycle = this.GetNumberOfCycle(position);
					float position2 = position - (float)numberOfCycle * (curveKey2.Position - curveKey.Position);
					return this.GetCurvePosition(position2) + (float)numberOfCycle * (curveKey2.Value - curveKey.Value);
				}
				case CurveLoopType.Oscillate:
				{
					int numberOfCycle = this.GetNumberOfCycle(position);
					float position2;
					if (0f == (float)numberOfCycle % 2f)
					{
						position2 = position - (float)numberOfCycle * (curveKey2.Position - curveKey.Position);
					}
					else
					{
						position2 = curveKey2.Position - position + curveKey.Position + (float)numberOfCycle * (curveKey2.Position - curveKey.Position);
					}
					return this.GetCurvePosition(position2);
				}
				case CurveLoopType.Linear:
					return curveKey.Value - curveKey.TangentIn * (curveKey.Position - position);
				}
			}
			else if (position > curveKey2.Position)
			{
				switch (this.PostLoop)
				{
				case CurveLoopType.Constant:
					return curveKey2.Value;
				case CurveLoopType.Cycle:
				{
					int numberOfCycle2 = this.GetNumberOfCycle(position);
					float position3 = position - (float)numberOfCycle2 * (curveKey2.Position - curveKey.Position);
					return this.GetCurvePosition(position3);
				}
				case CurveLoopType.CycleOffset:
				{
					int numberOfCycle2 = this.GetNumberOfCycle(position);
					float position3 = position - (float)numberOfCycle2 * (curveKey2.Position - curveKey.Position);
					return this.GetCurvePosition(position3) + (float)numberOfCycle2 * (curveKey2.Value - curveKey.Value);
				}
				case CurveLoopType.Oscillate:
				{
					int numberOfCycle2 = this.GetNumberOfCycle(position);
					float position3 = position - (float)numberOfCycle2 * (curveKey2.Position - curveKey.Position);
					if (0f == (float)numberOfCycle2 % 2f)
					{
						position3 = position - (float)numberOfCycle2 * (curveKey2.Position - curveKey.Position);
					}
					else
					{
						position3 = curveKey2.Position - position + curveKey.Position + (float)numberOfCycle2 * (curveKey2.Position - curveKey.Position);
					}
					return this.GetCurvePosition(position3);
				}
				case CurveLoopType.Linear:
					return curveKey2.Value + curveKey.TangentOut * (position - curveKey2.Position);
				}
			}
			return this.GetCurvePosition(position);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000095E6 File Offset: 0x000077E6
		public void ComputeTangents(CurveTangent tangentType)
		{
			this.ComputeTangents(tangentType, tangentType);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x000095F0 File Offset: 0x000077F0
		public void ComputeTangents(CurveTangent tangentInType, CurveTangent tangentOutType)
		{
			for (int i = 0; i < this.Keys.Count; i++)
			{
				this.ComputeTangent(i, tangentInType, tangentOutType);
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0000961C File Offset: 0x0000781C
		public void ComputeTangent(int keyIndex, CurveTangent tangentType)
		{
			this.ComputeTangent(keyIndex, tangentType, tangentType);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00009628 File Offset: 0x00007828
		public void ComputeTangent(int keyIndex, CurveTangent tangentInType, CurveTangent tangentOutType)
		{
			CurveKey curveKey = this.Keys[keyIndex];
			float position;
			float num2;
			float num = num2 = (position = curveKey.Position);
			float value;
			float num4;
			float num3 = num4 = (value = curveKey.Value);
			if (keyIndex > 0)
			{
				num2 = this.Keys[keyIndex - 1].Position;
				num4 = this.Keys[keyIndex - 1].Value;
			}
			if (keyIndex < this.Keys.Count - 1)
			{
				position = this.Keys[keyIndex + 1].Position;
				value = this.Keys[keyIndex + 1].Value;
			}
			switch (tangentInType)
			{
			case CurveTangent.Flat:
				curveKey.TangentIn = 0f;
				break;
			case CurveTangent.Linear:
				curveKey.TangentIn = num3 - num4;
				break;
			case CurveTangent.Smooth:
			{
				float num5 = position - num2;
				if (MathHelper.WithinEpsilon(num5, 0f))
				{
					curveKey.TangentIn = 0f;
				}
				else
				{
					curveKey.TangentIn = (value - num4) * ((num - num2) / num5);
				}
				break;
			}
			}
			switch (tangentOutType)
			{
			case CurveTangent.Flat:
				curveKey.TangentOut = 0f;
				return;
			case CurveTangent.Linear:
				curveKey.TangentOut = value - num3;
				return;
			case CurveTangent.Smooth:
			{
				float num6 = position - num2;
				if (Math.Abs(num6) < 1E-45f)
				{
					curveKey.TangentOut = 0f;
					return;
				}
				curveKey.TangentOut = (value - num4) * ((position - num) / num6);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00009780 File Offset: 0x00007980
		private int GetNumberOfCycle(float position)
		{
			float num = (position - this.Keys[0].Position) / (this.Keys[this.Keys.Count - 1].Position - this.Keys[0].Position);
			if (num < 0f)
			{
				num -= 1f;
			}
			return (int)num;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x000097E4 File Offset: 0x000079E4
		private float GetCurvePosition(float position)
		{
			CurveKey curveKey = this.Keys[0];
			int i = 1;
			while (i < this.Keys.Count)
			{
				CurveKey curveKey2 = this.Keys[i];
				if (curveKey2.Position >= position)
				{
					if (curveKey.Continuity != CurveContinuity.Step)
					{
						float num = (position - curveKey.Position) / (curveKey2.Position - curveKey.Position);
						float num2 = num * num;
						float num3 = num2 * num;
						return (2f * num3 - 3f * num2 + 1f) * curveKey.Value + (num3 - 2f * num2 + num) * curveKey.TangentOut + (3f * num2 - 2f * num3) * curveKey2.Value + (num3 - num2) * curveKey2.TangentIn;
					}
					if (position >= 1f)
					{
						return curveKey2.Value;
					}
					return curveKey.Value;
				}
				else
				{
					curveKey = curveKey2;
					i++;
				}
			}
			return 0f;
		}
	}
}
