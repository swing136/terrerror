using System;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.GameInput
{
	// Token: 0x020004B9 RID: 1209
	public class KeyConfiguration
	{
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x005A2D4C File Offset: 0x005A0F4C
		public bool DoGrappleAndInteractShareTheSameKey
		{
			get
			{
				return this.KeyStatus["Grapple"].Count > 0 && this.KeyStatus["MouseRight"].Count > 0 && this.KeyStatus["MouseRight"].Contains(this.KeyStatus["Grapple"][0]);
			}
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x005A2DB8 File Offset: 0x005A0FB8
		public void SetupKeys()
		{
			this.KeyStatus.Clear();
			foreach (string key in PlayerInput.KnownTriggers)
			{
				this.KeyStatus.Add(key, new List<string>());
			}
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x005A2E20 File Offset: 0x005A1020
		public void Processkey(TriggersSet set, string newKey, InputMode mode)
		{
			foreach (KeyValuePair<string, List<string>> keyValuePair in this.KeyStatus)
			{
				if (keyValuePair.Value.Contains(newKey))
				{
					set.KeyStatus[keyValuePair.Key] = true;
					set.LatestInputMode[keyValuePair.Key] = mode;
				}
			}
			if (set.Up || set.Down || set.Left || set.Right || set.HotbarPlus || set.HotbarMinus || ((Main.gameMenu || Main.ingameOptionsWindow) && (set.MenuUp || set.MenuDown || set.MenuLeft || set.MenuRight)))
			{
				set.UsedMovementKey = true;
			}
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x005A2F08 File Offset: 0x005A1108
		public void CopyKeyState(TriggersSet oldSet, TriggersSet newSet, string newKey)
		{
			foreach (KeyValuePair<string, List<string>> keyValuePair in this.KeyStatus)
			{
				if (keyValuePair.Value.Contains(newKey))
				{
					newSet.KeyStatus[keyValuePair.Key] = oldSet.KeyStatus[keyValuePair.Key];
				}
			}
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x005A2F88 File Offset: 0x005A1188
		public void ReadPreferences(Dictionary<string, List<string>> dict)
		{
			foreach (KeyValuePair<string, List<string>> keyValuePair in dict)
			{
				if (this.KeyStatus.ContainsKey(keyValuePair.Key))
				{
					this.KeyStatus[keyValuePair.Key].Clear();
					foreach (string item in keyValuePair.Value)
					{
						this.KeyStatus[keyValuePair.Key].Add(item);
					}
				}
			}
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x005A3054 File Offset: 0x005A1254
		public Dictionary<string, List<string>> WritePreferences()
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			foreach (KeyValuePair<string, List<string>> keyValuePair in this.KeyStatus)
			{
				if (keyValuePair.Value.Count > 0)
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value.ToList<string>());
				}
			}
			if (!dictionary.ContainsKey("MouseLeft") || dictionary["MouseLeft"].Count == 0)
			{
				dictionary["MouseLeft"] = new List<string>
				{
					"Mouse1"
				};
			}
			if (!dictionary.ContainsKey("Inventory") || dictionary["Inventory"].Count == 0)
			{
				dictionary["Inventory"] = new List<string>
				{
					"Escape"
				};
			}
			return dictionary;
		}

		// Token: 0x04005DF2 RID: 24050
		public Dictionary<string, List<string>> KeyStatus = new Dictionary<string, List<string>>();
	}
}
