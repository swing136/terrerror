using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200013D RID: 317
	internal class VertexDeclarationReader : ContentTypeReader<VertexDeclaration>
	{
		// Token: 0x06001795 RID: 6037 RVA: 0x0003B574 File Offset: 0x00039774
		protected internal override VertexDeclaration Read(ContentReader reader, VertexDeclaration existingInstance)
		{
			int vertexStride = reader.ReadInt32();
			int num = reader.ReadInt32();
			VertexElement[] array = new VertexElement[num];
			for (int i = 0; i < num; i++)
			{
				int offset = reader.ReadInt32();
				VertexElementFormat elementFormat = (VertexElementFormat)reader.ReadInt32();
				VertexElementUsage elementUsage = (VertexElementUsage)reader.ReadInt32();
				int usageIndex = reader.ReadInt32();
				array[i] = new VertexElement(offset, elementFormat, elementUsage, usageIndex);
			}
			return new VertexDeclaration(vertexStride, array);
		}
	}
}
