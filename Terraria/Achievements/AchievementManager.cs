using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using Newtonsoft.Json.Linq;
using Terraria.Social;
using Terraria.Testing;
using Terraria.UI;
using Terraria.Utilities;

namespace Terraria.Achievements
{
	// Token: 0x02000B3E RID: 2878
	public class AchievementManager
	{
		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06005359 RID: 21337 RVA: 0x00701834 File Offset: 0x006FFA34
		// (remove) Token: 0x0600535A RID: 21338 RVA: 0x0070186C File Offset: 0x006FFA6C
		public event Achievement.AchievementCompleted OnAchievementCompleted;

		// Token: 0x0600535B RID: 21339 RVA: 0x007018A4 File Offset: 0x006FFAA4
		public AchievementManager()
		{
			if (SocialAPI.Achievements != null)
			{
				this._savePath = SocialAPI.Achievements.GetSavePath();
				this._isCloudSave = true;
				this._cryptoKey = SocialAPI.Achievements.GetEncryptionKey();
				return;
			}
			this._savePath = Main.SavePath + Path.DirectorySeparatorChar.ToString() + "achievements.dat";
			this._isCloudSave = false;
			this._cryptoKey = Encoding.ASCII.GetBytes("RELOGIC-TERRARIA");
		}

		// Token: 0x0600535C RID: 21340 RVA: 0x00701945 File Offset: 0x006FFB45
		public void Save()
		{
			FileUtilities.ProtectedInvoke(delegate
			{
				this.Save(this._savePath, this._isCloudSave);
			});
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x00701958 File Offset: 0x006FFB58
		private void Save(string path, bool cloud)
		{
			object ioLock = AchievementManager._ioLock;
			lock (ioLock)
			{
				if (SocialAPI.Achievements != null)
				{
					SocialAPI.Achievements.StoreStats();
				}
				try
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, new RijndaelManaged().CreateEncryptor(this._cryptoKey, this._cryptoKey), CryptoStreamMode.Write))
						{
							using (BsonWriter bsonWriter = new BsonWriter(cryptoStream))
							{
								JsonSerializer.Create(this._serializerSettings).Serialize(bsonWriter, this._achievements);
								bsonWriter.Flush();
								cryptoStream.FlushFinalBlock();
								FileUtilities.WriteAllBytes(path, memoryStream.ToArray(), cloud);
							}
						}
					}
				}
				catch (Exception exception)
				{
					FancyErrorPrinter.ShowFileSavingFailError(exception, this._savePath);
				}
			}
		}

		// Token: 0x0600535E RID: 21342 RVA: 0x00701A68 File Offset: 0x006FFC68
		public List<Achievement> CreateAchievementsList()
		{
			return this._achievements.Values.ToList<Achievement>();
		}

		// Token: 0x0600535F RID: 21343 RVA: 0x00701A7A File Offset: 0x006FFC7A
		public void Load()
		{
			this.Load(this._savePath, this._isCloudSave);
		}

		// Token: 0x06005360 RID: 21344 RVA: 0x00701A90 File Offset: 0x006FFC90
		private void Load(string path, bool cloud)
		{
			bool flag = false;
			object ioLock = AchievementManager._ioLock;
			lock (ioLock)
			{
				if (!FileUtilities.Exists(path, cloud))
				{
					return;
				}
				byte[] buffer = FileUtilities.ReadAllBytes(path, cloud);
				Dictionary<string, AchievementManager.StoredAchievement> dictionary = null;
				try
				{
					using (MemoryStream memoryStream = new MemoryStream(buffer))
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, new RijndaelManaged().CreateDecryptor(this._cryptoKey, this._cryptoKey), CryptoStreamMode.Read))
						{
							using (BsonReader bsonReader = new BsonReader(cryptoStream))
							{
								dictionary = JsonSerializer.Create(this._serializerSettings).Deserialize<Dictionary<string, AchievementManager.StoredAchievement>>(bsonReader);
							}
						}
					}
				}
				catch (Exception)
				{
					FileUtilities.Delete(path, cloud, false);
					return;
				}
				if (dictionary == null)
				{
					return;
				}
				foreach (KeyValuePair<string, AchievementManager.StoredAchievement> keyValuePair in dictionary)
				{
					if (this._achievements.ContainsKey(keyValuePair.Key))
					{
						this._achievements[keyValuePair.Key].Load(keyValuePair.Value.Conditions);
					}
				}
				if (SocialAPI.Achievements != null)
				{
					foreach (KeyValuePair<string, Achievement> keyValuePair2 in this._achievements)
					{
						if (keyValuePair2.Value.IsCompleted && !SocialAPI.Achievements.IsAchievementCompleted(keyValuePair2.Key))
						{
							flag = true;
							keyValuePair2.Value.ClearProgress();
						}
					}
				}
			}
			if (flag)
			{
				this.Save();
			}
		}

		// Token: 0x06005361 RID: 21345 RVA: 0x00701CDC File Offset: 0x006FFEDC
		public bool Clear(string achievementName)
		{
			if (SocialAPI.Achievements != null)
			{
				return false;
			}
			Achievement achievement;
			if (!this._achievements.TryGetValue(achievementName, out achievement))
			{
				return false;
			}
			achievement.ClearProgress();
			this.Save();
			return true;
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x00701D14 File Offset: 0x006FFF14
		public void ClearAll()
		{
			if (SocialAPI.Achievements != null)
			{
				return;
			}
			foreach (KeyValuePair<string, Achievement> keyValuePair in this._achievements)
			{
				keyValuePair.Value.ClearProgress();
			}
			this.Save();
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x00701D7C File Offset: 0x006FFF7C
		private void AchievementCompleted(Achievement achievement)
		{
			this.Save();
			if (this.OnAchievementCompleted != null)
			{
				this.OnAchievementCompleted(achievement);
			}
		}

		// Token: 0x06005364 RID: 21348 RVA: 0x00701D98 File Offset: 0x006FFF98
		public void Register(Achievement achievement)
		{
			this._achievements.Add(achievement.Name, achievement);
			achievement.OnCompleted += this.AchievementCompleted;
		}

		// Token: 0x06005365 RID: 21349 RVA: 0x00701DBE File Offset: 0x006FFFBE
		public void RegisterIconIndex(string achievementName, int iconIndex)
		{
			this._achievementIconIndexes.Add(achievementName, iconIndex);
		}

		// Token: 0x06005366 RID: 21350 RVA: 0x00701DCD File Offset: 0x006FFFCD
		public void RegisterAchievementCategory(string achievementName, AchievementCategory category)
		{
			Invariant.Assert(this._achievements.ContainsKey(achievementName), "RegisterAchievementCategory was called on an achievement that doesn't exist.");
			this._achievements[achievementName].SetCategory(category);
		}

		// Token: 0x06005367 RID: 21351 RVA: 0x00701DF8 File Offset: 0x006FFFF8
		public Achievement GetAchievement(string achievementName)
		{
			Achievement result;
			if (this._achievements.TryGetValue(achievementName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06005368 RID: 21352 RVA: 0x00701E18 File Offset: 0x00700018
		public T GetCondition<T>(string achievementName, string conditionName) where T : AchievementCondition
		{
			return this.GetCondition(achievementName, conditionName) as T;
		}

		// Token: 0x06005369 RID: 21353 RVA: 0x00701E2C File Offset: 0x0070002C
		public AchievementCondition GetCondition(string achievementName, string conditionName)
		{
			Achievement achievement;
			if (this._achievements.TryGetValue(achievementName, out achievement))
			{
				return achievement.GetCondition(conditionName);
			}
			return null;
		}

		// Token: 0x0600536A RID: 21354 RVA: 0x00701E54 File Offset: 0x00700054
		public int GetIconIndex(string achievementName)
		{
			int result;
			if (this._achievementIconIndexes.TryGetValue(achievementName, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x04007996 RID: 31126
		private string _savePath;

		// Token: 0x04007997 RID: 31127
		private bool _isCloudSave;

		// Token: 0x04007999 RID: 31129
		private Dictionary<string, Achievement> _achievements = new Dictionary<string, Achievement>();

		// Token: 0x0400799A RID: 31130
		private readonly JsonSerializerSettings _serializerSettings = new JsonSerializerSettings();

		// Token: 0x0400799B RID: 31131
		private byte[] _cryptoKey;

		// Token: 0x0400799C RID: 31132
		private Dictionary<string, int> _achievementIconIndexes = new Dictionary<string, int>();

		// Token: 0x0400799D RID: 31133
		private static object _ioLock = new object();

		// Token: 0x02000B3F RID: 2879
		private class StoredAchievement
		{
			// Token: 0x0400799E RID: 31134
			[JsonProperty]
			public Dictionary<string, JObject> Conditions;
		}
	}
}
