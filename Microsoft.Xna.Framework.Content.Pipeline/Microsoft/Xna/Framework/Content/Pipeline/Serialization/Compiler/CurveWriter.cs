using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200013E RID: 318
	[ContentTypeWriter]
	internal class CurveWriter : BuiltinTypeWriter<Curve>
	{
		// Token: 0x06000796 RID: 1942 RVA: 0x00026A50 File Offset: 0x00025E50
		protected internal override void Write(ContentWriter output, Curve value)
		{
			output.Write((int)value.PreLoop);
			output.Write((int)value.PostLoop);
			output.Write(value.Keys.Count);
			foreach (CurveKey curveKey in value.Keys)
			{
				output.Write(curveKey.Position);
				output.Write(curveKey.Value);
				output.Write(curveKey.TangentIn);
				output.Write(curveKey.TangentOut);
				output.Write((int)curveKey.Continuity);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00026B08 File Offset: 0x00025F08
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}
	}
}
