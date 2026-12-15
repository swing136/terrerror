using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000683 RID: 1667
	public class UIParticleLayer : UIElement
	{
		// Token: 0x06003A95 RID: 14997 RVA: 0x00613BF4 File Offset: 0x00611DF4
		public UIParticleLayer()
		{
			this.IgnoresMouseInteraction = true;
			this.ParticleSystem = new ParticleRenderer();
			base.OnUpdate += this.ParticleSystemUpdate;
		}

		// Token: 0x06003A96 RID: 14998 RVA: 0x00613C20 File Offset: 0x00611E20
		private void ParticleSystemUpdate(UIElement affectedElement)
		{
			this.ParticleSystem.Update();
		}

		// Token: 0x06003A97 RID: 14999 RVA: 0x00613C30 File Offset: 0x00611E30
		public override void Recalculate()
		{
			base.Recalculate();
			Rectangle r = base.GetDimensions().ToRectangle();
			this.ParticleSystem.Settings.AnchorPosition = r.TopLeft() + this.AnchorPositionOffsetByPercents * r.Size() + this.AnchorPositionOffsetByPixels;
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x00613C89 File Offset: 0x00611E89
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			this.ParticleSystem.Draw(spriteBatch);
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x00613C97 File Offset: 0x00611E97
		public void AddParticle(IParticle particle)
		{
			this.ParticleSystem.Add(particle);
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x00613CA5 File Offset: 0x00611EA5
		public void ClearParticles()
		{
			this.ParticleSystem.Clear();
		}

		// Token: 0x04006976 RID: 26998
		public ParticleRenderer ParticleSystem;

		// Token: 0x04006977 RID: 26999
		public Vector2 AnchorPositionOffsetByPercents;

		// Token: 0x04006978 RID: 27000
		public Vector2 AnchorPositionOffsetByPixels;
	}
}
