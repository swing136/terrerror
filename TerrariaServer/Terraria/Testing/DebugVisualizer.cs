using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Testing
{
	// Token: 0x0200025C RID: 604
	public class DebugVisualizer
	{
		// Token: 0x06001F49 RID: 8009 RVA: 0x00523C52 File Offset: 0x00521E52
		private DebugVisualizer(bool ui)
		{
			this._ui = ui;
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x00523C6C File Offset: 0x00521E6C
		public void Add(Action<SpriteBatch> draw = null, int lifetime = 1)
		{
			this.items.Add(new DebugVisualizer.DrawItem(draw, lifetime));
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x00523C80 File Offset: 0x00521E80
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

		// Token: 0x06001F4C RID: 8012 RVA: 0x00523CEE File Offset: 0x00521EEE
		public void AddLine(Point start, Point end, Color colorStart, Color colorEnd = default(Color), int lifetime = 1, float width = 1f)
		{
			this.AddLine(start.ToVector2(), end.ToVector2(), colorStart, colorEnd, lifetime, width);
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x00523D09 File Offset: 0x00521F09
		public void AddRectangle(Rectangle rect, Color color, int lifetime = 1, float width = 1f)
		{
			this.AddRectangle(rect.TopLeft(), rect.BottomRight(), color, color, lifetime, width);
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x00523D24 File Offset: 0x00521F24
		public void AddRectangle(Vector2 start, Vector2 end, Color colorStart, Color colorEnd = default(Color), int lifetime = 1, float width = 1f)
		{
			this.AddLine(start, new Vector2(start.X, end.Y), colorStart, colorEnd, lifetime, width);
			this.AddLine(start, new Vector2(end.X, start.Y), colorStart, colorEnd, lifetime, width);
			this.AddLine(end, new Vector2(start.X, end.Y), colorStart, colorEnd, lifetime, width);
			this.AddLine(end, new Vector2(end.X, start.Y), colorStart, colorEnd, lifetime, width);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x00523DB0 File Offset: 0x00521FB0
		public void AddFilledRectangle(Rectangle rect, Color color, int lifetime = 1)
		{
			Vector2 vector = rect.TopLeft();
			Vector2 vector2 = rect.BottomRight();
			this.AddLine(new Vector2(vector.X, (vector.Y + vector2.Y) / 2f), new Vector2(vector2.X, (vector.Y + vector2.Y) / 2f), color, color, lifetime, (float)rect.Height);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x00523E17 File Offset: 0x00522017
		public static void PreUpdate()
		{
			DebugVisualizer.SetPhase(DebugVisualizer.UpdatePhase.Update);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x00523E1F File Offset: 0x0052201F
		public static void PreWorldUpdate()
		{
			DebugVisualizer.SetPhase(DebugVisualizer.UpdatePhase.UpdateInWorld);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x00523E27 File Offset: 0x00522027
		public static void PreDraw()
		{
			DebugVisualizer.SetPhase(DebugVisualizer.UpdatePhase.Draw);
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x00523E2F File Offset: 0x0052202F
		private static void SetPhase(DebugVisualizer.UpdatePhase phase)
		{
			DebugVisualizer.CurrentPhase = phase;
			DebugVisualizer.UI.Tick();
			DebugVisualizer.World.Tick();
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x00523E4C File Offset: 0x0052204C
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

		// Token: 0x06001F55 RID: 8021 RVA: 0x00523ECC File Offset: 0x005220CC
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

		// Token: 0x06001F56 RID: 8022 RVA: 0x00523F88 File Offset: 0x00522188
		public static IDisposable InPhase(DebugVisualizer.UpdatePhase phase)
		{
			return new DebugVisualizer.PhaseOverrideHandle(phase);
		}

		// Token: 0x04001AA9 RID: 6825
		public static readonly DebugVisualizer UI = new DebugVisualizer(true);

		// Token: 0x04001AAA RID: 6826
		public static readonly DebugVisualizer World = new DebugVisualizer(false);

		// Token: 0x04001AAB RID: 6827
		private static DebugVisualizer.UpdatePhase CurrentPhase;

		// Token: 0x04001AAC RID: 6828
		private readonly List<DebugVisualizer.DrawItem> items = new List<DebugVisualizer.DrawItem>();

		// Token: 0x04001AAD RID: 6829
		private readonly bool _ui;

		// Token: 0x0200025D RID: 605
		public enum UpdatePhase
		{
			// Token: 0x04001AAF RID: 6831
			Update,
			// Token: 0x04001AB0 RID: 6832
			UpdateInWorld,
			// Token: 0x04001AB1 RID: 6833
			Draw
		}

		// Token: 0x0200025E RID: 606
		private class DrawItem
		{
			// Token: 0x06001F58 RID: 8024 RVA: 0x00523FA8 File Offset: 0x005221A8
			public DrawItem(Action<SpriteBatch> draw, int lifetime)
			{
				this.Draw = draw;
				this.TimeLeft = lifetime;
			}

			// Token: 0x04001AB2 RID: 6834
			public readonly DebugVisualizer.UpdatePhase Phase = DebugVisualizer.CurrentPhase;

			// Token: 0x04001AB3 RID: 6835
			public readonly Action<SpriteBatch> Draw;

			// Token: 0x04001AB4 RID: 6836
			public int TimeLeft;
		}

		// Token: 0x0200025F RID: 607
		private class PhaseOverrideHandle : IDisposable
		{
			// Token: 0x06001F59 RID: 8025 RVA: 0x00523FCC File Offset: 0x005221CC
			public PhaseOverrideHandle(DebugVisualizer.UpdatePhase phase)
			{
				DebugVisualizer.UpdatePhase currentPhase = DebugVisualizer.CurrentPhase;
				DebugVisualizer.CurrentPhase = phase;
				this._prev = currentPhase;
			}

			// Token: 0x06001F5A RID: 8026 RVA: 0x00523FF2 File Offset: 0x005221F2
			public void Dispose()
			{
				DebugVisualizer.CurrentPhase = this._prev;
			}

			// Token: 0x04001AB5 RID: 6837
			private readonly DebugVisualizer.UpdatePhase _prev;
		}
	}
}
