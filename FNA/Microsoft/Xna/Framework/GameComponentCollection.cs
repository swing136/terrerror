using System;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200001F RID: 31
	public sealed class GameComponentCollection : Collection<IGameComponent>
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000BBF RID: 3007 RVA: 0x00013524 File Offset: 0x00011724
		// (remove) Token: 0x06000BC0 RID: 3008 RVA: 0x0001355C File Offset: 0x0001175C
		public event EventHandler<GameComponentCollectionEventArgs> ComponentAdded;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000BC1 RID: 3009 RVA: 0x00013594 File Offset: 0x00011794
		// (remove) Token: 0x06000BC2 RID: 3010 RVA: 0x000135CC File Offset: 0x000117CC
		public event EventHandler<GameComponentCollectionEventArgs> ComponentRemoved;

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00013604 File Offset: 0x00011804
		protected override void ClearItems()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this.OnComponentRemoved(new GameComponentCollectionEventArgs(base[i]));
			}
			base.ClearItems();
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0001363A File Offset: 0x0001183A
		protected override void InsertItem(int index, IGameComponent item)
		{
			if (base.IndexOf(item) != -1)
			{
				throw new ArgumentException("Cannot Add Same Component Multiple Times");
			}
			base.InsertItem(index, item);
			if (item != null)
			{
				this.OnComponentAdded(new GameComponentCollectionEventArgs(item));
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00013668 File Offset: 0x00011868
		protected override void RemoveItem(int index)
		{
			IGameComponent gameComponent = base[index];
			base.RemoveItem(index);
			if (gameComponent != null)
			{
				this.OnComponentRemoved(new GameComponentCollectionEventArgs(gameComponent));
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00013693 File Offset: 0x00011893
		protected override void SetItem(int index, IGameComponent item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0001369A File Offset: 0x0001189A
		private void OnComponentAdded(GameComponentCollectionEventArgs eventArgs)
		{
			if (this.ComponentAdded != null)
			{
				this.ComponentAdded(this, eventArgs);
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000136B1 File Offset: 0x000118B1
		private void OnComponentRemoved(GameComponentCollectionEventArgs eventArgs)
		{
			if (this.ComponentRemoved != null)
			{
				this.ComponentRemoved(this, eventArgs);
			}
		}
	}
}
