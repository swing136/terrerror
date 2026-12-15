using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000089 RID: 137
	public sealed class EffectPassCollection : IEnumerable<EffectPass>, IEnumerable
	{
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x000295B1 File Offset: 0x000277B1
		public int Count
		{
			get
			{
				if (this.elements == null)
				{
					return (this.singleItem != null) ? 1 : 0;
				}
				return this.elements.Count;
			}
		}

		// Token: 0x17000211 RID: 529
		public EffectPass this[int index]
		{
			get
			{
				if (this.elements != null)
				{
					return this.elements[index];
				}
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.singleItem;
			}
		}

		// Token: 0x17000212 RID: 530
		public EffectPass this[string name]
		{
			get
			{
				if (this.elements != null)
				{
					foreach (EffectPass effectPass in this.elements)
					{
						if (name.Equals(effectPass.Name))
						{
							return effectPass;
						}
					}
					return null;
				}
				if (this.singleItem.Name.Equals(name))
				{
					return this.singleItem;
				}
				return null;
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x00029684 File Offset: 0x00027884
		internal EffectPassCollection(List<EffectPass> value)
		{
			this.elements = value;
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00029693 File Offset: 0x00027893
		internal EffectPassCollection(EffectPass pass)
		{
			this.singleItem = pass;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x000296A2 File Offset: 0x000278A2
		internal List<EffectPass> GetList()
		{
			if (this.elements == null)
			{
				this.elements = new List<EffectPass>(1);
				this.elements.Add(this.singleItem);
			}
			return this.elements;
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x000296CF File Offset: 0x000278CF
		public List<EffectPass>.Enumerator GetEnumerator()
		{
			return this.GetList().GetEnumerator();
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x000296DC File Offset: 0x000278DC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetList().GetEnumerator();
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x000296EE File Offset: 0x000278EE
		IEnumerator<EffectPass> IEnumerable<EffectPass>.GetEnumerator()
		{
			return this.GetList().GetEnumerator();
		}

		// Token: 0x04000811 RID: 2065
		private List<EffectPass> elements;

		// Token: 0x04000812 RID: 2066
		private EffectPass singleItem;
	}
}
