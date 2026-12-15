using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200008A RID: 138
	public sealed class EffectTechnique
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x00029700 File Offset: 0x00027900
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x00029708 File Offset: 0x00027908
		public string Name { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x00029711 File Offset: 0x00027911
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x00029719 File Offset: 0x00027919
		public EffectPassCollection Passes { get; private set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x00029722 File Offset: 0x00027922
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x0002972A File Offset: 0x0002792A
		public EffectAnnotationCollection Annotations { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x00029733 File Offset: 0x00027933
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0002973B File Offset: 0x0002793B
		internal IntPtr TechniquePointer { get; private set; }

		// Token: 0x060011BB RID: 4539 RVA: 0x00029744 File Offset: 0x00027944
		internal EffectTechnique(string name, IntPtr pointer, EffectPassCollection passes, EffectAnnotationCollection annotations)
		{
			this.Name = name;
			this.Passes = passes;
			this.Annotations = annotations;
			this.TechniquePointer = pointer;
		}
	}
}
