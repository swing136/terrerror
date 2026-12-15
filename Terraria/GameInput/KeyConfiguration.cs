using System;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.GameInput
{
	// Token: 0x0200014F RID: 335
	public class KeyConfiguration
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x0051B294 File Offset: 0x00519494
		public bool DoGrappleAndInteractShareTheSameKey
		{
			get
			{
				return this.KeyStatus["Grapple"].Count > 0 && this.KeyStatus["MouseRight"].Count > 0 && this.KeyStatus["MouseRight"].Contains(this.KeyStatus["Grapple"][0]);
			}
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x0051B300 File Offset: 0x00519500
		public void SetupKeys()
		{
			this.KeyStatus.Clear();
			foreach (string key in PlayerInput.KnownTriggers)
			{
				this.KeyStatus.Add(key, new List<string>());
			}
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x0051B368 File Offset: 0x00519568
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

		// Token: 0x06001AEB RID: 6891 RVA: 0x0051B450 File Offset: 0x00519650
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

		// Token: 0x06001AEC RID: 6892 RVA: 0x0051B4D0 File Offset: 0x005196D0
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

		// Token: 0x06001AED RID: 6893 RVA: 0x0051B59C File Offset: 0x0051979C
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

		// Token: 0x0400166B RID: 5739
		public Dictionary<string, List<string>> KeyStatus = new Dictionary<string, List<string>>();
	}
}
