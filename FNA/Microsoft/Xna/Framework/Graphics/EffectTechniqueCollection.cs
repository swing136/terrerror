using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200008B RID: 139
	public sealed class EffectTechniqueCollection : IEnumerable<EffectTechnique>, IEnumerable
	{
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x00029769 File Offset: 0x00027969
		public int Count
		{
			get
			{
				return this.elements.Count;
			}
		}

		// Token: 0x17000218 RID: 536
		public EffectTechnique this[int index]
		{
			get
			{
				return this.elements[index];
			}
		}

		// Token: 0x17000219 RID: 537
		public EffectTechnique this[string name]
		{
			get
			{
				foreach (EffectTechnique effectTechnique in this.elements)
				{
					if (name.Equals(effectTechnique.Name))
					{
						return effectTechnique;
					}
				}
				return null;
			}
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x000297E8 File Offset: 0x000279E8
		internal EffectTechniqueCollection(List<EffectTechnique> value)
		{
			this.elements = value;
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000297F7 File Offset: 0x000279F7
		public List<EffectTechnique>.Enumerator GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00029804 File Offset: 0x00027A04
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00029816 File Offset: 0x00027A16
		IEnumerator<EffectTechnique> IEnumerable<EffectTechnique>.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x04000817 RID: 2071
		private List<EffectTechnique> elements;
	}
}
