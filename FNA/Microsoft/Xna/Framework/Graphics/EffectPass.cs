using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000088 RID: 136
	public sealed class EffectPass
	{
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00029510 File Offset: 0x00027710
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x00029518 File Offset: 0x00027718
		public string Name { get; private set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x00029521 File Offset: 0x00027721
		// (set) Token: 0x060011A7 RID: 4519 RVA: 0x00029529 File Offset: 0x00027729
		public EffectAnnotationCollection Annotations { get; private set; }

		// Token: 0x060011A8 RID: 4520 RVA: 0x00029532 File Offset: 0x00027732
		internal EffectPass(string name, EffectAnnotationCollection annotations, Effect parent, IntPtr technique, uint passIndex)
		{
			this.Name = name;
			this.Annotations = annotations;
			this.parentEffect = parent;
			this.parentTechnique = technique;
			this.pass = passIndex;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00029560 File Offset: 0x00027760
		public void Apply()
		{
			if (this.parentTechnique != this.parentEffect.CurrentTechnique.TechniquePointer)
			{
				throw new InvalidOperationException("Applied a pass not in the current technique!");
			}
			this.parentEffect.OnApply();
			this.parentEffect.INTERNAL_applyEffect(this.pass);
		}

		// Token: 0x0400080E RID: 2062
		private Effect parentEffect;

		// Token: 0x0400080F RID: 2063
		private IntPtr parentTechnique;

		// Token: 0x04000810 RID: 2064
		private uint pass;
	}
}
