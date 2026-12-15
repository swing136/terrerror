using System;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000DA RID: 218
	public class EffectMaterialContent : MaterialContent
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001AB14 File Offset: 0x00019F14
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0001AB2C File Offset: 0x00019F2C
		[ContentSerializerIgnore]
		public ExternalReference<EffectContent> Effect
		{
			get
			{
				return base.GetReferenceTypeProperty<ExternalReference<EffectContent>>("Effect");
			}
			set
			{
				base.SetProperty<ExternalReference<EffectContent>>("Effect", value);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0001AB48 File Offset: 0x00019F48
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001AB60 File Offset: 0x00019F60
		[ContentSerializerIgnore]
		public ExternalReference<CompiledEffectContent> CompiledEffect
		{
			get
			{
				return base.GetReferenceTypeProperty<ExternalReference<CompiledEffectContent>>("CompiledEffect");
			}
			set
			{
				base.SetProperty<ExternalReference<CompiledEffectContent>>("CompiledEffect", value);
			}
		}

		// Token: 0x040002AE RID: 686
		public const string EffectKey = "Effect";

		// Token: 0x040002AF RID: 687
		public const string CompiledEffectKey = "CompiledEffect";
	}
}
