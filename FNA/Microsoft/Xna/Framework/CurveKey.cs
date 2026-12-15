using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class CurveKey : IEquatable<CurveKey>, IComparable<CurveKey>
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x000098D5 File Offset: 0x00007AD5
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x000098DD File Offset: 0x00007ADD
		public CurveContinuity Continuity { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x000098E6 File Offset: 0x00007AE6
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x000098EE File Offset: 0x00007AEE
		public float Position { get; private set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x000098F7 File Offset: 0x00007AF7
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x000098FF File Offset: 0x00007AFF
		public float TangentIn { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00009908 File Offset: 0x00007B08
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x00009910 File Offset: 0x00007B10
		public float TangentOut { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00009919 File Offset: 0x00007B19
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x00009921 File Offset: 0x00007B21
		public float Value { get; set; }

		// Token: 0x06000A88 RID: 2696 RVA: 0x0000992A File Offset: 0x00007B2A
		public CurveKey(float position, float value) : this(position, value, 0f, 0f, CurveContinuity.Smooth)
		{
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0000993F File Offset: 0x00007B3F
		public CurveKey(float position, float value, float tangentIn, float tangentOut) : this(position, value, tangentIn, tangentOut, CurveContinuity.Smooth)
		{
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0000994D File Offset: 0x00007B4D
		public CurveKey(float position, float value, float tangentIn, float tangentOut, CurveContinuity continuity)
		{
			this.Position = position;
			this.Value = value;
			this.TangentIn = tangentIn;
			this.TangentOut = tangentOut;
			this.Continuity = continuity;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0000997A File Offset: 0x00007B7A
		public CurveKey Clone()
		{
			return new CurveKey(this.Position, this.Value, this.TangentIn, this.TangentOut, this.Continuity);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000099A0 File Offset: 0x00007BA0
		public int CompareTo(CurveKey other)
		{
			return this.Position.CompareTo(other.Position);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000099C1 File Offset: 0x00007BC1
		public bool Equals(CurveKey other)
		{
			return this == other;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000099CA File Offset: 0x00007BCA
		public static bool operator !=(CurveKey a, CurveKey b)
		{
			return !(a == b);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x000099D8 File Offset: 0x00007BD8
		public static bool operator ==(CurveKey a, CurveKey b)
		{
			if (object.Equals(a, null))
			{
				return object.Equals(b, null);
			}
			if (object.Equals(b, null))
			{
				return object.Equals(a, null);
			}
			return a.Position == b.Position && a.Value == b.Value && a.TangentIn == b.TangentIn && a.TangentOut == b.TangentOut && a.Continuity == b.Continuity;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00009A4F File Offset: 0x00007C4F
		public override bool Equals(object obj)
		{
			return obj as CurveKey == this;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00009A60 File Offset: 0x00007C60
		public override int GetHashCode()
		{
			return this.Position.GetHashCode() ^ this.Value.GetHashCode() ^ this.TangentIn.GetHashCode() ^ this.TangentOut.GetHashCode() ^ this.Continuity.GetHashCode();
		}
	}
}
