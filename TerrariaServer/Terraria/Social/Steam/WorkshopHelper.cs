using System;
using System.Collections.Generic;
using System.IO;
using Steamworks;
using Terraria.IO;
using Terraria.Social.Base;
using Terraria.Utilities;

namespace Terraria.Social.Steam
{
	// Token: 0x020002E4 RID: 740
	public class WorkshopHelper
	{
		// Token: 0x020002E5 RID: 741
		public class UGCBased
		{
			// Token: 0x04001D0A RID: 7434
			public const string ManifestFileName = "workshop.json";

			// Token: 0x020002E6 RID: 742
			public struct SteamWorkshopItem
			{
				// Token: 0x04001D0B RID: 7435
				public string ContentFolderPath;

				// Token: 0x04001D0C RID: 7436
				public string Description;

				// Token: 0x04001D0D RID: 7437
				public string PreviewImagePath;

				// Token: 0x04001D0E RID: 7438
				public string[] Tags;

				// Token: 0x04001D0F RID: 7439
				public string Title;

				// Token: 0x04001D10 RID: 7440
				public ERemoteStoragePublishedFileVisibility? Visibility;
			}

			// Token: 0x020002E7 RID: 743
			public class Downloader
			{
				// Token: 0x170002E2 RID: 738
				// (get) Token: 0x06002358 RID: 9048 RVA: 0x0053136B File Offset: 0x0052F56B
				// (set) Token: 0x06002359 RID: 9049 RVA: 0x00531373 File Offset: 0x0052F573
				public List<string> ResourcePackPaths { get; private set; }

				// Token: 0x170002E3 RID: 739
				// (get) Token: 0x0600235A RID: 9050 RVA: 0x0053137C File Offset: 0x0052F57C
				// (set) Token: 0x0600235B RID: 9051 RVA: 0x00531384 File Offset: 0x0052F584
				public List<string> WorldPaths { get; private set; }

				// Token: 0x0600235C RID: 9052 RVA: 0x0053138D File Offset: 0x0052F58D
				public Downloader()
				{
					this.ResourcePackPaths = new List<string>();
					this.WorldPaths = new List<string>();
				}

				// Token: 0x0600235D RID: 9053 RVA: 0x005313AB File Offset: 0x0052F5AB
				public static WorkshopHelper.UGCBased.Downloader Create()
				{
					return new WorkshopHelper.UGCBased.Downloader();
				}

				// Token: 0x0600235E RID: 9054 RVA: 0x005313B4 File Offset: 0x0052F5B4
				public List<string> GetListOfSubscribedItemsPaths()
				{
					PublishedFileId_t[] array = new PublishedFileId_t[SteamUGC.GetNumSubscribedItems()];
					SteamUGC.GetSubscribedItems(array, (uint)array.Length);
					ulong num = 0UL;
					string empty = string.Empty;
					uint num2 = 0U;
					List<string> list = new List<string>();
					PublishedFileId_t[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						if (SteamUGC.GetItemInstallInfo(array2[i], ref num, ref empty, 1024U, ref num2))
						{
							list.Add(empty);
						}
					}
					return list;
				}

				// Token: 0x0600235F RID: 9055 RVA: 0x0053141E File Offset: 0x0052F61E
				public bool Prepare(WorkshopIssueReporter issueReporter)
				{
					return this.Refresh(issueReporter);
				}

				// Token: 0x06002360 RID: 9056 RVA: 0x00531428 File Offset: 0x0052F628
				public bool Refresh(WorkshopIssueReporter issueReporter)
				{
					this.ResourcePackPaths.Clear();
					this.WorldPaths.Clear();
					foreach (string text in this.GetListOfSubscribedItemsPaths())
					{
						if (text != null)
						{
							try
							{
								string path = text + Path.DirectorySeparatorChar.ToString() + "workshop.json";
								if (File.Exists(path))
								{
									string a = AWorkshopEntry.ReadHeader(File.ReadAllText(path));
									if (!(a == "World"))
									{
										if (a == "ResourcePack")
										{
											this.ResourcePackPaths.Add(text);
										}
									}
									else
									{
										this.WorldPaths.Add(text);
									}
								}
							}
							catch (Exception exception)
							{
								issueReporter.ReportDownloadProblem("Workshop.ReportIssue_FailedToLoadSubscribedFile", text, exception);
								return false;
							}
						}
					}
					return true;
				}
			}

			// Token: 0x020002E8 RID: 744
			public class PublishedItemsFinder
			{
				// Token: 0x06002361 RID: 9057 RVA: 0x00531524 File Offset: 0x0052F724
				public bool HasItemOfId(ulong id)
				{
					return this._items.ContainsKey(id);
				}

				// Token: 0x06002362 RID: 9058 RVA: 0x00531532 File Offset: 0x0052F732
				public static WorkshopHelper.UGCBased.PublishedItemsFinder Create()
				{
					WorkshopHelper.UGCBased.PublishedItemsFinder publishedItemsFinder = new WorkshopHelper.UGCBased.PublishedItemsFinder();
					publishedItemsFinder.LoadHooks();
					return publishedItemsFinder;
				}

				// Token: 0x06002363 RID: 9059 RVA: 0x0053153F File Offset: 0x0052F73F
				private void LoadHooks()
				{
					this.OnSteamUGCQueryCompletedCallResult = CallResult<SteamUGCQueryCompleted_t>.Create(new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnSteamUGCQueryCompleted));
					this.OnSteamUGCRequestUGCDetailsResultCallResult = CallResult<SteamUGCRequestUGCDetailsResult_t>.Create(new CallResult<SteamUGCRequestUGCDetailsResult_t>.APIDispatchDelegate(this.OnSteamUGCRequestUGCDetailsResult));
				}

				// Token: 0x06002364 RID: 9060 RVA: 0x0053156F File Offset: 0x0052F76F
				public void Prepare()
				{
					this.Refresh();
				}

				// Token: 0x06002365 RID: 9061 RVA: 0x00531578 File Offset: 0x0052F778
				public void Refresh()
				{
					this.m_UGCQueryHandle = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), 0, -1, 0, SteamUtils.GetAppID(), SteamUtils.GetAppID(), 1U);
					SteamAPICall_t steamAPICall_t = SteamUGC.SendQueryUGCRequest(this.m_UGCQueryHandle);
					this.OnSteamUGCQueryCompletedCallResult.Set(steamAPICall_t, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnSteamUGCQueryCompleted));
				}

				// Token: 0x06002366 RID: 9062 RVA: 0x005315D0 File Offset: 0x0052F7D0
				private void OnSteamUGCQueryCompleted(SteamUGCQueryCompleted_t pCallback, bool bIOFailure)
				{
					this._items.Clear();
					if (bIOFailure || pCallback.m_eResult != 1)
					{
						SteamUGC.ReleaseQueryUGCRequest(this.m_UGCQueryHandle);
						return;
					}
					for (uint num = 0U; num < pCallback.m_unNumResultsReturned; num += 1U)
					{
						SteamUGCDetails_t steamUGCDetails_t;
						SteamUGC.GetQueryUGCResult(this.m_UGCQueryHandle, num, ref steamUGCDetails_t);
						ulong publishedFileId = steamUGCDetails_t.m_nPublishedFileId.m_PublishedFileId;
						WorkshopHelper.UGCBased.SteamWorkshopItem value = new WorkshopHelper.UGCBased.SteamWorkshopItem
						{
							Title = steamUGCDetails_t.m_rgchTitle,
							Description = steamUGCDetails_t.m_rgchDescription
						};
						this._items.Add(publishedFileId, value);
					}
					SteamUGC.ReleaseQueryUGCRequest(this.m_UGCQueryHandle);
				}

				// Token: 0x06002367 RID: 9063 RVA: 0x0001997E File Offset: 0x00017B7E
				private void OnSteamUGCRequestUGCDetailsResult(SteamUGCRequestUGCDetailsResult_t pCallback, bool bIOFailure)
				{
				}

				// Token: 0x04001D13 RID: 7443
				private Dictionary<ulong, WorkshopHelper.UGCBased.SteamWorkshopItem> _items = new Dictionary<ulong, WorkshopHelper.UGCBased.SteamWorkshopItem>();

				// Token: 0x04001D14 RID: 7444
				private UGCQueryHandle_t m_UGCQueryHandle;

				// Token: 0x04001D15 RID: 7445
				private CallResult<SteamUGCQueryCompleted_t> OnSteamUGCQueryCompletedCallResult;

				// Token: 0x04001D16 RID: 7446
				private CallResult<SteamUGCRequestUGCDetailsResult_t> OnSteamUGCRequestUGCDetailsResultCallResult;
			}

			// Token: 0x020002E9 RID: 745
			public abstract class APublisherInstance
			{
				// Token: 0x06002369 RID: 9065 RVA: 0x00531688 File Offset: 0x0052F888
				public void PublishContent(WorkshopHelper.UGCBased.PublishedItemsFinder finder, WorkshopIssueReporter issueReporter, WorkshopHelper.UGCBased.APublisherInstance.FinishedPublishingAction endAction, string itemTitle, string itemDescription, string contentFolderPath, string previewImagePath, WorkshopItemPublicSettingId publicity, string[] tags)
				{
					this._issueReporter = issueReporter;
					this._endAction = endAction;
					this._createItemHook = CallResult<CreateItemResult_t>.Create(new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.CreateItemResult));
					this._updateItemHook = CallResult<SubmitItemUpdateResult_t>.Create(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.UpdateItemResult));
					ERemoteStoragePublishedFileVisibility visibility = this.GetVisibility(publicity);
					this._entryData = new WorkshopHelper.UGCBased.SteamWorkshopItem
					{
						Title = itemTitle,
						Description = itemDescription,
						ContentFolderPath = contentFolderPath,
						Tags = tags,
						PreviewImagePath = previewImagePath,
						Visibility = new ERemoteStoragePublishedFileVisibility?(visibility)
					};
					ulong? num = null;
					FoundWorkshopEntryInfo foundWorkshopEntryInfo;
					if (AWorkshopEntry.TryReadingManifest(contentFolderPath + Path.DirectorySeparatorChar.ToString() + "workshop.json", out foundWorkshopEntryInfo))
					{
						num = new ulong?(foundWorkshopEntryInfo.workshopEntryId);
					}
					if (num != null && finder.HasItemOfId(num.Value))
					{
						this._publishedFileID = new PublishedFileId_t(num.Value);
						this.PreventUpdatingCertainThings();
						this.UpdateItem();
						return;
					}
					this.CreateItem();
				}

				// Token: 0x0600236A RID: 9066 RVA: 0x0053179B File Offset: 0x0052F99B
				private void PreventUpdatingCertainThings()
				{
					this._entryData.Title = null;
					this._entryData.Description = null;
				}

				// Token: 0x0600236B RID: 9067 RVA: 0x005317B5 File Offset: 0x0052F9B5
				private ERemoteStoragePublishedFileVisibility GetVisibility(WorkshopItemPublicSettingId publicityId)
				{
					switch (publicityId)
					{
					default:
						return 2;
					case WorkshopItemPublicSettingId.FriendsOnly:
						return 1;
					case WorkshopItemPublicSettingId.Public:
						return 0;
					}
				}

				// Token: 0x0600236C RID: 9068 RVA: 0x005317D0 File Offset: 0x0052F9D0
				private void CreateItem()
				{
					SteamAPICall_t steamAPICall_t = SteamUGC.CreateItem(SteamUtils.GetAppID(), 0);
					this._createItemHook.Set(steamAPICall_t, new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.CreateItemResult));
				}

				// Token: 0x0600236D RID: 9069 RVA: 0x00531804 File Offset: 0x0052FA04
				private void CreateItemResult(CreateItemResult_t param, bool bIOFailure)
				{
					if (bIOFailure)
					{
						param.m_eResult = 37;
					}
					if (param.m_eResult != 1)
					{
						this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_WithoutKnownReason", new
						{
							Reason = param.m_eResult.ToString()
						});
						this._endAction(this);
						return;
					}
					this._publishedFileID = param.m_nPublishedFileId;
					if (!this.TryWritingManifestToFolder(this._entryData.ContentFolderPath, this.GetHeaderText()))
					{
						this._endAction(this);
						return;
					}
					if (param.m_bUserNeedsToAcceptWorkshopLegalAgreement)
					{
						this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_UserDidNotAcceptWorkshopTermsOfService");
						this._endAction(this);
						return;
					}
					this.UpdateItem();
				}

				// Token: 0x0600236E RID: 9070
				protected abstract string GetHeaderText();

				// Token: 0x0600236F RID: 9071
				protected abstract void PrepareContentForUpdate();

				// Token: 0x06002370 RID: 9072 RVA: 0x005318B8 File Offset: 0x0052FAB8
				private void UpdateItem()
				{
					if (!this.TryWritingManifestToFolder(this._entryData.ContentFolderPath, this.GetHeaderText()))
					{
						this._endAction(this);
						return;
					}
					this.PrepareContentForUpdate();
					UGCUpdateHandle_t ugcupdateHandle_t = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), this._publishedFileID);
					if (this._entryData.Title != null)
					{
						SteamUGC.SetItemTitle(ugcupdateHandle_t, this._entryData.Title);
					}
					if (this._entryData.Description != null)
					{
						SteamUGC.SetItemDescription(ugcupdateHandle_t, this._entryData.Description);
					}
					SteamUGC.SetItemContent(ugcupdateHandle_t, this._entryData.ContentFolderPath);
					SteamUGC.SetItemTags(ugcupdateHandle_t, this._entryData.Tags, false);
					if (this._entryData.PreviewImagePath != null)
					{
						SteamUGC.SetItemPreview(ugcupdateHandle_t, this._entryData.PreviewImagePath);
					}
					if (this._entryData.Visibility != null)
					{
						SteamUGC.SetItemVisibility(ugcupdateHandle_t, this._entryData.Visibility.Value);
					}
					SteamAPICall_t steamAPICall_t = SteamUGC.SubmitItemUpdate(ugcupdateHandle_t, "");
					this._updateHandle = ugcupdateHandle_t;
					this._updateItemHook.Set(steamAPICall_t, new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.UpdateItemResult));
				}

				// Token: 0x06002371 RID: 9073 RVA: 0x005319D8 File Offset: 0x0052FBD8
				private void UpdateItemResult(SubmitItemUpdateResult_t param, bool bIOFailure)
				{
					if (bIOFailure)
					{
						param.m_eResult = 37;
					}
					EResult eResult = param.m_eResult;
					if (eResult <= 9)
					{
						if (eResult == 1)
						{
							if (param.m_bUserNeedsToAcceptWorkshopLegalAgreement)
							{
								this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_UserDidNotAcceptWorkshopTermsOfService");
							}
							SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + this._publishedFileID.m_PublishedFileId, 0);
							goto IL_102;
						}
						if (eResult == 8)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_InvalidParametersForPublishing");
							goto IL_102;
						}
						if (eResult == 9)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_CouldNotFindFolderToUpload");
							goto IL_102;
						}
					}
					else
					{
						if (eResult == 15)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_AccessDeniedBecauseUserDoesntOwnLicenseForApp");
							goto IL_102;
						}
						if (eResult == 25)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_LimitExceeded");
							goto IL_102;
						}
						if (eResult == 33)
						{
							this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_SteamFileLockFailed");
							goto IL_102;
						}
					}
					this._issueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_FailedToPublish_WithoutKnownReason", new
					{
						Reason = param.m_eResult.ToString()
					});
					IL_102:
					this._endAction(this);
				}

				// Token: 0x06002372 RID: 9074 RVA: 0x00531AF4 File Offset: 0x0052FCF4
				private bool TryWritingManifestToFolder(string folderPath, string manifestText)
				{
					string path = folderPath + Path.DirectorySeparatorChar.ToString() + "workshop.json";
					bool result = true;
					try
					{
						File.WriteAllText(path, manifestText);
					}
					catch (Exception exception)
					{
						this._issueReporter.ReportManifestCreationProblem("Workshop.ReportIssue_CouldNotCreateResourcePackManifestFile", exception);
						result = false;
					}
					return result;
				}

				// Token: 0x06002373 RID: 9075 RVA: 0x00531B4C File Offset: 0x0052FD4C
				public bool TryGetProgress(out float progress)
				{
					progress = 0f;
					if (this._updateHandle == default(UGCUpdateHandle_t))
					{
						return false;
					}
					ulong num;
					ulong num2;
					SteamUGC.GetItemUpdateProgress(this._updateHandle, ref num, ref num2);
					if (num2 == 0UL)
					{
						return false;
					}
					progress = (float)(num / num2);
					return true;
				}

				// Token: 0x04001D17 RID: 7447
				protected WorkshopItemPublicSettingId _publicity;

				// Token: 0x04001D18 RID: 7448
				protected WorkshopHelper.UGCBased.SteamWorkshopItem _entryData;

				// Token: 0x04001D19 RID: 7449
				protected PublishedFileId_t _publishedFileID;

				// Token: 0x04001D1A RID: 7450
				private UGCUpdateHandle_t _updateHandle;

				// Token: 0x04001D1B RID: 7451
				private CallResult<CreateItemResult_t> _createItemHook;

				// Token: 0x04001D1C RID: 7452
				private CallResult<SubmitItemUpdateResult_t> _updateItemHook;

				// Token: 0x04001D1D RID: 7453
				private WorkshopHelper.UGCBased.APublisherInstance.FinishedPublishingAction _endAction;

				// Token: 0x04001D1E RID: 7454
				private WorkshopIssueReporter _issueReporter;

				// Token: 0x020002EA RID: 746
				// (Invoke) Token: 0x06002376 RID: 9078
				public delegate void FinishedPublishingAction(WorkshopHelper.UGCBased.APublisherInstance instance);
			}

			// Token: 0x020002EB RID: 747
			public class ResourcePackPublisherInstance : WorkshopHelper.UGCBased.APublisherInstance
			{
				// Token: 0x06002379 RID: 9081 RVA: 0x00531B98 File Offset: 0x0052FD98
				public ResourcePackPublisherInstance(ResourcePack resourcePack)
				{
					this._resourcePack = resourcePack;
				}

				// Token: 0x0600237A RID: 9082 RVA: 0x00531BA7 File Offset: 0x0052FDA7
				protected override string GetHeaderText()
				{
					return TexturePackWorkshopEntry.GetHeaderTextFor(this._resourcePack, this._publishedFileID.m_PublishedFileId, this._entryData.Tags, this._publicity, this._entryData.PreviewImagePath);
				}

				// Token: 0x0600237B RID: 9083 RVA: 0x0001997E File Offset: 0x00017B7E
				protected override void PrepareContentForUpdate()
				{
				}

				// Token: 0x04001D1F RID: 7455
				private ResourcePack _resourcePack;
			}

			// Token: 0x020002EC RID: 748
			public class WorldPublisherInstance : WorkshopHelper.UGCBased.APublisherInstance
			{
				// Token: 0x0600237C RID: 9084 RVA: 0x00531BDB File Offset: 0x0052FDDB
				public WorldPublisherInstance(WorldFileData world)
				{
					this._world = world;
				}

				// Token: 0x0600237D RID: 9085 RVA: 0x00531BEA File Offset: 0x0052FDEA
				protected override string GetHeaderText()
				{
					return WorldWorkshopEntry.GetHeaderTextFor(this._world, this._publishedFileID.m_PublishedFileId, this._entryData.Tags, this._publicity, this._entryData.PreviewImagePath);
				}

				// Token: 0x0600237E RID: 9086 RVA: 0x00531C20 File Offset: 0x0052FE20
				protected override void PrepareContentForUpdate()
				{
					if (this._world.IsCloudSave)
					{
						FileUtilities.CopyToLocal(this._world.Path, this._entryData.ContentFolderPath + Path.DirectorySeparatorChar.ToString() + "world.wld");
						return;
					}
					FileUtilities.Copy(this._world.Path, this._entryData.ContentFolderPath + Path.DirectorySeparatorChar.ToString() + "world.wld", false);
				}

				// Token: 0x04001D20 RID: 7456
				private WorldFileData _world;
			}
		}
	}
}
