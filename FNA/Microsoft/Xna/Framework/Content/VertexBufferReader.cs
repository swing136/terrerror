using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200013C RID: 316
	internal class VertexBufferReader : ContentTypeReader<VertexBuffer>
	{
		// Token: 0x06001793 RID: 6035 RVA: 0x0003B528 File Offset: 0x00039728
		protected internal override VertexBuffer Read(ContentReader input, VertexBuffer existingInstance)
		{
			VertexDeclaration vertexDeclaration = input.ReadRawObject<VertexDeclaration>();
			int num = (int)input.ReadUInt32();
			byte[] data = input.ReadBytes(num * vertexDeclaration.VertexStride);
			VertexBuffer vertexBuffer = new VertexBuffer(input.ContentManager.GetGraphicsDevice(), vertexDeclaration, num, BufferUsage.None);
			vertexBuffer.SetData<byte>(data);
			return vertexBuffer;
		}
	}
}
