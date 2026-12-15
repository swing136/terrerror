using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000ACD RID: 2765
	public class AnchoredEntitiesCollection
	{
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06004FDF RID: 20447 RVA: 0x006D52CC File Offset: 0x006D34CC
		public int AnchoredPlayersAmount
		{
			get
			{
				return this._anchoredPlayers.Count;
			}
		}

		// Token: 0x06004FE0 RID: 20448 RVA: 0x006D52D9 File Offset: 0x006D34D9
		public AnchoredEntitiesCollection()
		{
			this._anchoredNPCs = new List<AnchoredEntitiesCollection.IndexPointPair>();
			this._anchoredPlayers = new List<AnchoredEntitiesCollection.IndexPointPair>();
		}

		// Token: 0x06004FE1 RID: 20449 RVA: 0x006D52F7 File Offset: 0x006D34F7
		public void ClearNPCAnchors()
		{
			this._anchoredNPCs.Clear();
		}

		// Token: 0x06004FE2 RID: 20450 RVA: 0x006D5304 File Offset: 0x006D3504
		public void ClearPlayerAnchors()
		{
			this._anchoredPlayers.Clear();
		}

		// Token: 0x06004FE3 RID: 20451 RVA: 0x006D5314 File Offset: 0x006D3514
		public void AddNPC(int npcIndex, Point coords)
		{
			this._anchoredNPCs.Add(new AnchoredEntitiesCollection.IndexPointPair
			{
				index = npcIndex,
				coords = coords
			});
		}

		// Token: 0x06004FE4 RID: 20452 RVA: 0x006D5345 File Offset: 0x006D3545
		public int GetNextPlayerStackIndexInCoords(Point coords)
		{
			return this.GetEntitiesInCoords(coords);
		}

		// Token: 0x06004FE5 RID: 20453 RVA: 0x006D5350 File Offset: 0x006D3550
		public void AddPlayerAndGetItsStackedIndexInCoords(int playerIndex, Point coords, out int stackedIndexInCoords)
		{
			stackedIndexInCoords = this.GetEntitiesInCoords(coords);
			this._anchoredPlayers.Add(new AnchoredEntitiesCollection.IndexPointPair
			{
				index = playerIndex,
				coords = coords
			});
		}

		// Token: 0x06004FE6 RID: 20454 RVA: 0x006D538C File Offset: 0x006D358C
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

		// Token: 0x0400772F RID: 30511
		private List<AnchoredEntitiesCollection.IndexPointPair> _anchoredNPCs;

		// Token: 0x04007730 RID: 30512
		private List<AnchoredEntitiesCollection.IndexPointPair> _anchoredPlayers;

		// Token: 0x02000ACE RID: 2766
		private struct IndexPointPair
		{
			// Token: 0x04007731 RID: 30513
			public int index;

			// Token: 0x04007732 RID: 30514
			public Point coords;
		}
	}
}
