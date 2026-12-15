using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000496 RID: 1174
	public class SimpleOverlay : Overlay
	{
		// Token: 0x06002D12 RID: 11538 RVA: 0x0059FCF7 File Offset: 0x0059DEF7
		public SimpleOverlay(string textureName, ScreenShaderData shader, EffectPriority priority = EffectPriority.VeryLow, RenderLayers layer = RenderLayers.All) : base(priority, layer)
		{
			this._texture = Main.Assets.Request<Texture2D>((textureName == null) ? "" : textureName, 1);
			this._shader = shader;
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x0059FD30 File Offset: 0x0059DF30
		public SimpleOverlay(string textureName, string shaderName = "Default", EffectPriority priority = EffectPriority.VeryLow, RenderLayers layer = RenderLayers.All) : base(priority, layer)
		{
			this._texture = Main.Assets.Request<Texture2D>((textureName == null) ? "" : textureName, 1);
			this._shader = new ScreenShaderData(Main.ScreenShaderRef, shaderName);
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x0059FD7E File Offset: 0x0059DF7E
		public ScreenShaderData GetShader()
		{
			return this._shader;
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x0059FD88 File Offset: 0x0059DF88
		public override void Draw(SpriteBatch spriteBatch)
		{
			this._shader.UseGlobalOpacity(this.Opacity);
			this._shader.UseTargetPosition(this.TargetPosition);
			this._shader.Apply();
			spriteBatch.Draw(this._texture.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Main.ColorOfTheSkies);
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x0059FDEB File Offset: 0x0059DFEB
		public override void Update(GameTime gameTime)
		{
			this._shader.Update(gameTime);
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x0059FDF9 File Offset: 0x0059DFF9
		public override void Activate(Vector2 position, params object[] args)
		{
			this.TargetPosition = position;
			this.Mode = OverlayMode.FadeIn;
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x0059FE09 File Offset: 0x0059E009
		public override void Deactivate(params object[] args)
		{
			this.Mode = OverlayMode.FadeOut;
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x0059FE12 File Offset: 0x0059E012
		public override bool IsVisible()
		{
			return this._shader.CombinedOpacity > 0f;
		}

		// Token: 0x04005DAB RID: 23979
		private Asset<Texture2D> _texture;

		// Token: 0x04005DAC RID: 23980
		private ScreenShaderData _shader;

		// Token: 0x04005DAD RID: 23981
		public Vector2 TargetPosition = Vector2.Zero;
	}
}
