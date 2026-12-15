using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200015D RID: 349
	[ContentTypeWriter]
	internal class VertexDeclarationWriter : BuiltinTypeWriter<VertexDeclarationContent>
	{
		// Token: 0x060007F1 RID: 2033 RVA: 0x00027A04 File Offset: 0x00026E04
		protected internal override void Write(ContentWriter output, VertexDeclarationContent value)
		{
			int count = value.VertexElements.Count;
			if (count == 0)
			{
				throw new InvalidContentException(Resources.ZeroSizeVertexDeclaration);
			}
			int num = value.VertexStride ?? VertexElementValidator.GetVertexStride(value.VertexElements);
			ProfileCapabilities instance = ProfileCapabilities.GetInstance(output.TargetProfile);
			VertexElementValidator.Validate(num, value.VertexElements, instance);
			output.Write(num);
			output.Write(count);
			foreach (VertexElement vertexElement in value.VertexElements)
			{
				output.Write(vertexElement.Offset);
				output.Write((int)vertexElement.VertexElementFormat);
				output.Write((int)vertexElement.VertexElementUsage);
				output.Write(vertexElement.UsageIndex);
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00027AF4 File Offset: 0x00026EF4
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(VertexDeclaration), targetPlatform);
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00027B14 File Offset: 0x00026F14
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(VertexDeclaration).Assembly;
			}
		}
	}
}
