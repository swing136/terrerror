using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000489 RID: 1161
	public class Filter : GameEffect
	{
		// Token: 0x06002BC4 RID: 11204 RVA: 0x0059B67C File Offset: 0x0059987C
		public Filter(ScreenShaderData shader, EffectPriority priority = EffectPriority.VeryLow)
		{
			this._shader = shader;
			this._priority = priority;
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x0059B692 File Offset: 0x00599892
		public void Update(GameTime gameTime)
		{
			this._shader.UseGlobalOpacity(this.Opacity);
			this._shader.Update(gameTime);
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x0059B6B2 File Offset: 0x005998B2
		public void Apply(Vector2 textureSize, Vector2 sceneSize, Vector2 sceneOffset)
		{
			this._shader.UseSceneSize(sceneSize).UseSceneOffset(sceneOffset).UseImageSize0(textureSize).Apply();
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x0059B6D1 File Offset: 0x005998D1
		public ScreenShaderData GetShader()
		{
			return this._shader;
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x0059B6D9 File Offset: 0x005998D9
		public override void Activate(Vector2 position, params object[] args)
		{
			this._shader.UseGlobalOpacity(this.Opacity);
			this._shader.UseTargetPosition(position);
			this.Active = true;
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x0059B701 File Offset: 0x00599901
		public override void Deactivate(params object[] args)
		{
			this.Active = false;
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x0059B70A File Offset: 0x0059990A
		public bool IsInUse()
		{
			return this.Active || this.Opacity > 0f;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x0059B723 File Offset: 0x00599923
		public bool IsActive()
		{
			return this.Active;
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x0059B72B File Offset: 0x0059992B
		public override bool IsVisible()
		{
			return this.GetShader().CombinedOpacity > 0f && !this.IsHidden;
		}

		// Token: 0x04005D01 RID: 23809
		public bool Active;

		// Token: 0x04005D02 RID: 23810
		private ScreenShaderData _shader;

		// Token: 0x04005D03 RID: 23811
		public bool IsHidden;
	}
}
