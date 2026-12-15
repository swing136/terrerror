using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000121 RID: 289
	internal class MatrixReader : ContentTypeReader<Matrix>
	{
		// Token: 0x06001754 RID: 5972 RVA: 0x0003A398 File Offset: 0x00038598
		protected internal override Matrix Read(ContentReader input, Matrix existingInstance)
		{
			return new Matrix(input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle(), input.ReadSingle());
		}
	}
}
