using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000111 RID: 273
	internal class CurveReader : ContentTypeReader<Curve>
	{
		// Token: 0x0600172F RID: 5935 RVA: 0x00039B98 File Offset: 0x00037D98
		protected internal override Curve Read(ContentReader input, Curve existingInstance)
		{
			Curve curve = existingInstance;
			if (curve == null)
			{
				curve = new Curve();
			}
			curve.PreLoop = (CurveLoopType)input.ReadInt32();
			curve.PostLoop = (CurveLoopType)input.ReadInt32();
			int num = input.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				float position = input.ReadSingle();
				float value = input.ReadSingle();
				float tangentIn = input.ReadSingle();
				float tangentOut = input.ReadSingle();
				CurveContinuity continuity = (CurveContinuity)input.ReadInt32();
				curve.Keys.Add(new CurveKey(position, value, tangentIn, tangentOut, continuity));
			}
			return curve;
		}
	}
}
