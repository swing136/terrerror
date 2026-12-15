using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.IO;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048B RID: 1163
	public class FilterManager : EffectManager<Filter>
	{
		// Token: 0x06002BCF RID: 11215 RVA: 0x0059B771 File Offset: 0x00599971
		public void BindTo(Preferences preferences)
		{
			preferences.OnSave += this.Configuration_OnSave;
			preferences.OnLoad += this.Configuration_OnLoad;
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x0059B797 File Offset: 0x00599997
		private void Configuration_OnSave(Preferences preferences)
		{
			preferences.Put("FilterLimit", this._filterLimit);
			preferences.Put("FilterPriorityThreshold", Enum.GetName(typeof(EffectPriority), this._priorityThreshold));
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x0059B7D4 File Offset: 0x005999D4
		private void Configuration_OnLoad(Preferences preferences)
		{
			this._filterLimit = preferences.Get<int>("FilterLimit", 16);
			EffectPriority priorityThreshold;
			if (Enum.TryParse<EffectPriority>(preferences.Get<string>("FilterPriorityThreshold", "VeryLow"), out priorityThreshold))
			{
				this._priorityThreshold = priorityThreshold;
			}
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x0059B814 File Offset: 0x00599A14
		public override void OnActivate(Filter effect, Vector2 position)
		{
			if (this._activeFilters.Contains(effect))
			{
				if (effect.Active)
				{
					return;
				}
				if (effect.Priority >= this._priorityThreshold)
				{
					this._activeFilterCount--;
				}
				this._activeFilters.Remove(effect);
			}
			else
			{
				effect.Opacity = 0f;
			}
			if (effect.Priority >= this._priorityThreshold)
			{
				this._activeFilterCount++;
			}
			if (this._activeFilters.Count == 0)
			{
				this._activeFilters.AddLast(effect);
				return;
			}
			for (LinkedListNode<Filter> linkedListNode = this._activeFilters.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				Filter value = linkedListNode.Value;
				if (effect.Priority <= value.Priority)
				{
					this._activeFilters.AddAfter(linkedListNode, effect);
					return;
				}
			}
			this._activeFilters.AddLast(effect);
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x0059B8EE File Offset: 0x00599AEE
		public void BeginCapture(RenderTarget2D screenTarget1)
		{
			this._captureThisFrame = true;
			Main.instance.GraphicsDevice.SetRenderTarget(screenTarget1);
			Main.instance.GraphicsDevice.Clear(Color.Transparent);
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x0059B91C File Offset: 0x00599B1C
		public void Update(GameTime gameTime)
		{
			LinkedListNode<Filter> linkedListNode = this._activeFilters.First;
			int count = this._activeFilters.Count;
			int num = 0;
			while (linkedListNode != null)
			{
				Filter value = linkedListNode.Value;
				LinkedListNode<Filter> next = linkedListNode.Next;
				bool flag = false;
				if (value.Priority >= this._priorityThreshold)
				{
					num++;
					if (num > this._activeFilterCount - this._filterLimit)
					{
						value.Update(gameTime);
						flag = true;
					}
				}
				if (value.Active && flag)
				{
					value.Opacity = Math.Min(value.Opacity + (float)gameTime.ElapsedGameTime.TotalSeconds * 1f, 1f);
				}
				else
				{
					value.Opacity = Math.Max(value.Opacity - (float)gameTime.ElapsedGameTime.TotalSeconds * 1f, 0f);
				}
				if (!value.Active && value.Opacity == 0f)
				{
					if (value.Priority >= this._priorityThreshold)
					{
						this._activeFilterCount--;
					}
					this._activeFilters.Remove(linkedListNode);
				}
				linkedListNode = next;
			}
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x0059BA2C File Offset: 0x00599C2C
		public void EndCapture(RenderTarget2D finalTexture, RenderTarget2D screenTarget1, RenderTarget2D screenTarget2)
		{
			this.EndCapture(finalTexture, screenTarget1, screenTarget2, screenTarget1.Size(), screenTarget1.Size(), Vector2.Zero);
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x0059BA48 File Offset: 0x00599C48
		public void EndCapture(RenderTarget2D finalTexture, RenderTarget2D screenTarget1, RenderTarget2D screenTarget2, Vector2 screenSize, Vector2 sceneSize, Vector2 sceneOffset)
		{
			if (!this._captureThisFrame)
			{
				return;
			}
			this._captureThisFrame = false;
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			Rectangle value = new Rectangle(0, 0, (int)screenSize.X, (int)screenSize.Y);
			RenderTarget2D renderTarget2D = screenTarget1;
			RenderTarget2D renderTarget = screenTarget2;
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			graphicsDevice.SetRenderTarget(renderTarget);
			graphicsDevice.Clear(Color.Transparent);
			Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
			SpriteEffects effects = Main.GameViewMatrix.Effects;
			Main.spriteBatch.Draw(Main.skyTarget, Vector2.Zero, new Rectangle?(value), Color.White, 0f, Vector2.Zero, 1f, effects, 0f);
			Main.spriteBatch.Draw(renderTarget2D, Vector2.Zero, new Rectangle?(value), Color.White, 0f, Vector2.Zero, 1f, effects, 0f);
			Main.spriteBatch.End();
			Utils.Swap<RenderTarget2D>(ref renderTarget, ref renderTarget2D);
			int num = 0;
			LinkedListNode<Filter> linkedListNode = this._activeFilters.First;
			Filter filter = null;
			while (linkedListNode != null)
			{
				Filter value2 = linkedListNode.Value;
				LinkedListNode<Filter> next = linkedListNode.Next;
				if (value2.Priority >= this._priorityThreshold)
				{
					num++;
					if (num > this._activeFilterCount - this._filterLimit && value2.IsVisible())
					{
						if (filter != null)
						{
							graphicsDevice.SetRenderTarget(renderTarget);
							graphicsDevice.Clear(Color.Transparent);
							Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
							filter.Apply(renderTarget2D.Size(), sceneSize, sceneOffset);
							Main.spriteBatch.Draw(renderTarget2D, Vector2.Zero, new Rectangle?(value), Main.ColorOfTheSkies);
							Main.spriteBatch.End();
							Utils.Swap<RenderTarget2D>(ref renderTarget, ref renderTarget2D);
						}
						filter = value2;
					}
				}
				linkedListNode = next;
			}
			graphicsDevice.SetRenderTarget(finalTexture);
			graphicsDevice.Clear(Color.Transparent);
			if (Main.player[Main.myPlayer].gravDir == -1f)
			{
				Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.EffectMatrix);
			}
			else
			{
				Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
			}
			if (filter != null)
			{
				filter.Apply(renderTarget2D.Size(), sceneSize, sceneOffset);
				Main.spriteBatch.Draw(renderTarget2D, Vector2.Zero, new Rectangle?(value), Main.ColorOfTheSkies);
			}
			else
			{
				Main.spriteBatch.Draw(renderTarget2D, Vector2.Zero, new Rectangle?(value), Color.White);
			}
			Main.spriteBatch.End();
			for (int i = 0; i < 8; i++)
			{
				graphicsDevice.Textures[i] = null;
			}
			TimeLogger.Filters.AddTime(fromTimestamp);
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x0059BCF3 File Offset: 0x00599EF3
		public bool HasActiveFilter()
		{
			return this._activeFilters.Count != 0;
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x0059BD03 File Offset: 0x00599F03
		public bool CanCapture()
		{
			return this.HasActiveFilter();
		}

		// Token: 0x04005D05 RID: 23813
		private const float OPACITY_RATE = 1f;

		// Token: 0x04005D06 RID: 23814
		private LinkedList<Filter> _activeFilters = new LinkedList<Filter>();

		// Token: 0x04005D07 RID: 23815
		private int _filterLimit = 16;

		// Token: 0x04005D08 RID: 23816
		private EffectPriority _priorityThreshold;

		// Token: 0x04005D09 RID: 23817
		private int _activeFilterCount;

		// Token: 0x04005D0A RID: 23818
		private bool _captureThisFrame;
	}
}
