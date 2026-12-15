using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B9 RID: 185
	internal class CharacterCollection : ICollection<char>, IEnumerable<char>, IEnumerable
	{
		// Token: 0x060003DF RID: 991 RVA: 0x000166DC File Offset: 0x00015ADC
		public void Add(char item)
		{
			this.charsAdded[item] = true;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000166F8 File Offset: 0x00015AF8
		public void Clear()
		{
			this.charsAdded.Clear();
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00016710 File Offset: 0x00015B10
		public bool Contains(char item)
		{
			return this.charsAdded.ContainsKey(item);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0001672C File Offset: 0x00015B2C
		public void CopyTo(char[] array, int arrayIndex)
		{
			this.charsAdded.Keys.CopyTo(array, arrayIndex);
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0001674C File Offset: 0x00015B4C
		public int Count
		{
			get
			{
				return this.charsAdded.Keys.Count;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0001676C File Offset: 0x00015B6C
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001677C File Offset: 0x00015B7C
		public bool Remove(char item)
		{
			return this.charsAdded.Remove(item);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00016798 File Offset: 0x00015B98
		public IEnumerator<char> GetEnumerator()
		{
			return this.charsAdded.Keys.GetEnumerator();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000167BC File Offset: 0x00015BBC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.charsAdded.Keys.GetEnumerator();
		}

		// Token: 0x0400024F RID: 591
		private Dictionary<char, bool> charsAdded = new Dictionary<char, bool>();
	}
}
