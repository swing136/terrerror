using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000839 RID: 2105
	public class UICyclingImage : UIImage
	{
		// Token: 0x060041DE RID: 16862 RVA: 0x0063C2DC File Offset: 0x0063A4DC
		public UICyclingImage(List<Asset<Texture2D>> textureAssets)
		{
			this.FramesPerCycle = 45;
			this._textureAssets = textureAssets;
			base.SetImage(this._textureAssets[this._currentTextureIndex]);
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x0063C30C File Offset: 0x0063A50C
		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);
			int num = this._framesCounted + 1;
			this._framesCounted = num;
			if (num < this.FramesPerCycle)
			{
				return;
			}
			this._framesCounted = 0;
			num = this._currentTextureIndex + 1;
			this._currentTextureIndex = num;
			if (num >= this._textureAssets.Count)
			{
				this._currentTextureIndex = 0;
			}
			base.SetImage(this._textureAssets[this._currentTextureIndex]);
		}

		// Token: 0x04006D35 RID: 27957
		public int FramesPerCycle;

		// Token: 0x04006D36 RID: 27958
		private List<Asset<Texture2D>> _textureAssets;

		// Token: 0x04006D37 RID: 27959
		private int _currentTextureIndex;

		// Token: 0x04006D38 RID: 27960
		private int _framesCounted;
	}
}
