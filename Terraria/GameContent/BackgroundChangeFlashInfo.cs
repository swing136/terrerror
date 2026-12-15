using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x02000581 RID: 1409
	public class BackgroundChangeFlashInfo
	{
		// Token: 0x060031E4 RID: 12772 RVA: 0x005CB168 File Offset: 0x005C9368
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

		// Token: 0x060031E5 RID: 12773 RVA: 0x005CB215 File Offset: 0x005C9415
		private void UpdateVariation(int areaId, int newVariationValue)
		{
			int num = this._variations[areaId];
			this._variations[areaId] = newVariationValue;
			if (num != newVariationValue)
			{
				this.ValueChanged(areaId);
			}
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x005CB232 File Offset: 0x005C9432
		private void ValueChanged(int areaId)
		{
			if (Main.gameMenu)
			{
				return;
			}
			this._flashPower[areaId] = 1f;
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x005CB24C File Offset: 0x005C944C
		public void UpdateFlashValues()
		{
			for (int i = 0; i < this._flashPower.Length; i++)
			{
				this._flashPower[i] = MathHelper.Clamp(this._flashPower[i] - 0.05f, 0f, 1f);
			}
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x005CB291 File Offset: 0x005C9491
		public float GetFlashPower(int areaId)
		{
			return this._flashPower[areaId];
		}

		// Token: 0x04006175 RID: 24949
		private int[] _variations = new int[TreeTopsInfo.AreaId.Count];

		// Token: 0x04006176 RID: 24950
		private float[] _flashPower = new float[TreeTopsInfo.AreaId.Count];
	}
}
