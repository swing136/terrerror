using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.IO;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048F RID: 1167
	public class FilterManager : EffectManager<Filter>
	{
		// Token: 0x06002CF6 RID: 11510 RVA: 0x0059F401 File Offset: 0x0059D601
		public void BindTo(Preferences preferences)
		{
			preferences.OnSave += this.Configuration_OnSave;
			preferences.OnLoad += this.Configuration_OnLoad;
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x0059F427 File Offset: 0x0059D627
		private void Configuration_OnSave(Preferences preferences)
		{
			preferences.Put("FilterLimit", this._filterLimit);
			preferences.Put("FilterPriorityThreshold", Enum.GetName(typeof(EffectPriority), this._priorityThreshold));
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x0059F464 File Offset: 0x0059D664
		private void Configuration_OnLoad(Preferences preferences)
		{
			this._filterLimit = preferences.Get<int>("FilterLimit", 16);
			EffectPriority priorityThreshold;
			if (Enum.TryParse<EffectPriority>(preferences.Get<string>("FilterPriorityThreshold", "VeryLow"), out priorityThreshold))
			{
				this._priorityThreshold = priorityThreshold;
			}
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x0059F4A4 File Offset: 0x0059D6A4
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

		// Token: 0x06002CFA RID: 11514 RVA: 0x0059F57E File Offset: 0x0059D77E
		public void BeginCapture(RenderTarget2D screenTarget1)
		{
			this._captureThisFrame = true;
			Main.instance.GraphicsDevice.SetRenderTarget(screenTarget1);
			Main.instance.GraphicsDevice.Clear(Color.Transparent);
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x0059F5AC File Offset: 0x0059D7AC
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

		// Token: 0x06002CFC RID: 11516 RVA: 0x0059F6BC File Offset: 0x0059D8BC
		public void EndCapture(RenderTarget2D finalTexture, RenderTarget2D screenTarget1, RenderTarget2D screenTarget2)
		{
			this.EndCapture(finalTexture, screenTarget1, screenTarget2, screenTarget1.Size(), screenTarget1.Size(), Vector2.Zero);
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x0059F6D8 File Offset: 0x0059D8D8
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

		// Token: 0x06002CFE RID: 11518 RVA: 0x0059F983 File Offset: 0x0059DB83
		public bool HasActiveFilter()
		{
			return this._activeFilters.Count != 0;
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x0059F993 File Offset: 0x0059DB93
		public bool CanCapture()
		{
			return this.HasActiveFilter();
		}

		// Token: 0x04005D96 RID: 23958
		private const float OPACITY_RATE = 1f;

		// Token: 0x04005D97 RID: 23959
		private LinkedList<Filter> _activeFilters = new LinkedList<Filter>();

		// Token: 0x04005D98 RID: 23960
		private int _filterLimit = 16;

		// Token: 0x04005D99 RID: 23961
		private EffectPriority _priorityThreshold;

		// Token: 0x04005D9A RID: 23962
		private int _activeFilterCount;

		// Token: 0x04005D9B RID: 23963
		private bool _captureThisFrame;
	}
}
