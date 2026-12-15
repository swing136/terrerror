using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD1 RID: 2769
	public class AnchoredEntitiesCollection
	{
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06005000 RID: 20480 RVA: 0x006D7410 File Offset: 0x006D5610
		public int AnchoredPlayersAmount
		{
			get
			{
				return this._anchoredPlayers.Count;
			}
		}

		// Token: 0x06005001 RID: 20481 RVA: 0x006D741D File Offset: 0x006D561D
		public AnchoredEntitiesCollection()
		{
			this._anchoredNPCs = new List<AnchoredEntitiesCollection.IndexPointPair>();
			this._anchoredPlayers = new List<AnchoredEntitiesCollection.IndexPointPair>();
		}

		// Token: 0x06005002 RID: 20482 RVA: 0x006D743B File Offset: 0x006D563B
		public void ClearNPCAnchors()
		{
			this._anchoredNPCs.Clear();
		}

		// Token: 0x06005003 RID: 20483 RVA: 0x006D7448 File Offset: 0x006D5648
		public void ClearPlayerAnchors()
		{
			this._anchoredPlayers.Clear();
		}

		// Token: 0x06005004 RID: 20484 RVA: 0x006D7458 File Offset: 0x006D5658
		public void AddNPC(int npcIndex, Point coords)
		{
			this._anchoredNPCs.Add(new AnchoredEntitiesCollection.IndexPointPair
			{
				index = npcIndex,
				coords = coords
			});
		}

		// Token: 0x06005005 RID: 20485 RVA: 0x006D7489 File Offset: 0x006D5689
		public int GetNextPlayerStackIndexInCoords(Point coords)
		{
			return this.GetEntitiesInCoords(coords);
		}

		// Token: 0x06005006 RID: 20486 RVA: 0x006D7494 File Offset: 0x006D5694
		public void AddPlayerAndGetItsStackedIndexInCoords(int playerIndex, Point coords, out int stackedIndexInCoords)
		{
			stackedIndexInCoords = this.GetEntitiesInCoords(coords);
			this._anchoredPlayers.Add(new AnchoredEntitiesCollection.IndexPointPair
			{
				index = playerIndex,
				coords = coords
			});
		}

		// Token: 0x06005007 RID: 20487 RVA: 0x006D74D0 File Offset: 0x006D56D0
		private int GetEntitiesInCoords(Point coords)
		{
			int num = 0;
			for (int i = 0; i < this._anchoredNPCs.Count; i++)
			{
				if (this._anchoredNPCs[i].coords == coords)
				{
					num++;
				}
			}
			for (int j = 0; j < this._anchoredPlayers.Count; j++)
			{
				if (this._anchoredPlayers[j].coords == coords)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04007745 RID: 30533
		private List<AnchoredEntitiesCollection.IndexPointPair> _anchoredNPCs;

		// Token: 0x04007746 RID: 30534
		private List<AnchoredEntitiesCollection.IndexPointPair> _anchoredPlayers;

		// Token: 0x02000AD2 RID: 2770
		private struct IndexPointPair
		{
			// Token: 0x04007747 RID: 30535
			public int index;

			// Token: 0x04007748 RID: 30536
			public Point coords;
		}
	}
}
