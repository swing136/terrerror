using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000AF RID: 175
	[ContentSerializerCollectionItemName("Keyframe")]
	public sealed class AnimationChannel : ICollection<AnimationKeyframe>, IEnumerable<AnimationKeyframe>, IEnumerable
	{
		// Token: 0x060003B1 RID: 945 RVA: 0x00015DE0 File Offset: 0x000151E0
		public int Add(AnimationKeyframe item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			int i = this.keyframes.BinarySearch(item);
			if (i >= 0)
			{
				while (i < this.keyframes.Count)
				{
					if (!(item.Time == this.keyframes[i].Time))
					{
						break;
					}
					i++;
				}
			}
			else
			{
				i = ~i;
			}
			this.keyframes.Insert(i, item);
			return i;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00015E54 File Offset: 0x00015254
		void ICollection<AnimationKeyframe>.Add(AnimationKeyframe item)
		{
			this.Add(item);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00015E6C File Offset: 0x0001526C
		public void Clear()
		{
			this.keyframes.Clear();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00015E84 File Offset: 0x00015284
		public bool Contains(AnimationKeyframe item)
		{
			return this.keyframes.Contains(item);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00015EA0 File Offset: 0x000152A0
		public int Count
		{
			get
			{
				return this.keyframes.Count;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00015EB8 File Offset: 0x000152B8
		public int IndexOf(AnimationKeyframe item)
		{
			return this.keyframes.IndexOf(item);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00015ED4 File Offset: 0x000152D4
		public bool Remove(AnimationKeyframe item)
		{
			return this.keyframes.Remove(item);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00015EF0 File Offset: 0x000152F0
		public void RemoveAt(int index)
		{
			this.keyframes.RemoveAt(index);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00015F0C File Offset: 0x0001530C
		void ICollection<AnimationKeyframe>.CopyTo(AnimationKeyframe[] array, int arrayIndex)
		{
			this.keyframes.CopyTo(array, arrayIndex);
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00015F28 File Offset: 0x00015328
		bool ICollection<AnimationKeyframe>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00015F38 File Offset: 0x00015338
		public IEnumerator<AnimationKeyframe> GetEnumerator()
		{
			return this.keyframes.GetEnumerator();
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00015F58 File Offset: 0x00015358
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.keyframes.GetEnumerator();
		}

		// Token: 0x1700019B RID: 411
		public AnimationKeyframe this[int index]
		{
			get
			{
				return this.keyframes[index];
			}
		}

		// Token: 0x04000241 RID: 577
		private List<AnimationKeyframe> keyframes = new List<AnimationKeyframe>();
	}
}
