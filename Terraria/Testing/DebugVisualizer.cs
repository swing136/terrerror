using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Testing
{
	// Token: 0x020002D8 RID: 728
	public class DebugVisualizer
	{
		// Token: 0x0600246F RID: 9327 RVA: 0x005507D3 File Offset: 0x0054E9D3
		private DebugVisualizer(bool ui)
		{
			this._ui = ui;
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x005507ED File Offset: 0x0054E9ED
		public void Add(Action<SpriteBatch> draw = null, int lifetime = 1)
		{
			this.items.Add(new DebugVisualizer.DrawItem(draw, lifetime));
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x00550804 File Offset: 0x0054EA04
		public void AddLine(Vector2 start, Vector2 end, Color colorStart, Color colorEnd = default(Color), int lifetime = 1, float width = 1f)
		{
			if (colorEnd == default(Color))
			{
				colorEnd = colorStart;
			}
			this.Add(delegate(SpriteBatch sb)
			{
				Utils.DrawLine(sb, start, end, colorStart, colorEnd, width);
			}, lifetime);
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x00550872 File Offset: 0x0054EA72
		public void AddLine(Point start, Point end, Color colorStart, Color colorEnd = default(Color), int lifetime = 1, float width = 1f)
		{
			this.AddLine(start.ToVector2(), end.ToVector2(), colorStart, colorEnd, lifetime, width);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x0055088D File Offset: 0x0054EA8D
		public void AddRectangle(Rectangle rect, Color color, int lifetime = 1, float width = 1f)
		{
			this.AddRectangle(rect.TopLeft(), rect.BottomRight(), color, color, lifetime, width);
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x005508A8 File Offset: 0x0054EAA8
		public void AddRectangle(Vector2 start, Vector2 end, Color colorStart, Color colorEnd = default(Color), int lifetime = 1, float width = 1f)
		{
			this.AddLine(start, new Vector2(start.X, end.Y), colorStart, colorEnd, lifetime, width);
			this.AddLine(start, new Vector2(end.X, start.Y), colorStart, colorEnd, lifetime, width);
			this.AddLine(end, new Vector2(start.X, end.Y), colorStart, colorEnd, lifetime, width);
			this.AddLine(end, new Vector2(end.X, start.Y), colorStart, colorEnd, lifetime, width);
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00550934 File Offset: 0x0054EB34
		public void AddFilledRectangle(Rectangle rect, Color color, int lifetime = 1)
		{
			Vector2 vector = rect.TopLeft();
			Vector2 vector2 = rect.BottomRight();
			this.AddLine(new Vector2(vector.X, (vector.Y + vector2.Y) / 2f), new Vector2(vector2.X, (vector.Y + vector2.Y) / 2f), color, color, lifetime, (float)rect.Height);
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x0055099B File Offset: 0x0054EB9B
		public static void PreUpdate()
		{
			DebugVisualizer.SetPhase(DebugVisualizer.UpdatePhase.Update);
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x005509A3 File Offset: 0x0054EBA3
		public static void PreWorldUpdate()
		{
			DebugVisualizer.SetPhase(DebugVisualizer.UpdatePhase.UpdateInWorld);
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x005509AB File Offset: 0x0054EBAB
		public static void PreDraw()
		{
			DebugVisualizer.SetPhase(DebugVisualizer.UpdatePhase.Draw);
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x005509B3 File Offset: 0x0054EBB3
		private static void SetPhase(DebugVisualizer.UpdatePhase phase)
		{
			DebugVisualizer.CurrentPhase = phase;
			DebugVisualizer.UI.Tick();
			DebugVisualizer.World.Tick();
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x005509D0 File Offset: 0x0054EBD0
		public void Tick()
		{
			int num = 0;
			for (int i = 0; i < this.items.Count; i++)
			{
				DebugVisualizer.DrawItem drawItem = this.items[i];
				if (drawItem.Phase == DebugVisualizer.CurrentPhase)
				{
					drawItem.TimeLeft--;
				}
				if (drawItem.TimeLeft > 0)
				{
					this.items[num++] = drawItem;
				}
			}
			this.items.RemoveRange(num, this.items.Count - num);
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x00550A50 File Offset: 0x0054EC50
		public void Draw(SpriteBatch spriteBatch)
		{
			if (this.items.Count == 0)
			{
				return;
			}
			spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, null, null, this._ui ? (Matrix.CreateTranslation(Main.screenPosition.X, Main.screenPosition.Y, 0f) * Main.UIScaleMatrix) : Main.GameViewMatrix.TransformationMatrix);
			foreach (DebugVisualizer.DrawItem drawItem in this.items)
			{
				drawItem.Draw(spriteBatch);
			}
			spriteBatch.End();
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x00550B0C File Offset: 0x0054ED0C
		public static IDisposable InPhase(DebugVisualizer.UpdatePhase phase)
		{
			return new DebugVisualizer.PhaseOverrideHandle(phase);
		}

		// Token: 0x04001E60 RID: 7776
		public static readonly DebugVisualizer UI = new DebugVisualizer(true);

		// Token: 0x04001E61 RID: 7777
		public static readonly DebugVisualizer World = new DebugVisualizer(false);

		// Token: 0x04001E62 RID: 7778
		private static DebugVisualizer.UpdatePhase CurrentPhase;

		// Token: 0x04001E63 RID: 7779
		private readonly List<DebugVisualizer.DrawItem> items = new List<DebugVisualizer.DrawItem>();

		// Token: 0x04001E64 RID: 7780
		private readonly bool _ui;

		// Token: 0x020002D9 RID: 729
		public enum UpdatePhase
		{
			// Token: 0x04001E66 RID: 7782
			Update,
			// Token: 0x04001E67 RID: 7783
			UpdateInWorld,
			// Token: 0x04001E68 RID: 7784
			Draw
		}

		// Token: 0x020002DA RID: 730
		private class DrawItem
		{
			// Token: 0x0600247E RID: 9342 RVA: 0x00550B2C File Offset: 0x0054ED2C
			public DrawItem(Action<SpriteBatch> draw, int lifetime)
			{
				this.Draw = draw;
				this.TimeLeft = lifetime;
			}

			// Token: 0x04001E69 RID: 7785
			public readonly DebugVisualizer.UpdatePhase Phase = DebugVisualizer.CurrentPhase;

			// Token: 0x04001E6A RID: 7786
			public readonly Action<SpriteBatch> Draw;

			// Token: 0x04001E6B RID: 7787
			public int TimeLeft;
		}

		// Token: 0x020002DB RID: 731
		private class PhaseOverrideHandle : IDisposable
		{
			// Token: 0x0600247F RID: 9343 RVA: 0x00550B50 File Offset: 0x0054ED50
			public PhaseOverrideHandle(DebugVisualizer.UpdatePhase phase)
			{
				DebugVisualizer.UpdatePhase currentPhase = DebugVisualizer.CurrentPhase;
				DebugVisualizer.CurrentPhase = phase;
				this._prev = currentPhase;
			}

			// Token: 0x06002480 RID: 9344 RVA: 0x00550B76 File Offset: 0x0054ED76
			public void Dispose()
			{
				DebugVisualizer.CurrentPhase = this._prev;
			}

			// Token: 0x04001E6C RID: 7788
			private readonly DebugVisualizer.UpdatePhase _prev;
		}
	}
}
