using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200011C RID: 284
	internal class IndexBufferReader : ContentTypeReader<IndexBuffer>
	{
		// Token: 0x06001748 RID: 5960 RVA: 0x0003A24C File Offset: 0x0003844C
		protected internal override IndexBuffer Read(ContentReader input, IndexBuffer existingInstance)
		{
			IndexBuffer indexBuffer = existingInstance;
			bool flag = input.ReadBoolean();
			int num = input.ReadInt32();
			byte[] data = input.ReadBytes(num);
			if (indexBuffer == null)
			{
				if (flag)
				{
					indexBuffer = new IndexBuffer(input.ContentManager.GetGraphicsDevice(), IndexElementSize.SixteenBits, num / 2, BufferUsage.None);
				}
				else
				{
					indexBuffer = new IndexBuffer(input.ContentManager.GetGraphicsDevice(), IndexElementSize.ThirtyTwoBits, num / 4, BufferUsage.None);
				}
			}
			indexBuffer.SetData<byte>(data);
			return indexBuffer;
		}
	}
}
