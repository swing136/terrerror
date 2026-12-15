using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000678 RID: 1656
	public class UICyclingImage : UIImage
	{
		// Token: 0x06003A5A RID: 14938 RVA: 0x006124FB File Offset: 0x006106FB
		public UICyclingImage(List<Asset<Texture2D>> textureAssets)
		{
			this.FramesPerCycle = 45;
			this._textureAssets = textureAssets;
			base.SetImage(this._textureAssets[this._currentTextureIndex]);
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x0061252C File Offset: 0x0061072C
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

		// Token: 0x04006942 RID: 26946
		public int FramesPerCycle;

		// Token: 0x04006943 RID: 26947
		private List<Asset<Texture2D>> _textureAssets;

		// Token: 0x04006944 RID: 26948
		private int _currentTextureIndex;

		// Token: 0x04006945 RID: 26949
		private int _framesCounted;
	}
}
