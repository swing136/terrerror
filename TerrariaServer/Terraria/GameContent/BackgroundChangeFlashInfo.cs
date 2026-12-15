using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x02000569 RID: 1385
	public class BackgroundChangeFlashInfo
	{
		// Token: 0x06003190 RID: 12688 RVA: 0x005C6934 File Offset: 0x005C4B34
		public void UpdateCache()
		{
			this.UpdateVariation(0, WorldGen.treeBG1);
			this.UpdateVariation(1, WorldGen.treeBG2);
			this.UpdateVariation(2, WorldGen.treeBG3);
			this.UpdateVariation(3, WorldGen.treeBG4);
			this.UpdateVariation(4, WorldGen.corruptBG);
			this.UpdateVariation(5, WorldGen.jungleBG);
			this.UpdateVariation(6, WorldGen.snowBG);
			this.UpdateVariation(7, WorldGen.hallowBG);
			this.UpdateVariation(8, WorldGen.crimsonBG);
			this.UpdateVariation(9, WorldGen.desertBG);
			this.UpdateVariation(10, WorldGen.oceanBG);
			this.UpdateVariation(11, WorldGen.mushroomBG);
			this.UpdateVariation(12, WorldGen.underworldBG);
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x005C69E1 File Offset: 0x005C4BE1
		private void UpdateVariation(int areaId, int newVariationValue)
		{
			int num = this._variations[areaId];
			this._variations[areaId] = newVariationValue;
			if (num != newVariationValue)
			{
				this.ValueChanged(areaId);
			}
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x005C69FE File Offset: 0x005C4BFE
		private void ValueChanged(int areaId)
		{
			if (Main.gameMenu)
			{
				return;
			}
			this._flashPower[areaId] = 1f;
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x005C6A18 File Offset: 0x005C4C18
		public void UpdateFlashValues()
		{
			for (int i = 0; i < this._flashPower.Length; i++)
			{
				this._flashPower[i] = MathHelper.Clamp(this._flashPower[i] - 0.05f, 0f, 1f);
			}
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x005C6A5D File Offset: 0x005C4C5D
		public float GetFlashPower(int areaId)
		{
			return this._flashPower[areaId];
		}

		// Token: 0x040060F5 RID: 24821
		private int[] _variations = new int[TreeTopsInfo.AreaId.Count];

		// Token: 0x040060F6 RID: 24822
		private float[] _flashPower = new float[TreeTopsInfo.AreaId.Count];
	}
}
