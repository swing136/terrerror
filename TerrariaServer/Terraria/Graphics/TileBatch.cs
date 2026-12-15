using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Testing;

namespace Terraria.Graphics
{
	// Token: 0x02000453 RID: 1107
	public class TileBatch
	{
		// Token: 0x06002A5C RID: 10844 RVA: 0x0058AB98 File Offset: 0x00588D98
		public TileBatch(GraphicsDevice graphicsDevice)
		{
			this._graphicsDevice = graphicsDevice;
			this._spriteBatch = new SpriteBatch(graphicsDevice);
			this.Allocate();
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x0058AC4C File Offset: 0x00588E4C
		private void Allocate()
		{
			if (this._vertexBuffer == null || this._vertexBuffer.IsDisposed)
			{
				this._vertexBuffer = new DynamicVertexBuffer(this._graphicsDevice, typeof(VertexPositionColorTexture), 8192, BufferUsage.WriteOnly);
				this._vertexBufferPosition = 0;
				this._vertexBuffer.ContentLost += delegate(object <p0>, EventArgs <p1>)
				{
					this._vertexBufferPosition = 0;
				};
			}
			if (this._indexBuffer == null || this._indexBuffer.IsDisposed)
			{
				if (this._fallbackIndexData == null)
				{
					this._fallbackIndexData = new short[12288];
					for (int i = 0; i < 2048; i++)
					{
						this._fallbackIndexData[i * 6] = (short)(i * 4);
						this._fallbackIndexData[i * 6 + 1] = (short)(i * 4 + 1);
						this._fallbackIndexData[i * 6 + 2] = (short)(i * 4 + 2);
						this._fallbackIndexData[i * 6 + 3] = (short)(i * 4);
						this._fallbackIndexData[i * 6 + 4] = (short)(i * 4 + 2);
						this._fallbackIndexData[i * 6 + 5] = (short)(i * 4 + 3);
					}
				}
				this._indexBuffer = new DynamicIndexBuffer(this._graphicsDevice, typeof(short), 12288, BufferUsage.WriteOnly);
				this._indexBuffer.SetData<short>(this._fallbackIndexData);
				this._indexBuffer.ContentLost += delegate(object <p0>, EventArgs <p1>)
				{
					this._indexBuffer.SetData<short>(this._fallbackIndexData);
				};
			}
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x0058ADA0 File Offset: 0x00588FA0
		private void FlushRenderState()
		{
			this.Allocate();
			this._graphicsDevice.SetVertexBuffer(this._vertexBuffer);
			this._graphicsDevice.Indices = this._indexBuffer;
			this._graphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
			this._drawCalls = 0;
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x0058ADF2 File Offset: 0x00588FF2
		public void Dispose()
		{
			if (this._vertexBuffer != null)
			{
				this._vertexBuffer.Dispose();
			}
			if (this._indexBuffer != null)
			{
				this._indexBuffer.Dispose();
			}
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x0058AE1A File Offset: 0x0058901A
		public void Begin(RasterizerState rasterizer, Matrix transformation)
		{
			this._spriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, rasterizer, null, transformation);
			this._spriteBatch.End();
			if (this._queuedSpriteCount > 0)
			{
				throw new InvalidOperationException("Sprites have already been added before calling Begin");
			}
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x0058AE4D File Offset: 0x0058904D
		public void Begin()
		{
			this.Begin(RasterizerState.CullCounterClockwise, Matrix.Identity);
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x0058AE5F File Offset: 0x0058905F
		public int Restart()
		{
			return this.End();
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x0058AE67 File Offset: 0x00589067
		public void SetLayer(uint layer, byte stack = 0)
		{
			if (layer >= 16777216U)
			{
				throw new ArgumentOutOfRangeException("Max Layer Exceeded");
			}
			this.SetLayerStack(layer << 8 | (uint)stack);
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x0058AE87 File Offset: 0x00589087
		public void SetLayerStack(uint layerStack)
		{
			if (!this._layeredSortingEnabled)
			{
				if (this._queuedSpriteCount > 0)
				{
					throw new InvalidOperationException("Sprites have already been added before setting the first layer");
				}
				this._layeredSortingEnabled = true;
			}
			this._nextLayerStack = new uint?(layerStack);
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x0058AEB8 File Offset: 0x005890B8
		public unsafe void Draw(Texture2D texture, Vector2 position, VertexColors colors)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				Vector2 vector = texture.Size();
				ptr2->Source.X = 0f;
				ptr2->Source.Y = 0f;
				ptr2->Source.Z = vector.X;
				ptr2->Source.W = vector.Y;
				ptr2->Destination.X = position.X;
				ptr2->Destination.Y = position.Y;
				ptr2->Destination.Z = vector.X;
				ptr2->Destination.W = vector.Y;
				ptr2->Origin = default(Vector2);
				ptr2->Colors = colors;
				ptr2->Rotation = 0f;
				ptr2->Effects = SpriteEffects.None;
			}
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x0058AF90 File Offset: 0x00589190
		public unsafe void Draw(Texture2D texture, Vector2 position, Rectangle sourceRectangle, VertexColors colors, Vector2 origin = default(Vector2), float scale = 1f, SpriteEffects effects = SpriteEffects.None)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = (float)sourceRectangle.X;
				ptr2->Source.Y = (float)sourceRectangle.Y;
				ptr2->Source.Z = (float)sourceRectangle.Width;
				ptr2->Source.W = (float)sourceRectangle.Height;
				ptr2->Destination.X = position.X;
				ptr2->Destination.Y = position.Y;
				ptr2->Destination.Z = scale * (float)sourceRectangle.Width;
				ptr2->Destination.W = scale * (float)sourceRectangle.Height;
				ptr2->Origin = origin;
				ptr2->Colors = colors;
				ptr2->Rotation = 0f;
				ptr2->Effects = effects;
			}
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x0058B070 File Offset: 0x00589270
		public unsafe void Draw(Texture2D texture, Vector4 destination, VertexColors colors)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = 0f;
				ptr2->Source.Y = 0f;
				ptr2->Source.Z = (float)texture.Width;
				ptr2->Source.W = (float)texture.Height;
				ptr2->Destination = destination;
				ptr2->Origin = default(Vector2);
				ptr2->Colors = colors;
				ptr2->Rotation = 0f;
				ptr2->Effects = SpriteEffects.None;
			}
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x0058B108 File Offset: 0x00589308
		public unsafe void Draw(Texture2D texture, Vector4 destination, Rectangle sourceRectangle, VertexColors colors)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = (float)sourceRectangle.X;
				ptr2->Source.Y = (float)sourceRectangle.Y;
				ptr2->Source.Z = (float)sourceRectangle.Width;
				ptr2->Source.W = (float)sourceRectangle.Height;
				ptr2->Destination = destination;
				ptr2->Origin = default(Vector2);
				ptr2->Colors = colors;
				ptr2->Rotation = 0f;
				ptr2->Effects = SpriteEffects.None;
			}
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x0058B1A4 File Offset: 0x005893A4
		public unsafe void Draw(Texture2D texture, Vector4 destination, Rectangle sourceRectangle, VertexColors colors, Vector2 origin = default(Vector2), SpriteEffects effects = SpriteEffects.None, float rotation = 0f)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = (float)sourceRectangle.X;
				ptr2->Source.Y = (float)sourceRectangle.Y;
				ptr2->Source.Z = (float)sourceRectangle.Width;
				ptr2->Source.W = (float)sourceRectangle.Height;
				ptr2->Destination = destination;
				ptr2->Origin = origin;
				ptr2->Colors = colors;
				ptr2->Rotation = rotation;
				ptr2->Effects = effects;
			}
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x0058B23C File Offset: 0x0058943C
		public unsafe void Draw(Texture2D texture, Vector4 destination, VertexColors colors, Vector2 origin = default(Vector2), SpriteEffects effects = SpriteEffects.None, float rotation = 0f)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = 0f;
				ptr2->Source.Y = 0f;
				ptr2->Source.Z = (float)texture.Width;
				ptr2->Source.W = (float)texture.Height;
				ptr2->Destination = destination;
				ptr2->Origin = origin;
				ptr2->Colors = colors;
				ptr2->Rotation = rotation;
				ptr2->Effects = effects;
			}
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x0058B2CC File Offset: 0x005894CC
		public unsafe void Draw(Texture2D texture, Rectangle destinationRectangle, VertexColors colors)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = 0f;
				ptr2->Source.Y = 0f;
				ptr2->Source.Z = (float)texture.Width;
				ptr2->Source.W = (float)texture.Height;
				ptr2->Destination.X = (float)destinationRectangle.X;
				ptr2->Destination.Y = (float)destinationRectangle.Y;
				ptr2->Destination.Z = (float)destinationRectangle.Width;
				ptr2->Destination.W = (float)destinationRectangle.Height;
				ptr2->Origin = default(Vector2);
				ptr2->Colors = colors;
				ptr2->Rotation = 0f;
				ptr2->Effects = SpriteEffects.None;
			}
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x0058B3A4 File Offset: 0x005895A4
		public unsafe void Draw(Texture2D texture, Rectangle destinationRectangle, Rectangle sourceRectangle, VertexColors colors)
		{
			int nextSpriteIndex = this.GetNextSpriteIndex(texture);
			fixed (TileBatch.SpriteData* ptr = &this._spriteDataQueue[nextSpriteIndex])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				ptr2->Source.X = (float)sourceRectangle.X;
				ptr2->Source.Y = (float)sourceRectangle.Y;
				ptr2->Source.Z = (float)sourceRectangle.Width;
				ptr2->Source.W = (float)sourceRectangle.Height;
				ptr2->Destination.X = (float)destinationRectangle.X;
				ptr2->Destination.Y = (float)destinationRectangle.Y;
				ptr2->Destination.Z = (float)destinationRectangle.Width;
				ptr2->Destination.W = (float)destinationRectangle.Height;
				ptr2->Origin = default(Vector2);
				ptr2->Colors = colors;
				ptr2->Rotation = 0f;
				ptr2->Effects = SpriteEffects.None;
			}
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x0058B480 File Offset: 0x00589680
		private static short[] CreateIndexData()
		{
			short[] array = new short[12288];
			for (int i = 0; i < 2048; i++)
			{
				array[i * 6] = (short)(i * 4);
				array[i * 6 + 1] = (short)(i * 4 + 1);
				array[i * 6 + 2] = (short)(i * 4 + 2);
				array[i * 6 + 3] = (short)(i * 4);
				array[i * 6 + 4] = (short)(i * 4 + 2);
				array[i * 6 + 5] = (short)(i * 4 + 3);
			}
			return array;
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x0058B4F4 File Offset: 0x005896F4
		private int GetNextSpriteIndex(Texture2D texture)
		{
			if (this._layeredSortingEnabled)
			{
				if (this._nextLayerStack != null)
				{
					uint value = this._nextLayerStack.Value;
					if (texture != this._currentBatchKey.Texture || value != this._currentBatchKey.LayerStack)
					{
						this.SwitchBatch(texture, value);
					}
				}
				else if (texture != this._currentBatchKey.Texture)
				{
					this.SwitchBatch(texture, this._currentBatchKey.LayerStack + 1U);
				}
				this._nextLayerStack = null;
				return this.GetNextSpriteIndex(ref this._batches[this._currentBatchIndex]);
			}
			if (this._queuedSpriteCount >= this._spriteDataQueue.Length)
			{
				Array.Resize<TileBatch.SpriteData>(ref this._spriteDataQueue, this._spriteDataQueue.Length << 1);
			}
			if (this._queuedSpriteCount >= this._spriteTextures.Length)
			{
				Array.Resize<Texture2D>(ref this._spriteTextures, this._spriteTextures.Length << 1);
			}
			this._spriteTextures[this._queuedSpriteCount] = texture;
			int queuedSpriteCount = this._queuedSpriteCount;
			this._queuedSpriteCount = queuedSpriteCount + 1;
			return queuedSpriteCount;
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x0058B5FC File Offset: 0x005897FC
		private int GetNextSpriteIndex(ref TileBatch.LayerBatch layerBatchState)
		{
			if (layerBatchState.CurrentSliceIsFull)
			{
				int newSpriteBufferSlice = this.GetNewSpriteBufferSlice(layerBatchState.Length);
				this._batchData[layerBatchState.Tail].Next = newSpriteBufferSlice;
				layerBatchState.Tail = newSpriteBufferSlice;
				layerBatchState.NextSprite = this._batchData[newSpriteBufferSlice].Start;
			}
			layerBatchState.Length++;
			int nextSprite = layerBatchState.NextSprite;
			layerBatchState.NextSprite = nextSprite + 1;
			return nextSprite;
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x0058B66C File Offset: 0x0058986C
		private int GetNewSpriteBufferSlice(int length)
		{
			if (this._batchDataCount == this._batchData.Length)
			{
				Array.Resize<TileBatch.DataSlice>(ref this._batchData, this._batchData.Length * 2);
			}
			int batchDataCount = this._batchDataCount;
			this._batchDataCount = batchDataCount + 1;
			int num = batchDataCount;
			this._batchData[num] = new TileBatch.DataSlice
			{
				Start = this._queuedSpriteCount,
				Length = length
			};
			this._queuedSpriteCount += length;
			while (this._queuedSpriteCount > this._spriteDataQueue.Length)
			{
				Array.Resize<TileBatch.SpriteData>(ref this._spriteDataQueue, this._spriteDataQueue.Length * 2);
			}
			return num;
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x0058B710 File Offset: 0x00589910
		private void SwitchBatch(Texture2D texture, uint layerStack)
		{
			TileBatch.LayerBatchKey currentBatchKey = this._currentBatchKey;
			int currentBatchIndex = this._currentBatchIndex;
			this._currentBatchKey = new TileBatch.LayerBatchKey
			{
				LayerStack = layerStack,
				Texture = texture
			};
			uint num = layerStack >> 14 | (layerStack & 65535U);
			if ((ulong)num < (ulong)((long)this._batchLookupCache.Length) && this._batchLookupCache[(int)num].Texture == texture)
			{
				this._currentBatchIndex = this._batchLookupCache[(int)num].BatchIndex;
			}
			else if (!this._batchLookup.TryGetValue(this._currentBatchKey, out this._currentBatchIndex))
			{
				this.CreateBatch();
			}
			uint num2 = currentBatchKey.LayerStack >> 14 | (currentBatchKey.LayerStack & 65535U);
			if ((ulong)num2 < (ulong)((long)this._batchLookupCache.Length))
			{
				this._batchLookupCache[(int)num2] = new TileBatch.RecentLayerCacheEntry(currentBatchKey.Texture, currentBatchIndex);
			}
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x0058B7F0 File Offset: 0x005899F0
		private void CreateBatch()
		{
			Texture2D texture = this._currentBatchKey.Texture;
			ushort texture2;
			int num;
			if (!this._textureIdLookup.TryGetValue(texture, out texture2))
			{
				texture2 = (this._textureIdLookup[texture] = (ushort)this._passTextureCount);
				if (this._passTextureCount == this._passTextures.Length)
				{
					Array.Resize<Texture2D>(ref this._passTextures, this._passTextures.Length * 2);
				}
				Texture2D[] passTextures = this._passTextures;
				num = this._passTextureCount;
				this._passTextureCount = num + 1;
				passTextures[num] = texture;
			}
			if (this._batchCount == this._batches.Length)
			{
				Array.Resize<TileBatch.LayerBatch>(ref this._batches, this._batches.Length * 2);
			}
			int newSpriteBufferSlice = this.GetNewSpriteBufferSlice(2);
			TileBatch.LayerBatch[] batches = this._batches;
			num = this._batchCount;
			this._batchCount = num + 1;
			batches[this._currentBatchIndex = num] = new TileBatch.LayerBatch
			{
				LayerStack = this._currentBatchKey.LayerStack,
				Texture = texture2,
				Head = newSpriteBufferSlice,
				Tail = newSpriteBufferSlice,
				NextSprite = this._batchData[newSpriteBufferSlice].Start
			};
			this._batchLookup[this._currentBatchKey] = this._currentBatchIndex;
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x0058B921 File Offset: 0x00589B21
		public int End()
		{
			this._layeredSortingEnabled = false;
			if (this._queuedSpriteCount == 0)
			{
				return 0;
			}
			this.FlushRenderState();
			if (this._passTextureCount > 0)
			{
				this.FlushLayered();
			}
			else
			{
				this.Flush();
			}
			return this._drawCalls;
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x0058B958 File Offset: 0x00589B58
		private void Flush()
		{
			Texture2D texture2D = null;
			int num = 0;
			for (int i = 0; i < this._queuedSpriteCount; i++)
			{
				if (this._spriteTextures[i] != texture2D)
				{
					if (i > num)
					{
						this.RenderBatch(texture2D, this._spriteDataQueue, num, i - num);
					}
					num = i;
					texture2D = this._spriteTextures[i];
				}
			}
			this.RenderBatch(texture2D, this._spriteDataQueue, num, this._queuedSpriteCount - num);
			Array.Clear(this._spriteTextures, 0, this._queuedSpriteCount);
			this._queuedSpriteCount = 0;
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x0058B9D4 File Offset: 0x00589BD4
		private void RenderBatch(Texture2D texture, TileBatch.SpriteData[] sprites, int offset, int count)
		{
			this._graphicsDevice.Textures[0] = texture;
			while (count > 0)
			{
				SetDataOptions options = SetDataOptions.NoOverwrite;
				int num = count;
				if (num > 2048 - this._vertexBufferPosition)
				{
					num = 2048 - this._vertexBufferPosition;
					if (num < 256)
					{
						this._vertexBufferPosition = 0;
						options = SetDataOptions.Discard;
						num = count;
						if (num > 2048)
						{
							num = 2048;
						}
					}
				}
				this.FillVertexBuffer(texture, sprites, offset, num, 0);
				int offsetInBytes = this._vertexBufferPosition * sizeof(VertexPositionColorTexture) * 4;
				this._vertexBuffer.SetData<VertexPositionColorTexture>(offsetInBytes, this._vertices, 0, num * 4, sizeof(VertexPositionColorTexture), options);
				int minVertexIndex = this._vertexBufferPosition * 4;
				int numVertices = num * 4;
				int startIndex = this._vertexBufferPosition * 6;
				int primitiveCount = num * 2;
				this._graphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, minVertexIndex, numVertices, startIndex, primitiveCount);
				this._vertexBufferPosition += num;
				offset += num;
				count -= num;
				this._drawCalls++;
			}
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x0058BAD4 File Offset: 0x00589CD4
		private unsafe void FillVertexBuffer(Texture2D texture, TileBatch.SpriteData[] sprites, int offset, int count, int vbSpriteOffset)
		{
			float num = 1f / (float)texture.Width;
			float num2 = 1f / (float)texture.Height;
			fixed (TileBatch.SpriteData* ptr = &sprites[offset])
			{
				TileBatch.SpriteData* ptr2 = ptr;
				fixed (VertexPositionColorTexture* ptr3 = &this._vertices[vbSpriteOffset * 4])
				{
					VertexPositionColorTexture* ptr4 = ptr3;
					TileBatch.SpriteData* ptr5 = ptr2;
					VertexPositionColorTexture* ptr6 = ptr4;
					for (int i = 0; i < count; i++)
					{
						float num3;
						float num4;
						if (ptr5->Rotation != 0f)
						{
							num3 = (float)Math.Cos((double)ptr5->Rotation);
							num4 = (float)Math.Sin((double)ptr5->Rotation);
						}
						else
						{
							num3 = 1f;
							num4 = 0f;
						}
						float num5 = ptr5->Origin.X / ptr5->Source.Z;
						float num6 = ptr5->Origin.Y / ptr5->Source.W;
						ptr6->Color = ptr5->Colors.TopLeftColor;
						ptr6[1].Color = ptr5->Colors.TopRightColor;
						ptr6[2].Color = ptr5->Colors.BottomRightColor;
						ptr6[3].Color = ptr5->Colors.BottomLeftColor;
						for (int j = 0; j < 4; j++)
						{
							float num7 = TileBatch.CORNER_OFFSET_X[j];
							float num8 = TileBatch.CORNER_OFFSET_Y[j];
							float num9 = (num7 - num5) * ptr5->Destination.Z;
							float num10 = (num8 - num6) * ptr5->Destination.W;
							float x = ptr5->Destination.X + num9 * num3 - num10 * num4;
							float y = ptr5->Destination.Y + num9 * num4 + num10 * num3;
							if ((ptr5->Effects & SpriteEffects.FlipVertically) != SpriteEffects.None)
							{
								num8 = 1f - num8;
							}
							if ((ptr5->Effects & SpriteEffects.FlipHorizontally) != SpriteEffects.None)
							{
								num7 = 1f - num7;
							}
							ptr6->Position.X = x;
							ptr6->Position.Y = y;
							ptr6->Position.Z = 0f;
							ptr6->TextureCoordinate.X = (ptr5->Source.X + num7 * ptr5->Source.Z) * num;
							ptr6->TextureCoordinate.Y = (ptr5->Source.Y + num8 * ptr5->Source.W) * num2;
							ptr6++;
						}
						ptr5++;
					}
				}
			}
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x0058BD64 File Offset: 0x00589F64
		private void FlushLayered()
		{
			Array.Sort<TileBatch.LayerBatch>(this._batches, 0, this._batchCount);
			int i = 0;
			this._vertexBufferPosition = 0;
			for (int j = 0; j < this._batchCount; j++)
			{
				TileBatch.LayerBatch layerBatch = this._batches[j];
				Texture2D value = this._passTextures[(int)layerBatch.Texture];
				this._graphicsDevice.Textures[0] = value;
				int num = layerBatch.Length;
				int num2 = j;
				int num3 = 0;
				TileBatch.DataSlice dataSlice = default(TileBatch.DataSlice);
				do
				{
					if (this._vertexBufferPosition == i)
					{
						i = 0;
						this._vertexBufferPosition = 0;
						while (i < num)
						{
							if (!this.FillVertexBuffer(this._batches[num2], ref dataSlice, ref num3, ref i))
							{
								break;
							}
							num2++;
							num3 = 0;
						}
						while (i < 2048 && num2 < this._batchCount)
						{
							layerBatch = this._batches[num2];
							if (i + layerBatch.Length > 2048)
							{
								break;
							}
							this.FillVertexBuffer(layerBatch, ref i);
							num2++;
						}
						this._vertexBuffer.SetData<VertexPositionColorTexture>(this._vertices, 0, i * 4, SetDataOptions.Discard);
					}
					int num4 = Math.Min(num, i - this._vertexBufferPosition);
					this._graphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, this._vertexBufferPosition * 4, 0, num4 * 4, 0, num4 * 2);
					this._vertexBufferPosition += num4;
					num -= num4;
					this._drawCalls++;
				}
				while (num > 0);
			}
			this._queuedSpriteCount = 0;
			this._batchDataCount = 0;
			this._batchCount = 0;
			this._batchLookup.Clear();
			Array.Clear(this._batchLookupCache, 0, this._batchLookupCache.Length);
			this._passTextureCount = 0;
			this._textureIdLookup.Clear();
			this._currentBatchKey = default(TileBatch.LayerBatchKey);
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x0058BF2C File Offset: 0x0058A12C
		private void FillVertexBuffer(TileBatch.LayerBatch batch, ref int vbCount)
		{
			TileBatch.DataSlice dataSlice = default(TileBatch.DataSlice);
			int num = 0;
			Invariant.Assert(this.FillVertexBuffer(batch, ref dataSlice, ref num, ref vbCount), "No vertices uploaded");
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x0058BF5C File Offset: 0x0058A15C
		private bool FillVertexBuffer(TileBatch.LayerBatch batch, ref TileBatch.DataSlice currentSlice, ref int batchOffset, ref int vbCount)
		{
			if (batchOffset == 0)
			{
				currentSlice = this._batchData[batch.Head];
			}
			Texture2D texture = this._passTextures[(int)batch.Texture];
			while (batchOffset < batch.Length)
			{
				if (currentSlice.Length == 0)
				{
					currentSlice = this._batchData[currentSlice.Next];
				}
				int num = Math.Min(Math.Min(batch.Length - batchOffset, currentSlice.Length), 2048 - vbCount);
				if (num == 0)
				{
					return false;
				}
				this.FillVertexBuffer(texture, this._spriteDataQueue, currentSlice.Start, num, vbCount);
				vbCount += num;
				batchOffset += num;
				currentSlice.Start += num;
				currentSlice.Length -= num;
			}
			return true;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x0058C027 File Offset: 0x0058A227
		// Note: this type is marked as 'beforefieldinit'.
		static TileBatch()
		{
			float[] array = new float[4];
			array[1] = 1f;
			array[2] = 1f;
			TileBatch.CORNER_OFFSET_X = array;
			TileBatch.CORNER_OFFSET_Y = new float[]
			{
				0f,
				0f,
				1f,
				1f
			};
		}

		// Token: 0x04005B5D RID: 23389
		private const int MinSliceLength = 2;

		// Token: 0x04005B5E RID: 23390
		private static readonly float[] CORNER_OFFSET_X;

		// Token: 0x04005B5F RID: 23391
		private static readonly float[] CORNER_OFFSET_Y;

		// Token: 0x04005B60 RID: 23392
		private GraphicsDevice _graphicsDevice;

		// Token: 0x04005B61 RID: 23393
		private TileBatch.SpriteData[] _spriteDataQueue = new TileBatch.SpriteData[2048];

		// Token: 0x04005B62 RID: 23394
		private Texture2D[] _spriteTextures = new Texture2D[2048];

		// Token: 0x04005B63 RID: 23395
		private int _queuedSpriteCount;

		// Token: 0x04005B64 RID: 23396
		private bool _layeredSortingEnabled;

		// Token: 0x04005B65 RID: 23397
		private TileBatch.DataSlice[] _batchData = new TileBatch.DataSlice[2048];

		// Token: 0x04005B66 RID: 23398
		private int _batchDataCount;

		// Token: 0x04005B67 RID: 23399
		private TileBatch.LayerBatch[] _batches = new TileBatch.LayerBatch[2048];

		// Token: 0x04005B68 RID: 23400
		private int _batchCount;

		// Token: 0x04005B69 RID: 23401
		private uint? _nextLayerStack;

		// Token: 0x04005B6A RID: 23402
		private int _currentBatchIndex;

		// Token: 0x04005B6B RID: 23403
		private TileBatch.LayerBatchKey _currentBatchKey;

		// Token: 0x04005B6C RID: 23404
		private Dictionary<TileBatch.LayerBatchKey, int> _batchLookup = new Dictionary<TileBatch.LayerBatchKey, int>();

		// Token: 0x04005B6D RID: 23405
		private readonly TileBatch.RecentLayerCacheEntry[] _batchLookupCache = new TileBatch.RecentLayerCacheEntry[2048];

		// Token: 0x04005B6E RID: 23406
		private Texture2D[] _passTextures = new Texture2D[512];

		// Token: 0x04005B6F RID: 23407
		private int _passTextureCount;

		// Token: 0x04005B70 RID: 23408
		private Dictionary<Texture2D, ushort> _textureIdLookup = new Dictionary<Texture2D, ushort>();

		// Token: 0x04005B71 RID: 23409
		private SpriteBatch _spriteBatch;

		// Token: 0x04005B72 RID: 23410
		private static Vector2 _vector2Zero;

		// Token: 0x04005B73 RID: 23411
		private static Rectangle? _nullRectangle;

		// Token: 0x04005B74 RID: 23412
		private DynamicVertexBuffer _vertexBuffer;

		// Token: 0x04005B75 RID: 23413
		private DynamicIndexBuffer _indexBuffer;

		// Token: 0x04005B76 RID: 23414
		private short[] _fallbackIndexData;

		// Token: 0x04005B77 RID: 23415
		private VertexPositionColorTexture[] _vertices = new VertexPositionColorTexture[8192];

		// Token: 0x04005B78 RID: 23416
		private int _vertexBufferPosition;

		// Token: 0x04005B79 RID: 23417
		private int _drawCalls;

		// Token: 0x02000454 RID: 1108
		private struct SpriteData
		{
			// Token: 0x04005B7A RID: 23418
			public Vector4 Source;

			// Token: 0x04005B7B RID: 23419
			public Vector4 Destination;

			// Token: 0x04005B7C RID: 23420
			public Vector2 Origin;

			// Token: 0x04005B7D RID: 23421
			public VertexColors Colors;

			// Token: 0x04005B7E RID: 23422
			public float Rotation;

			// Token: 0x04005B7F RID: 23423
			public SpriteEffects Effects;
		}

		// Token: 0x02000455 RID: 1109
		private struct DataSlice
		{
			// Token: 0x04005B80 RID: 23424
			public int Start;

			// Token: 0x04005B81 RID: 23425
			public int Length;

			// Token: 0x04005B82 RID: 23426
			public int Next;
		}

		// Token: 0x02000456 RID: 1110
		private struct LayerBatch : IComparable<TileBatch.LayerBatch>
		{
			// Token: 0x1700035F RID: 863
			// (get) Token: 0x06002A7D RID: 10877 RVA: 0x0058C07B File Offset: 0x0058A27B
			public ulong SortKey
			{
				get
				{
					return (ulong)this.LayerStack << 16 | (ulong)this.Texture;
				}
			}

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x06002A7E RID: 10878 RVA: 0x0058C08F File Offset: 0x0058A28F
			public bool CurrentSliceIsFull
			{
				get
				{
					return this.Length >= 2 && (this.Length & this.Length - 1) == 0;
				}
			}

			// Token: 0x06002A7F RID: 10879 RVA: 0x0058C0B0 File Offset: 0x0058A2B0
			public int CompareTo(TileBatch.LayerBatch other)
			{
				return this.SortKey.CompareTo(other.SortKey);
			}

			// Token: 0x04005B83 RID: 23427
			public uint LayerStack;

			// Token: 0x04005B84 RID: 23428
			public ushort Texture;

			// Token: 0x04005B85 RID: 23429
			public int Head;

			// Token: 0x04005B86 RID: 23430
			public int Tail;

			// Token: 0x04005B87 RID: 23431
			public int Length;

			// Token: 0x04005B88 RID: 23432
			public int NextSprite;
		}

		// Token: 0x02000457 RID: 1111
		private struct LayerBatchKey : IEquatable<TileBatch.LayerBatchKey>
		{
			// Token: 0x06002A80 RID: 10880 RVA: 0x0058C0D2 File Offset: 0x0058A2D2
			public bool Equals(TileBatch.LayerBatchKey other)
			{
				return this.LayerStack == other.LayerStack;
			}

			// Token: 0x06002A81 RID: 10881 RVA: 0x0058C0E2 File Offset: 0x0058A2E2
			public override int GetHashCode()
			{
				return (int)(this.LayerStack ^ (uint)this.Texture.GetHashCode());
			}

			// Token: 0x04005B89 RID: 23433
			public uint LayerStack;

			// Token: 0x04005B8A RID: 23434
			public Texture2D Texture;
		}

		// Token: 0x02000458 RID: 1112
		private struct RecentLayerCacheEntry
		{
			// Token: 0x06002A82 RID: 10882 RVA: 0x0058C0F6 File Offset: 0x0058A2F6
			public RecentLayerCacheEntry(Texture texture, int batchIndex)
			{
				this.Texture = texture;
				this.BatchIndex = batchIndex;
			}

			// Token: 0x04005B8B RID: 23435
			public readonly Texture Texture;

			// Token: 0x04005B8C RID: 23436
			public readonly int BatchIndex;
		}
	}
}
