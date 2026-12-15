using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000082 RID: 130
	public sealed class EffectAnnotationCollection : IEnumerable<EffectAnnotation>, IEnumerable
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0002748A File Offset: 0x0002568A
		public int Count
		{
			get
			{
				return this.elements.Count;
			}
		}

		// Token: 0x17000200 RID: 512
		public EffectAnnotation this[int index]
		{
			get
			{
				return this.elements[index];
			}
		}

		// Token: 0x17000201 RID: 513
		public EffectAnnotation this[string name]
		{
			get
			{
				foreach (EffectAnnotation effectAnnotation in this.elements)
				{
					if (name.Equals(effectAnnotation.Name))
					{
						return effectAnnotation;
					}
				}
				return null;
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0002750C File Offset: 0x0002570C
		internal EffectAnnotationCollection(List<EffectAnnotation> value)
		{
			this.elements = value;
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0002751B File Offset: 0x0002571B
		public List<EffectAnnotation>.Enumerator GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00027528 File Offset: 0x00025728
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0002753A File Offset: 0x0002573A
		IEnumerator<EffectAnnotation> IEnumerable<EffectAnnotation>.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x040007E8 RID: 2024
		internal static readonly EffectAnnotationCollection Empty = new EffectAnnotationCollection(new List<EffectAnnotation>());

		// Token: 0x040007E9 RID: 2025
		private List<EffectAnnotation> elements;
	}
}
