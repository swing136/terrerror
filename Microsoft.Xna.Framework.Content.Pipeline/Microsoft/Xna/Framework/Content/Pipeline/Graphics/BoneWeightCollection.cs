using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B7 RID: 183
	public sealed class BoneWeightCollection : Collection<BoneWeight>
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x00016238 File Offset: 0x00015638
		public void NormalizeWeights()
		{
			this.NormalizeWeights(int.MaxValue);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00016250 File Offset: 0x00015650
		public void NormalizeWeights(int maxWeights)
		{
			if (maxWeights <= 0)
			{
				throw new ArgumentOutOfRangeException("maxWeights");
			}
			this.SortWeights();
			float num = 0f;
			int i = 0;
			while (i < base.Count)
			{
				float weight = base[i].Weight;
				if (weight <= 0f || i >= maxWeights)
				{
					base.RemoveAt(i);
				}
				else
				{
					num += weight;
					i++;
				}
			}
			if (num == 0f)
			{
				throw new InvalidContentException(Resources.CantNormalizeWeights);
			}
			float num2 = 1f / num;
			for (i = 0; i < base.Count; i++)
			{
				BoneWeight boneWeight = base[i];
				base[i] = new BoneWeight(boneWeight.BoneName, boneWeight.Weight * num2);
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00016304 File Offset: 0x00015704
		private void SortWeights()
		{
			List<BoneWeight> list = (List<BoneWeight>)base.Items;
			list.Sort(new Comparison<BoneWeight>(BoneWeightCollection.CompareWeights));
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00016330 File Offset: 0x00015730
		private static int CompareWeights(BoneWeight a, BoneWeight b)
		{
			return b.Weight.CompareTo(a.Weight);
		}
	}
}
