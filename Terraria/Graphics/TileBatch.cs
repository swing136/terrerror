using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Testing;

namespace Terraria.Graphics
{
	// Token: 0x02000466 RID: 1126
	public class TileBatch
	{
		// Token: 0x06002BD6 RID: 11222 RVA: 0x00597688 File Offset: 0x00595888
		public TileBatch(GraphicsDevice graphicsDevice)
		{
			this._graphicsDevice = graphicsDevice;
			this._spriteBatch = new SpriteBatch(graphicsDevice);
			this.Allocate();
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x0059773C File Offset: 0x0059593C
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

		// Token: 0x06002BD8 RID: 11224 RVA: 0x00597890 File Offset: 0x00595A90
		private void FlushRenderState()
		{
			this.Allocate();
			this._graphicsDevice.SetVertexBuffer(this._vertexBuffer);
			this._graphicsDevice.Indices = this._indexBuffer;
			this._graphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
			this._drawCalls = 0;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x005978E2 File Offset: 0x00595AE2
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

		// Token: 0x06002BDA RID: 11226 RVA: 0x0059790A File Offset: 0x00595B0A
		public void Begin(RasterizerState rasterizer, Matrix transformation)
		{
			this._spriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, rasterizer, null, transformation);
			this._spriteBatch.End();
			if (this._queuedSpriteCount > 0)
			{
				throw new InvalidOperationException("Sprites have already been added before calling Begin");
			}
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0059793D File Offset: 0x00595B3D
		public void Begin()
		{
			this.Begin(RasterizerState.CullCounterClockwise, Matrix.Identity);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0059794F File Offset: 0x00595B4F
		public int Restart()
		{
			return this.End();
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x00597957 File Offset: 0x00595B57
		public void SetLayer(uint layer, byte stack = 0)
		{
			if (layer >= 16777216U)
			{
				throw new ArgumentOutOfRangeException("Max Layer Exceeded");
			}
			this.SetLayerStack(layer << 8 | (uint)stack);
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x00597977 File Offset: 0x00595B77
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

		// Token: 0x06002BDF RID: 11231 RVA: 0x005979A8 File Offset: 0x00595BA8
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

		// Token: 0x06002BE0 RID: 11232 RVA: 0x00597A80 File Offset: 0x00595C80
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

		// Token: 0x06002BE1 RID: 11233 RVA: 0x00597B60 File Offset: 0x00595D60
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

		// Token: 0x06002BE2 RID: 11234 RVA: 0x00597BF8 File Offset: 0x00595DF8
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

		// Token: 0x06002BE3 RID: 11235 RVA: 0x00597C94 File Offset: 0x00595E94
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

		// Token: 0x06002BE4 RID: 11236 RVA: 0x00597D2C File Offset: 0x00595F2C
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

		// Token: 0x06002BE5 RID: 11237 RVA: 0x00597DBC File Offset: 0x00595FBC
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

		// Token: 0x06002BE6 RID: 11238 RVA: 0x00597E94 File Offset: 0x00596094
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

		// Token: 0x06002BE7 RID: 11239 RVA: 0x00597F70 File Offset: 0x00596170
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

		// Token: 0x06002BE8 RID: 11240 RVA: 0x00597FE4 File Offset: 0x005961E4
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

		// Token: 0x06002BE9 RID: 11241 RVA: 0x005980EC File Offset: 0x005962EC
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

		// Token: 0x06002BEA RID: 11242 RVA: 0x0059815C File Offset: 0x0059635C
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

		// Token: 0x06002BEB RID: 11243 RVA: 0x00598200 File Offset: 0x00596400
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

		// Token: 0x06002BEC RID: 11244 RVA: 0x005982E0 File Offset: 0x005964E0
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

		// Token: 0x06002BED RID: 11245 RVA: 0x00598411 File Offset: 0x00596611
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

		// Token: 0x06002BEE RID: 11246 RVA: 0x00598448 File Offset: 0x00596648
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

		// Token: 0x06002BEF RID: 11247 RVA: 0x005984C4 File Offset: 0x005966C4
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

		// Token: 0x06002BF0 RID: 11248 RVA: 0x005985C4 File Offset: 0x005967C4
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

		// Token: 0x06002BF1 RID: 11249 RVA: 0x00598854 File Offset: 0x00596A54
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

		// Token: 0x06002BF2 RID: 11250 RVA: 0x00598A1C File Offset: 0x00596C1C
		private void FillVertexBuffer(TileBatch.LayerBatch batch, ref int vbCount)
		{
			TileBatch.DataSlice dataSlice = default(TileBatch.DataSlice);
			int num = 0;
			Invariant.Assert(this.FillVertexBuffer(batch, ref dataSlice, ref num, ref vbCount), "No vertices uploaded");
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x00598A4C File Offset: 0x00596C4C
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

		// Token: 0x06002BF4 RID: 11252 RVA: 0x00598B17 File Offset: 0x00596D17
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

		// Token: 0x04005C62 RID: 23650
		private const int MinSliceLength = 2;

		// Token: 0x04005C63 RID: 23651
		private static readonly float[] CORNER_OFFSET_X;

		// Token: 0x04005C64 RID: 23652
		private static readonly float[] CORNER_OFFSET_Y;

		// Token: 0x04005C65 RID: 23653
		private GraphicsDevice _graphicsDevice;

		// Token: 0x04005C66 RID: 23654
		private TileBatch.SpriteData[] _spriteDataQueue = new TileBatch.SpriteData[2048];

		// Token: 0x04005C67 RID: 23655
		private Texture2D[] _spriteTextures = new Texture2D[2048];

		// Token: 0x04005C68 RID: 23656
		private int _queuedSpriteCount;

		// Token: 0x04005C69 RID: 23657
		private bool _layeredSortingEnabled;

		// Token: 0x04005C6A RID: 23658
		private TileBatch.DataSlice[] _batchData = new TileBatch.DataSlice[2048];

		// Token: 0x04005C6B RID: 23659
		private int _batchDataCount;

		// Token: 0x04005C6C RID: 23660
		private TileBatch.LayerBatch[] _batches = new TileBatch.LayerBatch[2048];

		// Token: 0x04005C6D RID: 23661
		private int _batchCount;

		// Token: 0x04005C6E RID: 23662
		private uint? _nextLayerStack;

		// Token: 0x04005C6F RID: 23663
		private int _currentBatchIndex;

		// Token: 0x04005C70 RID: 23664
		private TileBatch.LayerBatchKey _currentBatchKey;

		// Token: 0x04005C71 RID: 23665
		private Dictionary<TileBatch.LayerBatchKey, int> _batchLookup = new Dictionary<TileBatch.LayerBatchKey, int>();

		// Token: 0x04005C72 RID: 23666
		private readonly TileBatch.RecentLayerCacheEntry[] _batchLookupCache = new TileBatch.RecentLayerCacheEntry[2048];

		// Token: 0x04005C73 RID: 23667
		private Texture2D[] _passTextures = new Texture2D[512];

		// Token: 0x04005C74 RID: 23668
		private int _passTextureCount;

		// Token: 0x04005C75 RID: 23669
		private Dictionary<Texture2D, ushort> _textureIdLookup = new Dictionary<Texture2D, ushort>();

		// Token: 0x04005C76 RID: 23670
		private SpriteBatch _spriteBatch;

		// Token: 0x04005C77 RID: 23671
		private static Vector2 _vector2Zero;

		// Token: 0x04005C78 RID: 23672
		private static Rectangle? _nullRectangle;

		// Token: 0x04005C79 RID: 23673
		private DynamicVertexBuffer _vertexBuffer;

		// Token: 0x04005C7A RID: 23674
		private DynamicIndexBuffer _indexBuffer;

		// Token: 0x04005C7B RID: 23675
		private short[] _fallbackIndexData;

		// Token: 0x04005C7C RID: 23676
		private VertexPositionColorTexture[] _vertices = new VertexPositionColorTexture[8192];

		// Token: 0x04005C7D RID: 23677
		private int _vertexBufferPosition;

		// Token: 0x04005C7E RID: 23678
		private int _drawCalls;

		// Token: 0x02000467 RID: 1127
		private struct SpriteData
		{
			// Token: 0x04005C7F RID: 23679
			public Vector4 Source;

			// Token: 0x04005C80 RID: 23680
			public Vector4 Destination;

			// Token: 0x04005C81 RID: 23681
			public Vector2 Origin;

			// Token: 0x04005C82 RID: 23682
			public VertexColors Colors;

			// Token: 0x04005C83 RID: 23683
			public float Rotation;

			// Token: 0x04005C84 RID: 23684
			public SpriteEffects Effects;
		}

		// Token: 0x02000468 RID: 1128
		private struct DataSlice
		{
			// Token: 0x04005C85 RID: 23685
			public int Start;

			// Token: 0x04005C86 RID: 23686
			public int Length;

			// Token: 0x04005C87 RID: 23687
			public int Next;
		}

		// Token: 0x02000469 RID: 1129
		private struct LayerBatch : IComparable<TileBatch.LayerBatch>
		{
			// Token: 0x170003BE RID: 958
			// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x00598B6B File Offset: 0x00596D6B
			public ulong SortKey
			{
				get
				{
					return (ulong)this.LayerStack << 16 | (ulong)this.Texture;
				}
			}

			// Token: 0x170003BF RID: 959
			// (get) Token: 0x06002BF8 RID: 11256 RVA: 0x00598B7F File Offset: 0x00596D7F
			public bool CurrentSliceIsFull
			{
				get
				{
					return this.Length >= 2 && (this.Length & this.Length - 1) == 0;
				}
			}

			// Token: 0x06002BF9 RID: 11257 RVA: 0x00598BA0 File Offset: 0x00596DA0
			public int CompareTo(TileBatch.LayerBatch other)
			{
				return this.SortKey.CompareTo(other.SortKey);
			}

			// Token: 0x04005C88 RID: 23688
			public uint LayerStack;

			// Token: 0x04005C89 RID: 23689
			public ushort Texture;

			// Token: 0x04005C8A RID: 23690
			public int Head;

			// Token: 0x04005C8B RID: 23691
			public int Tail;

			// Token: 0x04005C8C RID: 23692
			public int Length;

			// Token: 0x04005C8D RID: 23693
			public int NextSprite;
		}

		// Token: 0x0200046A RID: 1130
		private struct LayerBatchKey : IEquatable<TileBatch.LayerBatchKey>
		{
			// Token: 0x06002BFA RID: 11258 RVA: 0x00598BC2 File Offset: 0x00596DC2
			public bool Equals(TileBatch.LayerBatchKey other)
			{
				return this.LayerStack == other.LayerStack;
			}

			// Token: 0x06002BFB RID: 11259 RVA: 0x00598BD2 File Offset: 0x00596DD2
			public override int GetHashCode()
			{
				return (int)(this.LayerStack ^ (uint)this.Texture.GetHashCode());
			}

			// Token: 0x04005C8E RID: 23694
			public uint LayerStack;

			// Token: 0x04005C8F RID: 23695
			public Texture2D Texture;
		}

		// Token: 0x0200046B RID: 1131
		private struct RecentLayerCacheEntry
		{
			// Token: 0x06002BFC RID: 11260 RVA: 0x00598BE6 File Offset: 0x00596DE6
			public RecentLayerCacheEntry(Texture texture, int batchIndex)
			{
				this.Texture = texture;
				this.BatchIndex = batchIndex;
			}

			// Token: 0x04005C90 RID: 23696
			public readonly Texture Texture;

			// Token: 0x04005C91 RID: 23697
			public readonly int BatchIndex;
		}
	}
}
