using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent
{
	// Token: 0x020004F8 RID: 1272
	public class PlayerTitaniumStormBuffTextureContent : ARenderTargetContentByRequest
	{
		// Token: 0x06002F21 RID: 12065 RVA: 0x005B3A7F File Offset: 0x005B1C7F
		public PlayerTitaniumStormBuffTextureContent()
		{
			this._shaderData = new MiscShaderData(Main.PixelShaderRef, "TitaniumStorm");
			this._shaderData.UseImage1("Images/Extra_" + 156);
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x005B3ABC File Offset: 0x005B1CBC
		protected override void HandleUseRequest(GraphicsDevice device, SpriteBatch spriteBatch)
		{
			Main.instance.LoadProjectile(908);
			Asset<Texture2D> asset = TextureAssets.Projectile[908];
			this.UpdateSettingsForRendering(0.6f, 0f, Main.GlobalTimeWrappedHourly, 0.3f);
			base.PrepareARenderTarget_AndListenToEvents(ref this._target, device, asset.Width(), asset.Height(), RenderTargetUsage.PreserveContents);
			device.SetRenderTarget(this._target);
			device.Clear(Color.Transparent);
			DrawData value = new DrawData(asset.Value, Vector2.Zero, Color.White);
			spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
			this._shaderData.Apply(new DrawData?(value));
			value.Draw(spriteBatch);
			spriteBatch.End();
			device.SetRenderTarget(null);
			this._wasPrepared = true;
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x005B3B7F File Offset: 0x005B1D7F
		public void UpdateSettingsForRendering(float gradientContributionFromOriginalTexture, float gradientScrollingSpeed, float flatGradientOffset, float gradientColorDominance)
		{
			this._shaderData.UseColor(gradientScrollingSpeed, gradientContributionFromOriginalTexture, gradientColorDominance);
			this._shaderData.UseOpacity(flatGradientOffset);
		}

		// Token: 0x04005F8A RID: 24458
		private MiscShaderData _shaderData;
	}
}
