using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000492 RID: 1170
	public class SimpleOverlay : Overlay
	{
		// Token: 0x06002BEB RID: 11243 RVA: 0x0059C067 File Offset: 0x0059A267
		public SimpleOverlay(string textureName, ScreenShaderData shader, EffectPriority priority = EffectPriority.VeryLow, RenderLayers layer = RenderLayers.All) : base(priority, layer)
		{
			this._texture = Main.Assets.Request<Texture2D>((textureName == null) ? "" : textureName, 1);
			this._shader = shader;
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x0059C0A0 File Offset: 0x0059A2A0
		public SimpleOverlay(string textureName, string shaderName = "Default", EffectPriority priority = EffectPriority.VeryLow, RenderLayers layer = RenderLayers.All) : base(priority, layer)
		{
			this._texture = Main.Assets.Request<Texture2D>((textureName == null) ? "" : textureName, 1);
			this._shader = new ScreenShaderData(Main.ScreenShaderRef, shaderName);
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x0059C0EE File Offset: 0x0059A2EE
		public ScreenShaderData GetShader()
		{
			return this._shader;
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x0059C0F8 File Offset: 0x0059A2F8
		public override void Draw(SpriteBatch spriteBatch)
		{
			this._shader.UseGlobalOpacity(this.Opacity);
			this._shader.UseTargetPosition(this.TargetPosition);
			this._shader.Apply();
			spriteBatch.Draw(this._texture.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Main.ColorOfTheSkies);
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0059C15B File Offset: 0x0059A35B
		public override void Update(GameTime gameTime)
		{
			this._shader.Update(gameTime);
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x0059C169 File Offset: 0x0059A369
		public override void Activate(Vector2 position, params object[] args)
		{
			this.TargetPosition = position;
			this.Mode = OverlayMode.FadeIn;
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x0059C179 File Offset: 0x0059A379
		public override void Deactivate(params object[] args)
		{
			this.Mode = OverlayMode.FadeOut;
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0059C182 File Offset: 0x0059A382
		public override bool IsVisible()
		{
			return this._shader.CombinedOpacity > 0f;
		}

		// Token: 0x04005D1A RID: 23834
		private Asset<Texture2D> _texture;

		// Token: 0x04005D1B RID: 23835
		private ScreenShaderData _shader;

		// Token: 0x04005D1C RID: 23836
		public Vector2 TargetPosition = Vector2.Zero;
	}
}
