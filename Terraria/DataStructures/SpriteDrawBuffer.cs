using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD8 RID: 2776
	public class SpriteDrawBuffer
	{
		// Token: 0x06005017 RID: 20503 RVA: 0x006D7870 File Offset: 0x006D5A70
		public SpriteDrawBuffer(GraphicsDevice graphicsDevice, int bufferSize = 2048)
		{
			this.graphicsDevice = graphicsDevice;
			this.bufferSize = bufferSize;
			this.ResizeArrays(bufferSize);
			this.spriteBatch = new SpriteBatch(graphicsDevice);
		}

		// Token: 0x06005018 RID: 20504 RVA: 0x006D78A0 File Offset: 0x006D5AA0
		public void ResizeArrays(int count)
		{
			Array.Resize<VertexPositionColorTexture>(ref this.vertices, count * 4);
			Array.Resize<Texture>(ref this.textures, count);
		}

		// Token: 0x06005019 RID: 20505 RVA: 0x006D78BC File Offset: 0x006D5ABC
		public void ApplyDefaultSpriteEffect(RasterizerState rasterizer, Matrix transformation)
		{
			this.spriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, rasterizer, null, transformation);
			this.spriteBatch.End();
		}

		// Token: 0x0600501A RID: 20506 RVA: 0x006D78DB File Offset: 0x006D5ADB
		public void ApplyDefaultSpriteEffect()
		{
			this.spriteBatch.Begin();
			this.spriteBatch.End();
		}

		// Token: 0x0600501B RID: 20507 RVA: 0x006D78F4 File Offset: 0x006D5AF4
		private void CheckBuffers()
		{
			if (this.vertexBuffer == null || this.vertexBuffer.IsDisposed)
			{
				if (this.vertexBuffer != null)
				{
					this.vertexBuffer.Dispose();
				}
				this.vertexBuffer = new DynamicVertexBuffer(this.graphicsDevice, typeof(VertexPositionColorTexture), this.bufferSize * 4, BufferUsage.WriteOnly);
			}
			if (this.indexBuffer == null || this.indexBuffer.IsDisposed)
			{
				if (this.indexBuffer != null)
				{
					this.indexBuffer.Dispose();
				}
				this.indexBuffer = new IndexBuffer(this.graphicsDevice, typeof(ushort), this.bufferSize * 6, BufferUsage.WriteOnly);
				this.indexBuffer.SetData<ushort>(SpriteDrawBuffer.GenIndexBuffer(this.bufferSize));
			}
		}

		// Token: 0x0600501C RID: 20508 RVA: 0x006D79B0 File Offset: 0x006D5BB0
		private static ushort[] GenIndexBuffer(int maxSprites)
		{
			ushort[] array = new ushort[maxSprites * 6];
			int i = 0;
			ushort num = 0;
			while (i < maxSprites)
			{
				array[i++] = num;
				array[i++] = num + 1;
				array[i++] = num + 2;
				array[i++] = num + 3;
				array[i++] = num + 2;
				array[i++] = num + 1;
				num += 4;
			}
			return array;
		}

		// Token: 0x0600501D RID: 20509 RVA: 0x006D7A18 File Offset: 0x006D5C18
		private void Bind()
		{
			if (this.preBindVertexBuffers != null)
			{
				return;
			}
			this.preBindVertexBuffers = this.graphicsDevice.GetVertexBuffers();
			this.preBindIndexBuffer = this.graphicsDevice.Indices;
			this.graphicsDevice.SetVertexBuffer(this.vertexBuffer);
			this.graphicsDevice.Indices = this.indexBuffer;
		}

		// Token: 0x0600501E RID: 20510 RVA: 0x006D7A72 File Offset: 0x006D5C72
		public void Unbind()
		{
			if (this.preBindVertexBuffers == null)
			{
				return;
			}
			this.graphicsDevice.SetVertexBuffers(this.preBindVertexBuffers);
			this.graphicsDevice.Indices = this.preBindIndexBuffer;
			this.preBindVertexBuffers = null;
			this.preBindIndexBuffer = null;
		}

		// Token: 0x0600501F RID: 20511 RVA: 0x006D7AB0 File Offset: 0x006D5CB0
		public int DrawRange(int index, int count)
		{
			this.vertexCount = 0;
			this.CheckBuffers();
			this.Bind();
			this.graphicsDevice.Textures[0] = this.textures[index];
			int num = 0;
			while (count > 0)
			{
				if (this.uploadedSpriteIndex < 0 || index < this.uploadedSpriteIndex || index + count > this.uploadedSpriteIndex + this.bufferSize)
				{
					this.vertexBuffer.SetData<VertexPositionColorTexture>(this.vertices, index * 4, Math.Min(this.vertices.Length - index * 4, this.bufferSize * 4), SetDataOptions.Discard);
					this.uploadedSpriteIndex = index;
				}
				int num2 = Math.Min(count, this.bufferSize);
				int num3 = index - this.uploadedSpriteIndex;
				this.graphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, num3 * 4, 0, num2 * 4, 0, num2 * 2);
				count -= num2;
				index += num2;
				num++;
			}
			return num;
		}

		// Token: 0x06005020 RID: 20512 RVA: 0x006D7B8C File Offset: 0x006D5D8C
		public void DrawSingle(int index)
		{
			this.DrawRange(index, 1);
		}

		// Token: 0x06005021 RID: 20513 RVA: 0x006D7B98 File Offset: 0x006D5D98
		public int DrawAll()
		{
			if (this.vertexCount == 0)
			{
				return 0;
			}
			int num = this.vertexCount / 4;
			Texture texture = this.textures[0];
			int num2 = 0;
			int num3 = 0;
			for (int i = 1; i < num; i++)
			{
				Texture texture2 = this.textures[i];
				if (texture2 != texture)
				{
					num3 += this.DrawRange(num2, i - num2);
					num2 = i;
					texture = texture2;
				}
			}
			num3 += this.DrawRange(num2, num - num2);
			this.Unbind();
			return num3;
		}

		// Token: 0x06005022 RID: 20514 RVA: 0x006D7C10 File Offset: 0x006D5E10
		public void Draw(Texture2D texture, Vector2 position, VertexColors colors)
		{
			this.Draw(texture, position, null, colors, 0f, Vector2.Zero, 1f, SpriteEffects.None);
		}

		// Token: 0x06005023 RID: 20515 RVA: 0x006D7C40 File Offset: 0x006D5E40
		public void Draw(Texture2D texture, Rectangle destination, VertexColors colors)
		{
			this.Draw(texture, destination, null, colors);
		}

		// Token: 0x06005024 RID: 20516 RVA: 0x006D7C5F File Offset: 0x006D5E5F
		public void Draw(Texture2D texture, Rectangle destination, Rectangle? sourceRectangle, VertexColors colors)
		{
			this.Draw(texture, destination, sourceRectangle, colors, 0f, Vector2.Zero, SpriteEffects.None);
		}

		// Token: 0x06005025 RID: 20517 RVA: 0x006D7C78 File Offset: 0x006D5E78
		public void Draw(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, VertexColors color, float rotation, Vector2 origin, float scale, SpriteEffects effects)
		{
			this.Draw(texture, position, sourceRectangle, color, rotation, origin, new Vector2(scale, scale), effects);
		}

		// Token: 0x06005026 RID: 20518 RVA: 0x006D7CA0 File Offset: 0x006D5EA0
		public void Draw(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, VertexColors colors, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects)
		{
			float z;
			float w;
			if (sourceRectangle != null)
			{
				z = (float)sourceRectangle.Value.Width * scale.X;
				w = (float)sourceRectangle.Value.Height * scale.Y;
			}
			else
			{
				z = (float)texture.Width * scale.X;
				w = (float)texture.Height * scale.Y;
			}
			this.Draw(texture, new Vector4(position.X, position.Y, z, w), sourceRectangle, colors, rotation, origin, effects, 0f);
		}

		// Token: 0x06005027 RID: 20519 RVA: 0x006D7D2C File Offset: 0x006D5F2C
		public void Draw(Texture2D texture, Rectangle destination, Rectangle? sourceRectangle, VertexColors colors, float rotation, Vector2 origin, SpriteEffects effects)
		{
			this.Draw(texture, new Vector4((float)destination.X, (float)destination.Y, (float)destination.Width, (float)destination.Height), sourceRectangle, colors, rotation, origin, effects, 0f);
		}

		// Token: 0x06005028 RID: 20520 RVA: 0x006D7D70 File Offset: 0x006D5F70
		public void Draw(Texture2D texture, Vector4 destination, VertexColors colors, float rotation = 0f, Vector2 origin = default(Vector2), SpriteEffects effects = SpriteEffects.None)
		{
			this.Draw(texture, destination, null, colors, rotation, origin, effects, 0f);
		}

		// Token: 0x06005029 RID: 20521 RVA: 0x006D7D9C File Offset: 0x006D5F9C
		public void Draw(Texture2D texture, Vector4 destinationRectangle, Rectangle? sourceRectangle, VertexColors colors, float rotation = 0f, Vector2 origin = default(Vector2), SpriteEffects effect = SpriteEffects.None, float depth = 0f)
		{
			Vector4 vector;
			if (sourceRectangle != null)
			{
				vector.X = (float)sourceRectangle.Value.X;
				vector.Y = (float)sourceRectangle.Value.Y;
				vector.Z = (float)sourceRectangle.Value.Width;
				vector.W = (float)sourceRectangle.Value.Height;
			}
			else
			{
				vector.X = 0f;
				vector.Y = 0f;
				vector.Z = (float)texture.Width;
				vector.W = (float)texture.Height;
			}
			Vector2 vector2;
			vector2.X = vector.X / (float)texture.Width;
			vector2.Y = vector.Y / (float)texture.Height;
			Vector2 vector3;
			vector3.X = (vector.X + vector.Z) / (float)texture.Width;
			vector3.Y = (vector.Y + vector.W) / (float)texture.Height;
			if ((effect & SpriteEffects.FlipVertically) != SpriteEffects.None)
			{
				float y = vector3.Y;
				vector3.Y = vector2.Y;
				vector2.Y = y;
			}
			if ((effect & SpriteEffects.FlipHorizontally) != SpriteEffects.None)
			{
				float x = vector3.X;
				vector3.X = vector2.X;
				vector2.X = x;
			}
			this.QueueSprite(destinationRectangle, -origin, colors, vector, vector2, vector3, texture, depth, rotation);
		}

		// Token: 0x0600502A RID: 20522 RVA: 0x006D7EF8 File Offset: 0x006D60F8
		private void QueueSprite(Vector4 destinationRect, Vector2 origin, VertexColors colors, Vector4 sourceRectangle, Vector2 texCoordTL, Vector2 texCoordBR, Texture2D texture, float depth, float rotation)
		{
			this.uploadedSpriteIndex = -1;
			float num = origin.X / sourceRectangle.Z;
			float num2 = origin.Y / sourceRectangle.W;
			float x = destinationRect.X;
			float y = destinationRect.Y;
			float z = destinationRect.Z;
			float w = destinationRect.W;
			float num3 = num * z;
			float num4 = num2 * w;
			float num5;
			float num6;
			if (rotation != 0f)
			{
				num5 = (float)Math.Cos((double)rotation);
				num6 = (float)Math.Sin((double)rotation);
			}
			else
			{
				num5 = 1f;
				num6 = 0f;
			}
			int num7 = this.vertexCount / 4;
			if (num7 >= this.textures.Length)
			{
				this.ResizeArrays(this.textures.Length * 2);
			}
			this.textures[num7] = texture;
			this.PushVertex(new Vector3(x + num3 * num5 - num4 * num6, y + num3 * num6 + num4 * num5, depth), colors.TopLeftColor, texCoordTL);
			this.PushVertex(new Vector3(x + (num3 + z) * num5 - num4 * num6, y + (num3 + z) * num6 + num4 * num5, depth), colors.TopRightColor, new Vector2(texCoordBR.X, texCoordTL.Y));
			this.PushVertex(new Vector3(x + num3 * num5 - (num4 + w) * num6, y + num3 * num6 + (num4 + w) * num5, depth), colors.BottomLeftColor, new Vector2(texCoordTL.X, texCoordBR.Y));
			this.PushVertex(new Vector3(x + (num3 + z) * num5 - (num4 + w) * num6, y + (num3 + z) * num6 + (num4 + w) * num5, depth), colors.BottomRightColor, texCoordBR);
		}

		// Token: 0x0600502B RID: 20523 RVA: 0x006D80A4 File Offset: 0x006D62A4
		private void PushVertex(Vector3 pos, Color color, Vector2 texCoord)
		{
			VertexPositionColorTexture[] array = this.vertices;
			int num = this.vertexCount;
			this.vertexCount = num + 1;
			SpriteDrawBuffer.SetVertex(ref array[num], pos, color, texCoord);
		}

		// Token: 0x0600502C RID: 20524 RVA: 0x006D80D5 File Offset: 0x006D62D5
		private static void SetVertex(ref VertexPositionColorTexture vertex, Vector3 pos, Color color, Vector2 texCoord)
		{
			vertex.Position = pos;
			vertex.Color = color;
			vertex.TextureCoordinate = texCoord;
		}

		// Token: 0x04007760 RID: 30560
		private readonly GraphicsDevice graphicsDevice;

		// Token: 0x04007761 RID: 30561
		private readonly SpriteBatch spriteBatch;

		// Token: 0x04007762 RID: 30562
		private readonly int bufferSize;

		// Token: 0x04007763 RID: 30563
		private DynamicVertexBuffer vertexBuffer;

		// Token: 0x04007764 RID: 30564
		private IndexBuffer indexBuffer;

		// Token: 0x04007765 RID: 30565
		private int vertexCount;

		// Token: 0x04007766 RID: 30566
		private VertexPositionColorTexture[] vertices;

		// Token: 0x04007767 RID: 30567
		private Texture[] textures;

		// Token: 0x04007768 RID: 30568
		private int uploadedSpriteIndex = -1;

		// Token: 0x04007769 RID: 30569
		private VertexBufferBinding[] preBindVertexBuffers;

		// Token: 0x0400776A RID: 30570
		private IndexBuffer preBindIndexBuffer;
	}
}
