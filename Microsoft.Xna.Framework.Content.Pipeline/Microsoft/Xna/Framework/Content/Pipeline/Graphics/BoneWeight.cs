using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B6 RID: 182
	public struct BoneWeight
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x000161C4 File Offset: 0x000155C4
		public BoneWeight(string boneName, float weight)
		{
			if (string.IsNullOrEmpty(boneName))
			{
				throw new ArgumentNullException("boneName");
			}
			if (weight < 0f || weight > 1f)
			{
				throw new ArgumentOutOfRangeException("weight");
			}
			this.boneName = boneName;
			this.weight = weight;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00016210 File Offset: 0x00015610
		public string BoneName
		{
			get
			{
				return this.boneName;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00016224 File Offset: 0x00015624
		public float Weight
		{
			get
			{
				return this.weight;
			}
		}

		// Token: 0x0400024A RID: 586
		private string boneName;

		// Token: 0x0400024B RID: 587
		private float weight;
	}
}
