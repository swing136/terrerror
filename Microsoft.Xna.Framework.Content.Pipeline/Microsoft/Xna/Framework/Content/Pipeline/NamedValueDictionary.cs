using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000AB RID: 171
	public class NamedValueDictionary<T> : IDictionary<string, T>, ICollection<KeyValuePair<string, T>>, IEnumerable<KeyValuePair<string, T>>, IEnumerable
	{
		// Token: 0x0600038B RID: 907 RVA: 0x00015714 File Offset: 0x00014B14
		protected virtual void AddItem(string key, T value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.items.Add(key, value);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00015754 File Offset: 0x00014B54
		protected virtual void ClearItems()
		{
			this.items.Clear();
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001576C File Offset: 0x00014B6C
		protected virtual bool RemoveItem(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			return this.items.Remove(key);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00015798 File Offset: 0x00014B98
		protected virtual void SetItem(string key, T value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.items[key] = value;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000157D8 File Offset: 0x00014BD8
		protected internal virtual Type DefaultSerializerType
		{
			get
			{
				return typeof(T);
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000157F0 File Offset: 0x00014BF0
		public void Add(string key, T value)
		{
			this.AddItem(key, value);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00015808 File Offset: 0x00014C08
		public void Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001581C File Offset: 0x00014C1C
		public bool ContainsKey(string key)
		{
			return this.items.ContainsKey(key);
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00015838 File Offset: 0x00014C38
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00015850 File Offset: 0x00014C50
		public bool Remove(string key)
		{
			return this.RemoveItem(key);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00015864 File Offset: 0x00014C64
		public bool TryGetValue(string key, out T value)
		{
			return this.items.TryGetValue(key, out value);
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00015880 File Offset: 0x00014C80
		public ICollection<string> Keys
		{
			get
			{
				return this.items.Keys;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00015898 File Offset: 0x00014C98
		public ICollection<T> Values
		{
			get
			{
				return this.items.Values;
			}
		}

		// Token: 0x17000195 RID: 405
		public T this[string key]
		{
			get
			{
				return this.items[key];
			}
			set
			{
				this.SetItem(key, value);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000158E4 File Offset: 0x00014CE4
		public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00015904 File Offset: 0x00014D04
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00015924 File Offset: 0x00014D24
		void ICollection<KeyValuePair<string, !0>>.Add(KeyValuePair<string, T> item)
		{
			this.AddItem(item.Key, item.Value);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00015948 File Offset: 0x00014D48
		bool ICollection<KeyValuePair<string, !0>>.Contains(KeyValuePair<string, T> item)
		{
			ICollection<KeyValuePair<string, T>> collection = this.items;
			return collection.Contains(item);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00015964 File Offset: 0x00014D64
		void ICollection<KeyValuePair<string, !0>>.CopyTo(KeyValuePair<string, T>[] array, int arrayIndex)
		{
			ICollection<KeyValuePair<string, T>> collection = this.items;
			collection.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00015980 File Offset: 0x00014D80
		bool ICollection<KeyValuePair<string, !0>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00015990 File Offset: 0x00014D90
		bool ICollection<KeyValuePair<string, !0>>.Remove(KeyValuePair<string, T> item)
		{
			ICollection<KeyValuePair<string, T>> collection = this.items;
			return collection.Contains(item) && this.RemoveItem(item.Key);
		}

		// Token: 0x0400023F RID: 575
		private Dictionary<string, T> items = new Dictionary<string, T>();
	}
}
