using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048D RID: 1165
	public class Filter : GameEffect
	{
		// Token: 0x06002CEB RID: 11499 RVA: 0x0059F30C File Offset: 0x0059D50C
		public Filter(ScreenShaderData shader, EffectPriority priority = EffectPriority.VeryLow)
		{
			this._shader = shader;
			this._priority = priority;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x0059F322 File Offset: 0x0059D522
		public void Update(GameTime gameTime)
		{
			this._shader.UseGlobalOpacity(this.Opacity);
			this._shader.Update(gameTime);
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x0059F342 File Offset: 0x0059D542
		public void Apply(Vector2 textureSize, Vector2 sceneSize, Vector2 sceneOffset)
		{
			this._shader.UseSceneSize(sceneSize).UseSceneOffset(sceneOffset).UseImageSize0(textureSize).Apply();
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x0059F361 File Offset: 0x0059D561
		public ScreenShaderData GetShader()
		{
			return this._shader;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x0059F369 File Offset: 0x0059D569
		public override void Activate(Vector2 position, params object[] args)
		{
			this._shader.UseGlobalOpacity(this.Opacity);
			this._shader.UseTargetPosition(position);
			this.Active = true;
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x0059F391 File Offset: 0x0059D591
		public override void Deactivate(params object[] args)
		{
			this.Active = false;
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x0059F39A File Offset: 0x0059D59A
		public bool IsInUse()
		{
			return this.Active || this.Opacity > 0f;
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x0059F3B3 File Offset: 0x0059D5B3
		public bool IsActive()
		{
			return this.Active;
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x0059F3BB File Offset: 0x0059D5BB
		public override bool IsVisible()
		{
			return this.GetShader().CombinedOpacity > 0f && !this.IsHidden;
		}

		// Token: 0x04005D92 RID: 23954
		public bool Active;

		// Token: 0x04005D93 RID: 23955
		private ScreenShaderData _shader;

		// Token: 0x04005D94 RID: 23956
		public bool IsHidden;
	}
}
