using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000847 RID: 2119
	public class UIParticleLayer : UIElement
	{
		// Token: 0x06004241 RID: 16961 RVA: 0x0063E753 File Offset: 0x0063C953
		public UIParticleLayer()
		{
			this.IgnoresMouseInteraction = true;
			this.ParticleSystem = new ParticleRenderer();
			base.OnUpdate += this.ParticleSystemUpdate;
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x0063E77F File Offset: 0x0063C97F
		private void ParticleSystemUpdate(UIElement affectedElement)
		{
			this.ParticleSystem.Update();
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x0063E78C File Offset: 0x0063C98C
		public override void Recalculate()
		{
			base.Recalculate();
			Rectangle r = base.GetDimensions().ToRectangle();
			this.ParticleSystem.Settings.AnchorPosition = r.TopLeft() + this.AnchorPositionOffsetByPercents * r.Size() + this.AnchorPositionOffsetByPixels;
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x0063E7E5 File Offset: 0x0063C9E5
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			this.ParticleSystem.Draw(spriteBatch);
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x0063E7F3 File Offset: 0x0063C9F3
		public void AddParticle(IParticle particle)
		{
			this.ParticleSystem.Add(particle);
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x0063E801 File Offset: 0x0063CA01
		public void ClearParticles()
		{
			this.ParticleSystem.Clear();
		}

		// Token: 0x04006D7E RID: 28030
		public ParticleRenderer ParticleSystem;

		// Token: 0x04006D7F RID: 28031
		public Vector2 AnchorPositionOffsetByPercents;

		// Token: 0x04006D80 RID: 28032
		public Vector2 AnchorPositionOffsetByPixels;
	}
}
