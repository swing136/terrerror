using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000086 RID: 134
	public sealed class EffectParameterCollection : IEnumerable<EffectParameter>, IEnumerable
	{
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x000293EA File Offset: 0x000275EA
		public int Count
		{
			get
			{
				return this.elements.Count;
			}
		}

		// Token: 0x1700020C RID: 524
		public EffectParameter this[int index]
		{
			get
			{
				return this.elements[index];
			}
		}

		// Token: 0x1700020D RID: 525
		public EffectParameter this[string name]
		{
			get
			{
				foreach (EffectParameter effectParameter in this.elements)
				{
					if (name.Equals(effectParameter.Name))
					{
						return effectParameter;
					}
				}
				return null;
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0002946C File Offset: 0x0002766C
		internal EffectParameterCollection(List<EffectParameter> value)
		{
			this.elements = value;
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0002947B File Offset: 0x0002767B
		public List<EffectParameter>.Enumerator GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00029488 File Offset: 0x00027688
		public EffectParameter GetParameterBySemantic(string semantic)
		{
			foreach (EffectParameter effectParameter in this.elements)
			{
				if (semantic.Equals(effectParameter.Semantic))
				{
					return effectParameter;
				}
			}
			return null;
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x000294EC File Offset: 0x000276EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x000294FE File Offset: 0x000276FE
		IEnumerator<EffectParameter> IEnumerable<EffectParameter>.GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x04000800 RID: 2048
		private List<EffectParameter> elements;
	}
}
