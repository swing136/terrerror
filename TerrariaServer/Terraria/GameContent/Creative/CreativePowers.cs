using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent.NetModules;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.Initializers;
using Terraria.Localization;
using Terraria.Net;
using Terraria.UI;

namespace Terraria.GameContent.Creative
{
	// Token: 0x0200093B RID: 2363
	public class CreativePowers
	{
		// Token: 0x0200093C RID: 2364
		public abstract class APerPlayerTogglePower : ICreativePower, IOnPlayerJoining
		{
			// Token: 0x17000523 RID: 1315
			// (get) Token: 0x0600489D RID: 18589 RVA: 0x006A0144 File Offset: 0x0069E344
			// (set) Token: 0x0600489E RID: 18590 RVA: 0x006A014C File Offset: 0x0069E34C
			public ushort PowerId { get; set; }

			// Token: 0x17000524 RID: 1316
			// (get) Token: 0x0600489F RID: 18591 RVA: 0x006A0155 File Offset: 0x0069E355
			// (set) Token: 0x060048A0 RID: 18592 RVA: 0x006A015D File Offset: 0x0069E35D
			public string ServerConfigName { get; set; }

			// Token: 0x17000525 RID: 1317
			// (get) Token: 0x060048A1 RID: 18593 RVA: 0x006A0166 File Offset: 0x0069E366
			// (set) Token: 0x060048A2 RID: 18594 RVA: 0x006A016E File Offset: 0x0069E36E
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x17000526 RID: 1318
			// (get) Token: 0x060048A3 RID: 18595 RVA: 0x006A0177 File Offset: 0x0069E377
			// (set) Token: 0x060048A4 RID: 18596 RVA: 0x006A017F File Offset: 0x0069E37F
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x060048A5 RID: 18597 RVA: 0x006A0188 File Offset: 0x0069E388
			public bool IsEnabledForPlayer(int playerIndex)
			{
				return this._perPlayerIsEnabled.IndexInRange(playerIndex) && this._perPlayerIsEnabled[playerIndex];
			}

			// Token: 0x060048A6 RID: 18598 RVA: 0x006A01A4 File Offset: 0x0069E3A4
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				CreativePowers.APerPlayerTogglePower.SubMessageType subMessageType = (CreativePowers.APerPlayerTogglePower.SubMessageType)reader.ReadByte();
				if (subMessageType == CreativePowers.APerPlayerTogglePower.SubMessageType.SyncEveryone)
				{
					this.Deserialize_SyncEveryone(reader, userId);
					return;
				}
				if (subMessageType != CreativePowers.APerPlayerTogglePower.SubMessageType.SyncOnePlayer)
				{
					return;
				}
				int playerIndex = (int)reader.ReadByte();
				bool state = reader.ReadBoolean();
				if (Main.netMode == 2)
				{
					playerIndex = userId;
					if (!CreativePowersHelper.IsAvailableForPlayer(this, playerIndex))
					{
						return;
					}
				}
				this.SetEnabledState(playerIndex, state);
			}

			// Token: 0x060048A7 RID: 18599 RVA: 0x006A01F4 File Offset: 0x0069E3F4
			private void Deserialize_SyncEveryone(BinaryReader reader, int userId)
			{
				int num = (int)Math.Ceiling((double)((float)this._perPlayerIsEnabled.Length / 8f));
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					reader.ReadBytes(num);
					return;
				}
				for (int i = 0; i < num; i++)
				{
					BitsByte bitsByte = reader.ReadByte();
					for (int j = 0; j < 8; j++)
					{
						int num2 = i * 8 + j;
						if (num2 != Main.myPlayer)
						{
							if (num2 >= this._perPlayerIsEnabled.Length)
							{
								break;
							}
							this.SetEnabledState(num2, bitsByte[j]);
						}
					}
				}
			}

			// Token: 0x060048A8 RID: 18600 RVA: 0x006A0284 File Offset: 0x0069E484
			public void SetEnabledState(int playerIndex, bool state)
			{
				this._perPlayerIsEnabled[playerIndex] = state;
				if (Main.netMode == 2)
				{
					NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 3);
					packet.Writer.Write(1);
					packet.Writer.Write((byte)playerIndex);
					packet.Writer.Write(state);
					NetManager.Instance.Broadcast(packet, -1);
				}
			}

			// Token: 0x060048A9 RID: 18601 RVA: 0x006A02E3 File Offset: 0x0069E4E3
			public void DebugCall()
			{
				this.RequestUse();
			}

			// Token: 0x060048AA RID: 18602 RVA: 0x006A02EC File Offset: 0x0069E4EC
			internal void RequestUse()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 3);
				packet.Writer.Write(1);
				packet.Writer.Write((byte)Main.myPlayer);
				packet.Writer.Write(!this._perPlayerIsEnabled[Main.myPlayer]);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060048AB RID: 18603 RVA: 0x006A034C File Offset: 0x0069E54C
			public void Reset()
			{
				for (int i = 0; i < this._perPlayerIsEnabled.Length; i++)
				{
					this._perPlayerIsEnabled[i] = this._defaultToggleState;
				}
			}

			// Token: 0x060048AC RID: 18604 RVA: 0x006A037C File Offset: 0x0069E57C
			public void OnPlayerJoining(int playerIndex)
			{
				int num = (int)Math.Ceiling((double)((float)this._perPlayerIsEnabled.Length / 8f));
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, num + 1);
				packet.Writer.Write(0);
				for (int i = 0; i < num; i++)
				{
					BitsByte bb = 0;
					for (int j = 0; j < 8; j++)
					{
						int num2 = i * 8 + j;
						if (num2 >= this._perPlayerIsEnabled.Length)
						{
							break;
						}
						bb[j] = this._perPlayerIsEnabled[num2];
					}
					packet.Writer.Write(bb);
				}
				NetManager.Instance.SendToClient(packet, playerIndex);
			}

			// Token: 0x060048AD RID: 18605 RVA: 0x006A0424 File Offset: 0x0069E624
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				GroupOptionButton<bool> groupOptionButton = CreativePowersHelper.CreateToggleButton(info);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, Main.OurFavoriteColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnLeftClick += this.button_OnClick;
				groupOptionButton.OnUpdate += this.button_OnUpdate;
				elements.Add(groupOptionButton);
			}

			// Token: 0x060048AE RID: 18606 RVA: 0x006A0480 File Offset: 0x0069E680
			private void button_OnUpdate(UIElement affectedElement)
			{
				bool currentOption = this._perPlayerIsEnabled[Main.myPlayer];
				GroupOptionButton<bool> groupOptionButton = affectedElement as GroupOptionButton<bool>;
				groupOptionButton.SetCurrentOption(currentOption);
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue(groupOptionButton.IsSelected ? (this._powerNameKey + "_Enabled") : (this._powerNameKey + "_Disabled"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._powerNameKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060048AF RID: 18607 RVA: 0x006A052E File Offset: 0x0069E72E
			private void button_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!this.GetIsUnlocked())
				{
					return;
				}
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this.RequestUse();
			}

			// Token: 0x060048B0 RID: 18608
			public abstract bool GetIsUnlocked();

			// Token: 0x0400727C RID: 29308
			internal string _powerNameKey;

			// Token: 0x0400727D RID: 29309
			internal Point _iconLocation;

			// Token: 0x0400727E RID: 29310
			internal bool _defaultToggleState;

			// Token: 0x0400727F RID: 29311
			private bool[] _perPlayerIsEnabled = new bool[255];

			// Token: 0x0200093D RID: 2365
			private enum SubMessageType : byte
			{
				// Token: 0x04007281 RID: 29313
				SyncEveryone,
				// Token: 0x04007282 RID: 29314
				SyncOnePlayer
			}
		}

		// Token: 0x0200093E RID: 2366
		public abstract class APerPlayerSliderPower : ICreativePower, IOnPlayerJoining, IProvideSliderElement, IPowerSubcategoryElement
		{
			// Token: 0x17000527 RID: 1319
			// (get) Token: 0x060048B2 RID: 18610 RVA: 0x006A0565 File Offset: 0x0069E765
			// (set) Token: 0x060048B3 RID: 18611 RVA: 0x006A056D File Offset: 0x0069E76D
			public ushort PowerId { get; set; }

			// Token: 0x17000528 RID: 1320
			// (get) Token: 0x060048B4 RID: 18612 RVA: 0x006A0576 File Offset: 0x0069E776
			// (set) Token: 0x060048B5 RID: 18613 RVA: 0x006A057E File Offset: 0x0069E77E
			public string ServerConfigName { get; set; }

			// Token: 0x17000529 RID: 1321
			// (get) Token: 0x060048B6 RID: 18614 RVA: 0x006A0587 File Offset: 0x0069E787
			// (set) Token: 0x060048B7 RID: 18615 RVA: 0x006A058F File Offset: 0x0069E78F
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x1700052A RID: 1322
			// (get) Token: 0x060048B8 RID: 18616 RVA: 0x006A0598 File Offset: 0x0069E798
			// (set) Token: 0x060048B9 RID: 18617 RVA: 0x006A05A0 File Offset: 0x0069E7A0
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x060048BA RID: 18618 RVA: 0x006A05A9 File Offset: 0x0069E7A9
			public bool GetRemappedSliderValueFor(int playerIndex, out float value)
			{
				value = 0f;
				if (!this._cachePerPlayer.IndexInRange(playerIndex))
				{
					return false;
				}
				value = this.RemapSliderValueToPowerValue(this._cachePerPlayer[playerIndex]);
				return true;
			}

			// Token: 0x060048BB RID: 18619
			public abstract float RemapSliderValueToPowerValue(float sliderValue);

			// Token: 0x060048BC RID: 18620 RVA: 0x006A05D4 File Offset: 0x0069E7D4
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				int num = (int)reader.ReadByte();
				float num2 = reader.ReadSingle();
				if (Main.netMode == 2)
				{
					num = userId;
					if (!CreativePowersHelper.IsAvailableForPlayer(this, num))
					{
						return;
					}
				}
				this._cachePerPlayer[num] = num2;
				if (num == Main.myPlayer)
				{
					this._sliderCurrentValueCache = num2;
					this.UpdateInfoFromSliderValueCache();
				}
			}

			// Token: 0x060048BD RID: 18621
			internal abstract void UpdateInfoFromSliderValueCache();

			// Token: 0x060048BE RID: 18622 RVA: 0x0054289C File Offset: 0x00540A9C
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				throw new NotImplementedException();
			}

			// Token: 0x060048BF RID: 18623 RVA: 0x006A0624 File Offset: 0x0069E824
			public void DebugCall()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 5);
				packet.Writer.Write((byte)Main.myPlayer);
				packet.Writer.Write(0f);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060048C0 RID: 18624
			public abstract UIElement ProvideSlider();

			// Token: 0x060048C1 RID: 18625 RVA: 0x006A066C File Offset: 0x0069E86C
			internal float GetSliderValue()
			{
				if (Main.netMode == 1 && this._needsToCommitChange)
				{
					return this._currentTargetValue;
				}
				return this._sliderCurrentValueCache;
			}

			// Token: 0x060048C2 RID: 18626 RVA: 0x006A068B File Offset: 0x0069E88B
			internal void SetValueKeyboard(float value)
			{
				if (value == this._currentTargetValue)
				{
					return;
				}
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this._currentTargetValue = value;
				this._needsToCommitChange = true;
			}

			// Token: 0x060048C3 RID: 18627 RVA: 0x006A06B4 File Offset: 0x0069E8B4
			internal void SetValueGamepad()
			{
				float sliderValue = this.GetSliderValue();
				float num = UILinksInitializer.HandleSliderVerticalInput(sliderValue, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
				if (num != sliderValue)
				{
					this.SetValueKeyboard(num);
				}
			}

			// Token: 0x060048C4 RID: 18628 RVA: 0x006A06F3 File Offset: 0x0069E8F3
			public void PushChangeAndSetSlider(float value)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				value = MathHelper.Clamp(value, 0f, 1f);
				this._sliderCurrentValueCache = value;
				this._currentTargetValue = value;
				this.PushChange(value);
			}

			// Token: 0x060048C5 RID: 18629 RVA: 0x006A072C File Offset: 0x0069E92C
			public GroupOptionButton<int> GetOptionButton(CreativePowerUIElementRequestInfo info, int optionIndex, int currentOptionIndex)
			{
				GroupOptionButton<int> groupOptionButton = CreativePowersHelper.CreateCategoryButton<int>(info, optionIndex, currentOptionIndex);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, CreativePowersHelper.CommonSelectedColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnUpdate += this.categoryButton_OnUpdate;
				return groupOptionButton;
			}

			// Token: 0x060048C6 RID: 18630 RVA: 0x006A0774 File Offset: 0x0069E974
			private void categoryButton_OnUpdate(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					GroupOptionButton<int> groupOptionButton = affectedElement as GroupOptionButton<int>;
					string textValue = Language.GetTextValue(this._powerNameKey + (groupOptionButton.IsSelected ? "_Opened" : "_Closed"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._powerNameKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
				this.AttemptPushingChange();
			}

			// Token: 0x060048C7 RID: 18631 RVA: 0x006A080C File Offset: 0x0069EA0C
			private void AttemptPushingChange()
			{
				if (!this._needsToCommitChange)
				{
					return;
				}
				if (DateTime.UtcNow.CompareTo(this._nextTimeWeCanPush) == -1)
				{
					return;
				}
				this.PushChange(this._currentTargetValue);
			}

			// Token: 0x060048C8 RID: 18632 RVA: 0x006A0848 File Offset: 0x0069EA48
			internal void PushChange(float newSliderValue)
			{
				this._needsToCommitChange = false;
				this._sliderCurrentValueCache = newSliderValue;
				this._nextTimeWeCanPush = DateTime.UtcNow;
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 5);
				packet.Writer.Write((byte)Main.myPlayer);
				packet.Writer.Write(newSliderValue);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060048C9 RID: 18633 RVA: 0x006A08A8 File Offset: 0x0069EAA8
			public virtual void Reset()
			{
				for (int i = 0; i < this._cachePerPlayer.Length; i++)
				{
					this.ResetForPlayer(i);
				}
			}

			// Token: 0x060048CA RID: 18634 RVA: 0x006A08CF File Offset: 0x0069EACF
			public virtual void ResetForPlayer(int playerIndex)
			{
				this._cachePerPlayer[playerIndex] = this._sliderDefaultValue;
				if (playerIndex == Main.myPlayer)
				{
					this._sliderCurrentValueCache = this._sliderDefaultValue;
					this._currentTargetValue = this._sliderDefaultValue;
				}
			}

			// Token: 0x060048CB RID: 18635 RVA: 0x006A08FF File Offset: 0x0069EAFF
			public void OnPlayerJoining(int playerIndex)
			{
				this.ResetForPlayer(playerIndex);
			}

			// Token: 0x060048CC RID: 18636
			public abstract bool GetIsUnlocked();

			// Token: 0x04007287 RID: 29319
			internal Point _iconLocation;

			// Token: 0x04007288 RID: 29320
			internal float _sliderCurrentValueCache;

			// Token: 0x04007289 RID: 29321
			internal string _powerNameKey;

			// Token: 0x0400728A RID: 29322
			internal float[] _cachePerPlayer = new float[256];

			// Token: 0x0400728B RID: 29323
			internal float _sliderDefaultValue;

			// Token: 0x0400728C RID: 29324
			private float _currentTargetValue;

			// Token: 0x0400728D RID: 29325
			private bool _needsToCommitChange;

			// Token: 0x0400728E RID: 29326
			private DateTime _nextTimeWeCanPush = DateTime.UtcNow;
		}

		// Token: 0x0200093F RID: 2367
		public abstract class ASharedButtonPower : ICreativePower
		{
			// Token: 0x1700052B RID: 1323
			// (get) Token: 0x060048CE RID: 18638 RVA: 0x006A092B File Offset: 0x0069EB2B
			// (set) Token: 0x060048CF RID: 18639 RVA: 0x006A0933 File Offset: 0x0069EB33
			public ushort PowerId { get; set; }

			// Token: 0x1700052C RID: 1324
			// (get) Token: 0x060048D0 RID: 18640 RVA: 0x006A093C File Offset: 0x0069EB3C
			// (set) Token: 0x060048D1 RID: 18641 RVA: 0x006A0944 File Offset: 0x0069EB44
			public string ServerConfigName { get; set; }

			// Token: 0x1700052D RID: 1325
			// (get) Token: 0x060048D2 RID: 18642 RVA: 0x006A094D File Offset: 0x0069EB4D
			// (set) Token: 0x060048D3 RID: 18643 RVA: 0x006A0955 File Offset: 0x0069EB55
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x1700052E RID: 1326
			// (get) Token: 0x060048D4 RID: 18644 RVA: 0x006A095E File Offset: 0x0069EB5E
			// (set) Token: 0x060048D5 RID: 18645 RVA: 0x006A0966 File Offset: 0x0069EB66
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x060048D6 RID: 18646 RVA: 0x006A096F File Offset: 0x0069EB6F
			public ASharedButtonPower()
			{
				this.OnCreation();
			}

			// Token: 0x060048D7 RID: 18647 RVA: 0x006A0980 File Offset: 0x0069EB80
			public void RequestUse()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 0);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060048D8 RID: 18648 RVA: 0x006A09A5 File Offset: 0x0069EBA5
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					return;
				}
				this.UsePower();
			}

			// Token: 0x060048D9 RID: 18649
			internal abstract void UsePower();

			// Token: 0x060048DA RID: 18650
			internal abstract void OnCreation();

			// Token: 0x060048DB RID: 18651 RVA: 0x006A09C0 File Offset: 0x0069EBC0
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				GroupOptionButton<bool> groupOptionButton = CreativePowersHelper.CreateSimpleButton(info);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, CreativePowersHelper.CommonSelectedColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnLeftClick += this.button_OnClick;
				groupOptionButton.OnUpdate += this.button_OnUpdate;
				elements.Add(groupOptionButton);
			}

			// Token: 0x060048DC RID: 18652 RVA: 0x006A0A1C File Offset: 0x0069EC1C
			private void button_OnUpdate(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue(this._powerNameKey);
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._descriptionKey);
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060048DD RID: 18653 RVA: 0x006A0A81 File Offset: 0x0069EC81
			private void button_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this.RequestUse();
			}

			// Token: 0x060048DE RID: 18654
			public abstract bool GetIsUnlocked();

			// Token: 0x04007293 RID: 29331
			internal Point _iconLocation;

			// Token: 0x04007294 RID: 29332
			internal string _powerNameKey;

			// Token: 0x04007295 RID: 29333
			internal string _descriptionKey;
		}

		// Token: 0x02000940 RID: 2368
		public abstract class ASharedTogglePower : ICreativePower, IOnPlayerJoining
		{
			// Token: 0x1700052F RID: 1327
			// (get) Token: 0x060048DF RID: 18655 RVA: 0x006A0A97 File Offset: 0x0069EC97
			// (set) Token: 0x060048E0 RID: 18656 RVA: 0x006A0A9F File Offset: 0x0069EC9F
			public ushort PowerId { get; set; }

			// Token: 0x17000530 RID: 1328
			// (get) Token: 0x060048E1 RID: 18657 RVA: 0x006A0AA8 File Offset: 0x0069ECA8
			// (set) Token: 0x060048E2 RID: 18658 RVA: 0x006A0AB0 File Offset: 0x0069ECB0
			public string ServerConfigName { get; set; }

			// Token: 0x17000531 RID: 1329
			// (get) Token: 0x060048E3 RID: 18659 RVA: 0x006A0AB9 File Offset: 0x0069ECB9
			// (set) Token: 0x060048E4 RID: 18660 RVA: 0x006A0AC1 File Offset: 0x0069ECC1
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x17000532 RID: 1330
			// (get) Token: 0x060048E5 RID: 18661 RVA: 0x006A0ACA File Offset: 0x0069ECCA
			// (set) Token: 0x060048E6 RID: 18662 RVA: 0x006A0AD2 File Offset: 0x0069ECD2
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x17000533 RID: 1331
			// (get) Token: 0x060048E7 RID: 18663 RVA: 0x006A0ADB File Offset: 0x0069ECDB
			// (set) Token: 0x060048E8 RID: 18664 RVA: 0x006A0AE3 File Offset: 0x0069ECE3
			public bool Enabled { get; private set; }

			// Token: 0x060048E9 RID: 18665 RVA: 0x006A0AEC File Offset: 0x0069ECEC
			public void SetPowerInfo(bool enabled)
			{
				this.Enabled = enabled;
			}

			// Token: 0x060048EA RID: 18666 RVA: 0x006A0AF5 File Offset: 0x0069ECF5
			public void Reset()
			{
				this.Enabled = false;
			}

			// Token: 0x060048EB RID: 18667 RVA: 0x006A0B00 File Offset: 0x0069ED00
			public void OnPlayerJoining(int playerIndex)
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 1);
				packet.Writer.Write(this.Enabled);
				NetManager.Instance.SendToClient(packet, playerIndex);
			}

			// Token: 0x060048EC RID: 18668 RVA: 0x006A0B38 File Offset: 0x0069ED38
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				bool powerInfo = reader.ReadBoolean();
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					return;
				}
				this.SetPowerInfo(powerInfo);
				if (Main.netMode == 2)
				{
					NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 1);
					packet.Writer.Write(this.Enabled);
					NetManager.Instance.Broadcast(packet, -1);
				}
			}

			// Token: 0x060048ED RID: 18669 RVA: 0x006A0B98 File Offset: 0x0069ED98
			private void RequestUse()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 1);
				packet.Writer.Write(!this.Enabled);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x060048EE RID: 18670 RVA: 0x006A0BD4 File Offset: 0x0069EDD4
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				GroupOptionButton<bool> groupOptionButton = CreativePowersHelper.CreateToggleButton(info);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, Main.OurFavoriteColor);
				this.CustomizeButton(groupOptionButton);
				groupOptionButton.OnLeftClick += this.button_OnClick;
				groupOptionButton.OnUpdate += this.button_OnUpdate;
				elements.Add(groupOptionButton);
			}

			// Token: 0x060048EF RID: 18671 RVA: 0x006A0C28 File Offset: 0x0069EE28
			private void button_OnUpdate(UIElement affectedElement)
			{
				bool enabled = this.Enabled;
				GroupOptionButton<bool> groupOptionButton = affectedElement as GroupOptionButton<bool>;
				groupOptionButton.SetCurrentOption(enabled);
				if (affectedElement.IsMouseHovering)
				{
					string buttonTextKey = this.GetButtonTextKey();
					string textValue = Language.GetTextValue(buttonTextKey + (groupOptionButton.IsSelected ? "_Enabled" : "_Disabled"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, buttonTextKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), buttonTextKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x060048F0 RID: 18672 RVA: 0x006A0CBD File Offset: 0x0069EEBD
			private void button_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this.RequestUse();
			}

			// Token: 0x060048F1 RID: 18673
			internal abstract void CustomizeButton(UIElement button);

			// Token: 0x060048F2 RID: 18674
			internal abstract string GetButtonTextKey();

			// Token: 0x060048F3 RID: 18675
			public abstract bool GetIsUnlocked();
		}

		// Token: 0x02000941 RID: 2369
		public abstract class ASharedSliderPower : ICreativePower, IOnPlayerJoining, IProvideSliderElement, IPowerSubcategoryElement
		{
			// Token: 0x17000534 RID: 1332
			// (get) Token: 0x060048F5 RID: 18677 RVA: 0x006A0CD3 File Offset: 0x0069EED3
			// (set) Token: 0x060048F6 RID: 18678 RVA: 0x006A0CDB File Offset: 0x0069EEDB
			public ushort PowerId { get; set; }

			// Token: 0x17000535 RID: 1333
			// (get) Token: 0x060048F7 RID: 18679 RVA: 0x006A0CE4 File Offset: 0x0069EEE4
			// (set) Token: 0x060048F8 RID: 18680 RVA: 0x006A0CEC File Offset: 0x0069EEEC
			public string ServerConfigName { get; set; }

			// Token: 0x17000536 RID: 1334
			// (get) Token: 0x060048F9 RID: 18681 RVA: 0x006A0CF5 File Offset: 0x0069EEF5
			// (set) Token: 0x060048FA RID: 18682 RVA: 0x006A0CFD File Offset: 0x0069EEFD
			public PowerPermissionLevel CurrentPermissionLevel { get; set; }

			// Token: 0x17000537 RID: 1335
			// (get) Token: 0x060048FB RID: 18683 RVA: 0x006A0D06 File Offset: 0x0069EF06
			// (set) Token: 0x060048FC RID: 18684 RVA: 0x006A0D0E File Offset: 0x0069EF0E
			public PowerPermissionLevel DefaultPermissionLevel { get; set; }

			// Token: 0x060048FD RID: 18685 RVA: 0x006A0D18 File Offset: 0x0069EF18
			public void DeserializeNetMessage(BinaryReader reader, int userId)
			{
				float num = reader.ReadSingle();
				if (Main.netMode == 2 && !CreativePowersHelper.IsAvailableForPlayer(this, userId))
				{
					return;
				}
				this._sliderCurrentValueCache = num;
				this.UpdateInfoFromSliderValueCache();
				if (Main.netMode == 2)
				{
					NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
					packet.Writer.Write(num);
					NetManager.Instance.Broadcast(packet, -1);
				}
			}

			// Token: 0x060048FE RID: 18686
			internal abstract void UpdateInfoFromSliderValueCache();

			// Token: 0x060048FF RID: 18687 RVA: 0x0054289C File Offset: 0x00540A9C
			public void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06004900 RID: 18688 RVA: 0x006A0D7C File Offset: 0x0069EF7C
			public void DebugCall()
			{
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
				packet.Writer.Write(0f);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x06004901 RID: 18689
			public abstract UIElement ProvideSlider();

			// Token: 0x06004902 RID: 18690 RVA: 0x006A0DB2 File Offset: 0x0069EFB2
			internal float GetSliderValue()
			{
				if (Main.netMode == 1 && this._needsToCommitChange)
				{
					return this._currentTargetValue;
				}
				return this.GetSliderValueInner();
			}

			// Token: 0x06004903 RID: 18691 RVA: 0x006A0DD1 File Offset: 0x0069EFD1
			internal virtual float GetSliderValueInner()
			{
				return this._sliderCurrentValueCache;
			}

			// Token: 0x06004904 RID: 18692 RVA: 0x006A0DD9 File Offset: 0x0069EFD9
			internal void SetValueKeyboard(float value)
			{
				if (value == this._currentTargetValue)
				{
					return;
				}
				this.SetValueKeyboardForced(value);
			}

			// Token: 0x06004905 RID: 18693 RVA: 0x006A0DEC File Offset: 0x0069EFEC
			internal void SetValueKeyboardForced(float value)
			{
				if (!CreativePowersHelper.IsAvailableForPlayer(this, Main.myPlayer))
				{
					return;
				}
				this._currentTargetValue = value;
				this._needsToCommitChange = true;
			}

			// Token: 0x06004906 RID: 18694 RVA: 0x006A0E0C File Offset: 0x0069F00C
			internal void SetValueGamepad()
			{
				float sliderValue = this.GetSliderValue();
				float num = UILinksInitializer.HandleSliderVerticalInput(sliderValue, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
				if (num != sliderValue)
				{
					this.SetValueKeyboard(num);
				}
			}

			// Token: 0x06004907 RID: 18695 RVA: 0x006A0E4C File Offset: 0x0069F04C
			public GroupOptionButton<int> GetOptionButton(CreativePowerUIElementRequestInfo info, int optionIndex, int currentOptionIndex)
			{
				GroupOptionButton<int> groupOptionButton = CreativePowersHelper.CreateCategoryButton<int>(info, optionIndex, currentOptionIndex);
				CreativePowersHelper.UpdateUnlockStateByPower(this, groupOptionButton, CreativePowersHelper.CommonSelectedColor);
				groupOptionButton.Append(CreativePowersHelper.GetIconImage(this._iconLocation));
				groupOptionButton.OnUpdate += this.categoryButton_OnUpdate;
				return groupOptionButton;
			}

			// Token: 0x06004908 RID: 18696 RVA: 0x006A0E94 File Offset: 0x0069F094
			private void categoryButton_OnUpdate(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					GroupOptionButton<int> groupOptionButton = affectedElement as GroupOptionButton<int>;
					string textValue = Language.GetTextValue(this._powerNameKey + (groupOptionButton.IsSelected ? "_Opened" : "_Closed"));
					CreativePowersHelper.AddDescriptionIfNeeded(ref textValue, this._powerNameKey + "_Description");
					CreativePowersHelper.AddUnlockTextIfNeeded(ref textValue, this.GetIsUnlocked(), this._powerNameKey + "_Unlock");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref textValue);
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
				this.AttemptPushingChange();
			}

			// Token: 0x06004909 RID: 18697 RVA: 0x006A0F2C File Offset: 0x0069F12C
			private void AttemptPushingChange()
			{
				if (!this._needsToCommitChange)
				{
					return;
				}
				if (DateTime.UtcNow.CompareTo(this._nextTimeWeCanPush) == -1)
				{
					return;
				}
				this._needsToCommitChange = false;
				this._sliderCurrentValueCache = this._currentTargetValue;
				this._nextTimeWeCanPush = DateTime.UtcNow;
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
				packet.Writer.Write(this._currentTargetValue);
				NetManager.Instance.SendToServerOrLoopback(packet);
			}

			// Token: 0x0600490A RID: 18698 RVA: 0x006A0FA1 File Offset: 0x0069F1A1
			public virtual void Reset()
			{
				this._sliderCurrentValueCache = 0f;
			}

			// Token: 0x0600490B RID: 18699 RVA: 0x006A0FB0 File Offset: 0x0069F1B0
			public void OnPlayerJoining(int playerIndex)
			{
				if (!this._syncToJoiningPlayers)
				{
					return;
				}
				NetPacket packet = NetCreativePowersModule.PreparePacket(this.PowerId, 4);
				packet.Writer.Write(this._sliderCurrentValueCache);
				NetManager.Instance.SendToClient(packet, playerIndex);
			}

			// Token: 0x0600490C RID: 18700
			public abstract bool GetIsUnlocked();

			// Token: 0x0400729F RID: 29343
			internal Point _iconLocation;

			// Token: 0x040072A0 RID: 29344
			internal float _sliderCurrentValueCache;

			// Token: 0x040072A1 RID: 29345
			internal string _powerNameKey;

			// Token: 0x040072A2 RID: 29346
			internal bool _syncToJoiningPlayers = true;

			// Token: 0x040072A3 RID: 29347
			internal float _currentTargetValue;

			// Token: 0x040072A4 RID: 29348
			private bool _needsToCommitChange;

			// Token: 0x040072A5 RID: 29349
			private DateTime _nextTimeWeCanPush = DateTime.UtcNow;
		}

		// Token: 0x02000942 RID: 2370
		public class GodmodePower : CreativePowers.APerPlayerTogglePower, IPersistentPerPlayerContent
		{
			// Token: 0x0600490E RID: 18702 RVA: 0x006A100B File Offset: 0x0069F20B
			public GodmodePower()
			{
				this._powerNameKey = "CreativePowers.Godmode";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.Godmode;
			}

			// Token: 0x0600490F RID: 18703 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004910 RID: 18704 RVA: 0x006A102C File Offset: 0x0069F22C
			public void Save(Player player, BinaryWriter writer)
			{
				bool value = base.IsEnabledForPlayer(Main.myPlayer);
				writer.Write(value);
			}

			// Token: 0x06004911 RID: 18705 RVA: 0x006A104C File Offset: 0x0069F24C
			public void ResetDataForNewPlayer(Player player)
			{
				player.savedPerPlayerFieldsThatArentInThePlayerClass.godmodePowerEnabled = this._defaultToggleState;
			}

			// Token: 0x06004912 RID: 18706 RVA: 0x006A1060 File Offset: 0x0069F260
			public void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool godmodePowerEnabled = reader.ReadBoolean();
				player.savedPerPlayerFieldsThatArentInThePlayerClass.godmodePowerEnabled = godmodePowerEnabled;
			}

			// Token: 0x06004913 RID: 18707 RVA: 0x006A1080 File Offset: 0x0069F280
			public void ApplyLoadedDataToOutOfPlayerFields(Player player)
			{
				if (player.savedPerPlayerFieldsThatArentInThePlayerClass.godmodePowerEnabled != base.IsEnabledForPlayer(player.whoAmI))
				{
					base.RequestUse();
				}
			}
		}

		// Token: 0x02000943 RID: 2371
		public class FarPlacementRangePower : CreativePowers.APerPlayerTogglePower, IPersistentPerPlayerContent
		{
			// Token: 0x06004914 RID: 18708 RVA: 0x006A10A1 File Offset: 0x0069F2A1
			public FarPlacementRangePower()
			{
				this._powerNameKey = "CreativePowers.InfinitePlacementRange";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.BlockPlacementRange;
				this._defaultToggleState = true;
			}

			// Token: 0x06004915 RID: 18709 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004916 RID: 18710 RVA: 0x006A10C8 File Offset: 0x0069F2C8
			public void Save(Player player, BinaryWriter writer)
			{
				bool value = base.IsEnabledForPlayer(Main.myPlayer);
				writer.Write(value);
			}

			// Token: 0x06004917 RID: 18711 RVA: 0x006A10E8 File Offset: 0x0069F2E8
			public void ResetDataForNewPlayer(Player player)
			{
				player.savedPerPlayerFieldsThatArentInThePlayerClass.farPlacementRangePowerEnabled = this._defaultToggleState;
			}

			// Token: 0x06004918 RID: 18712 RVA: 0x006A10FC File Offset: 0x0069F2FC
			public void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool farPlacementRangePowerEnabled = reader.ReadBoolean();
				player.savedPerPlayerFieldsThatArentInThePlayerClass.farPlacementRangePowerEnabled = farPlacementRangePowerEnabled;
			}

			// Token: 0x06004919 RID: 18713 RVA: 0x006A111C File Offset: 0x0069F31C
			public void ApplyLoadedDataToOutOfPlayerFields(Player player)
			{
				if (player.savedPerPlayerFieldsThatArentInThePlayerClass.farPlacementRangePowerEnabled != base.IsEnabledForPlayer(player.whoAmI))
				{
					base.RequestUse();
				}
			}
		}

		// Token: 0x02000944 RID: 2372
		public class StartDayImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x0600491A RID: 18714 RVA: 0x006A113D File Offset: 0x0069F33D
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(0, true);
			}

			// Token: 0x0600491B RID: 18715 RVA: 0x006A114F File Offset: 0x0069F34F
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartDayImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeDawn;
			}

			// Token: 0x0600491C RID: 18716 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x02000945 RID: 2373
		public class StartNightImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x0600491E RID: 18718 RVA: 0x006A1185 File Offset: 0x0069F385
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(0, false);
			}

			// Token: 0x0600491F RID: 18719 RVA: 0x006A1197 File Offset: 0x0069F397
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartNightImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeDusk;
			}

			// Token: 0x06004920 RID: 18720 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x02000946 RID: 2374
		public class StartNoonImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x06004922 RID: 18722 RVA: 0x006A11C5 File Offset: 0x0069F3C5
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(27000, true);
			}

			// Token: 0x06004923 RID: 18723 RVA: 0x006A11DB File Offset: 0x0069F3DB
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartNoonImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeNoon;
			}

			// Token: 0x06004924 RID: 18724 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x02000947 RID: 2375
		public class StartMidnightImmediately : CreativePowers.ASharedButtonPower
		{
			// Token: 0x06004926 RID: 18726 RVA: 0x006A1209 File Offset: 0x0069F409
			internal override void UsePower()
			{
				if (Main.netMode == 1)
				{
					return;
				}
				Main.SkipToTime(16200, false);
			}

			// Token: 0x06004927 RID: 18727 RVA: 0x006A121F File Offset: 0x0069F41F
			internal override void OnCreation()
			{
				this._powerNameKey = "CreativePowers.StartMidnightImmediately";
				this._descriptionKey = this._powerNameKey + "_Description";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.TimeMidnight;
			}

			// Token: 0x06004928 RID: 18728 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}
		}

		// Token: 0x02000948 RID: 2376
		public class ModifyTimeRate : CreativePowers.ASharedSliderPower, IPersistentPerWorldContent
		{
			// Token: 0x17000538 RID: 1336
			// (get) Token: 0x0600492A RID: 18730 RVA: 0x006A124D File Offset: 0x0069F44D
			// (set) Token: 0x0600492B RID: 18731 RVA: 0x006A1255 File Offset: 0x0069F455
			public int TargetTimeRate { get; private set; }

			// Token: 0x0600492C RID: 18732 RVA: 0x006A125E File Offset: 0x0069F45E
			public ModifyTimeRate()
			{
				this._powerNameKey = "CreativePowers.ModifyTimeRate";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.ModifyTime;
			}

			// Token: 0x0600492D RID: 18733 RVA: 0x006A127C File Offset: 0x0069F47C
			public override void Reset()
			{
				this._sliderCurrentValueCache = 0f;
				this.TargetTimeRate = 1;
			}

			// Token: 0x0600492E RID: 18734 RVA: 0x006A1290 File Offset: 0x0069F490
			internal override void UpdateInfoFromSliderValueCache()
			{
				this.TargetTimeRate = (int)Math.Round((double)Utils.Remap(this._sliderCurrentValueCache, 0f, 1f, 1f, 24f, true));
			}

			// Token: 0x0600492F RID: 18735 RVA: 0x006A12C0 File Offset: 0x0069F4C0
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(87f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText("x24", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText("x12", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText("x1", 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x06004930 RID: 18736 RVA: 0x006A14C9 File Offset: 0x0069F6C9
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004931 RID: 18737 RVA: 0x006A14EB File Offset: 0x0069F6EB
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004932 RID: 18738 RVA: 0x006A150D File Offset: 0x0069F70D
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004933 RID: 18739 RVA: 0x006A1530 File Offset: 0x0069F730
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004934 RID: 18740 RVA: 0x006A1568 File Offset: 0x0069F768
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004935 RID: 18741 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004936 RID: 18742 RVA: 0x006A159F File Offset: 0x0069F79F
			public void Save(BinaryWriter writer)
			{
				writer.Write(this._sliderCurrentValueCache);
			}

			// Token: 0x06004937 RID: 18743 RVA: 0x006A15AD File Offset: 0x0069F7AD
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				this._sliderCurrentValueCache = reader.ReadSingle();
				this.UpdateInfoFromSliderValueCache();
			}

			// Token: 0x06004938 RID: 18744 RVA: 0x006A15C1 File Offset: 0x0069F7C1
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadSingle();
			}

			// Token: 0x06004939 RID: 18745 RVA: 0x006A15CC File Offset: 0x0069F7CC
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600493A RID: 18746 RVA: 0x006A15F8 File Offset: 0x0069F7F8
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = "x" + this.TargetTimeRate.ToString();
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
			}
		}

		// Token: 0x02000949 RID: 2377
		public class DifficultySliderPower : CreativePowers.ASharedSliderPower, IPersistentPerWorldContent
		{
			// Token: 0x17000539 RID: 1337
			// (get) Token: 0x0600493B RID: 18747 RVA: 0x006A1640 File Offset: 0x0069F840
			// (set) Token: 0x0600493C RID: 18748 RVA: 0x006A1648 File Offset: 0x0069F848
			public float StrengthMultiplierToGiveNPCs { get; private set; }

			// Token: 0x0600493D RID: 18749 RVA: 0x006A1651 File Offset: 0x0069F851
			public DifficultySliderPower()
			{
				this._powerNameKey = "CreativePowers.DifficultySlider";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.EnemyStrengthSlider;
			}

			// Token: 0x0600493E RID: 18750 RVA: 0x006A166F File Offset: 0x0069F86F
			public override void Reset()
			{
				this._sliderCurrentValueCache = 0f;
				this.UpdateInfoFromSliderValueCache();
			}

			// Token: 0x0600493F RID: 18751 RVA: 0x006A1684 File Offset: 0x0069F884
			internal override void UpdateInfoFromSliderValueCache()
			{
				if (this._sliderCurrentValueCache <= 0.33f)
				{
					this.StrengthMultiplierToGiveNPCs = Utils.Remap(this._sliderCurrentValueCache, 0f, 0.33f, 0.5f, 1f, true);
				}
				else
				{
					this.StrengthMultiplierToGiveNPCs = Utils.Remap(this._sliderCurrentValueCache, 0.33f, 1f, 1f, 3f, true);
				}
				float strengthMultiplierToGiveNPCs = (float)Math.Round((double)(this.StrengthMultiplierToGiveNPCs * 20f)) / 20f;
				this.StrengthMultiplierToGiveNPCs = strengthMultiplierToGiveNPCs;
			}

			// Token: 0x06004940 RID: 18752 RVA: 0x006A1710 File Offset: 0x0069F910
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(82f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				uiverticalSlider.OnUpdate += this.UpdateSliderColorAndShowMultiplierMouseOver;
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 0f, "x3", "Images/UI/WorldCreation/IconDifficultyMaster", new UIElement.ElementEvent(this.MouseOver_Master), new UIElement.MouseEvent(this.Click_Master));
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 0.33333334f, "x2", "Images/UI/WorldCreation/IconDifficultyExpert", new UIElement.ElementEvent(this.MouseOver_Expert), new UIElement.MouseEvent(this.Click_Expert));
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 0.6666667f, "x1", "Images/UI/WorldCreation/IconDifficultyNormal", new UIElement.ElementEvent(this.MouseOver_Normal), new UIElement.MouseEvent(this.Click_Normal));
				CreativePowers.DifficultySliderPower.AddIndication(uipanel, 1f, "x0.5", "Images/UI/WorldCreation/IconDifficultyCreative", new UIElement.ElementEvent(this.MouseOver_Journey), new UIElement.MouseEvent(this.Click_Journey));
				return uipanel;
			}

			// Token: 0x06004941 RID: 18753 RVA: 0x006A150D File Offset: 0x0069F70D
			private void Click_Master(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004942 RID: 18754 RVA: 0x006A186B File Offset: 0x0069FA6B
			private void Click_Expert(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.66f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004943 RID: 18755 RVA: 0x006A188D File Offset: 0x0069FA8D
			private void Click_Normal(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.33f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004944 RID: 18756 RVA: 0x006A14C9 File Offset: 0x0069F6C9
			private void Click_Journey(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004945 RID: 18757 RVA: 0x006A18B0 File Offset: 0x0069FAB0
			private static void AddIndication(UIPanel panel, float yAnchor, string indicationText, string iconImagePath, UIElement.ElementEvent updateEvent, UIElement.MouseEvent clickEvent)
			{
				UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>(iconImagePath, 1))
				{
					HAlign = 1f,
					VAlign = yAnchor,
					Left = new StyleDimension(4f, 0f),
					Top = new StyleDimension(2f, 0f),
					RemoveFloatingPointsFromDrawPosition = true
				};
				uiimage.OnMouseOut += CreativePowers.DifficultySliderPower.Button_OnMouseOut;
				uiimage.OnMouseOver += CreativePowers.DifficultySliderPower.Button_OnMouseOver;
				if (updateEvent != null)
				{
					uiimage.OnUpdate += updateEvent;
				}
				if (clickEvent != null)
				{
					uiimage.OnLeftClick += clickEvent;
				}
				panel.Append(uiimage);
			}

			// Token: 0x06004946 RID: 18758 RVA: 0x005FCCB2 File Offset: 0x005FAEB2
			private static void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004947 RID: 18759 RVA: 0x005FCCB2 File Offset: 0x005FAEB2
			private static void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004948 RID: 18760 RVA: 0x006A1958 File Offset: 0x0069FB58
			private void MouseOver_Journey(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Creative");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06004949 RID: 18761 RVA: 0x006A198C File Offset: 0x0069FB8C
			private void MouseOver_Normal(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Normal");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600494A RID: 18762 RVA: 0x006A19C0 File Offset: 0x0069FBC0
			private void MouseOver_Expert(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Expert");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600494B RID: 18763 RVA: 0x006A19F4 File Offset: 0x0069FBF4
			private void MouseOver_Master(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string textValue = Language.GetTextValue("UI.Master");
					Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600494C RID: 18764 RVA: 0x006A1A28 File Offset: 0x0069FC28
			private void UpdateSliderColorAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = "x" + this.StrengthMultiplierToGiveNPCs.ToString("F2");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
				UIVerticalSlider uiverticalSlider = affectedElement as UIVerticalSlider;
				if (uiverticalSlider == null)
				{
					return;
				}
				uiverticalSlider.EmptyColor = Color.Black;
				Color filledColor;
				if (Main.masterMode)
				{
					filledColor = Main.hcColor;
				}
				else if (Main.expertMode)
				{
					filledColor = Main.mcColor;
				}
				else if (this.StrengthMultiplierToGiveNPCs < 1f)
				{
					filledColor = Main.creativeModeColor;
				}
				else
				{
					filledColor = Color.White;
				}
				uiverticalSlider.FilledColor = filledColor;
			}

			// Token: 0x0600494D RID: 18765 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x0600494E RID: 18766 RVA: 0x006A159F File Offset: 0x0069F79F
			public void Save(BinaryWriter writer)
			{
				writer.Write(this._sliderCurrentValueCache);
			}

			// Token: 0x0600494F RID: 18767 RVA: 0x006A15AD File Offset: 0x0069F7AD
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				this._sliderCurrentValueCache = reader.ReadSingle();
				this.UpdateInfoFromSliderValueCache();
			}

			// Token: 0x06004950 RID: 18768 RVA: 0x006A15C1 File Offset: 0x0069F7C1
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadSingle();
			}
		}

		// Token: 0x0200094A RID: 2378
		public class ModifyWindDirectionAndStrength : CreativePowers.ASharedSliderPower
		{
			// Token: 0x06004951 RID: 18769 RVA: 0x006A1ACB File Offset: 0x0069FCCB
			public ModifyWindDirectionAndStrength()
			{
				this._powerNameKey = "CreativePowers.ModifyWindDirectionAndStrength";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.WindDirection;
				this._syncToJoiningPlayers = false;
			}

			// Token: 0x06004952 RID: 18770 RVA: 0x006A1AF0 File Offset: 0x0069FCF0
			internal override void UpdateInfoFromSliderValueCache()
			{
				Main.windSpeedCurrent = (Main.windSpeedTarget = MathHelper.Lerp(-0.8f, 0.8f, this._sliderCurrentValueCache));
			}

			// Token: 0x06004953 RID: 18771 RVA: 0x006A1B12 File Offset: 0x0069FD12
			internal override float GetSliderValueInner()
			{
				return Utils.GetLerpValue(-0.8f, 0.8f, Main.windSpeedTarget, false);
			}

			// Token: 0x06004954 RID: 18772 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004955 RID: 18773 RVA: 0x006A1B2C File Offset: 0x0069FD2C
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(132f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText(Language.GetText("CreativePowers.WindWest"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText(Language.GetText("CreativePowers.WindEast"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText(Language.GetText("CreativePowers.WindNone"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x06004956 RID: 18774 RVA: 0x006A150D File Offset: 0x0069F70D
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004957 RID: 18775 RVA: 0x006A14C9 File Offset: 0x0069F6C9
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004958 RID: 18776 RVA: 0x006A14EB File Offset: 0x0069F6EB
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004959 RID: 18777 RVA: 0x006A1D44 File Offset: 0x0069FF44
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600495A RID: 18778 RVA: 0x006A1D7C File Offset: 0x0069FF7C
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600495B RID: 18779 RVA: 0x006A1DB4 File Offset: 0x0069FFB4
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x0600495C RID: 18780 RVA: 0x006A1DE0 File Offset: 0x0069FFE0
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					int num = (int)(Main.windSpeedCurrent * 50f);
					string text = "";
					if (num < 0)
					{
						text += Language.GetTextValue("GameUI.EastWind", Math.Abs(num));
					}
					else if (num > 0)
					{
						text += Language.GetTextValue("GameUI.WestWind", num);
					}
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref text);
					Main.instance.MouseTextNoOverride(text, 0, 0, -1, -1, -1, -1, 0);
				}
			}
		}

		// Token: 0x0200094B RID: 2379
		public class ModifyRainPower : CreativePowers.ASharedSliderPower
		{
			// Token: 0x0600495D RID: 18781 RVA: 0x006A1E5F File Offset: 0x006A005F
			public ModifyRainPower()
			{
				this._powerNameKey = "CreativePowers.ModifyRainPower";
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.RainStrength;
				this._syncToJoiningPlayers = false;
			}

			// Token: 0x0600495E RID: 18782 RVA: 0x006A1E84 File Offset: 0x006A0084
			internal override void UpdateInfoFromSliderValueCache()
			{
				if (this._sliderCurrentValueCache == 0f)
				{
					Main.StopRain(true);
					return;
				}
				Main.StartRain(true, new float?(this._sliderCurrentValueCache), false);
			}

			// Token: 0x0600495F RID: 18783 RVA: 0x006A1EAC File Offset: 0x006A00AC
			internal override float GetSliderValueInner()
			{
				return Main.cloudAlpha;
			}

			// Token: 0x06004960 RID: 18784 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004961 RID: 18785 RVA: 0x006A1EB4 File Offset: 0x006A00B4
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(132f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText(Language.GetText("CreativePowers.WeatherMonsoon"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText(Language.GetText("CreativePowers.WeatherClearSky"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText(Language.GetText("CreativePowers.WeatherDrizzle"), 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x06004962 RID: 18786 RVA: 0x006A150D File Offset: 0x0069F70D
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004963 RID: 18787 RVA: 0x006A14EB File Offset: 0x0069F6EB
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004964 RID: 18788 RVA: 0x006A14C9 File Offset: 0x0069F6C9
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboardForced(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004965 RID: 18789 RVA: 0x006A20CC File Offset: 0x006A02CC
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004966 RID: 18790 RVA: 0x006A2104 File Offset: 0x006A0304
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004967 RID: 18791 RVA: 0x006A213C File Offset: 0x006A033C
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06004968 RID: 18792 RVA: 0x006A2168 File Offset: 0x006A0368
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = Main.maxRaining.ToString("P0");
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
			}
		}

		// Token: 0x0200094C RID: 2380
		public class FreezeTime : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x06004969 RID: 18793 RVA: 0x006A21A7 File Offset: 0x006A03A7
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.FreezeTime));
			}

			// Token: 0x0600496A RID: 18794 RVA: 0x006A21B9 File Offset: 0x006A03B9
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.FreezeTime";
			}

			// Token: 0x0600496B RID: 18795 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x0600496C RID: 18796 RVA: 0x006A21C0 File Offset: 0x006A03C0
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x0600496D RID: 18797 RVA: 0x006A21D0 File Offset: 0x006A03D0
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x0600496E RID: 18798 RVA: 0x006A21EB File Offset: 0x006A03EB
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x0200094D RID: 2381
		public class FreezeWindDirectionAndStrength : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x06004970 RID: 18800 RVA: 0x006A21FC File Offset: 0x006A03FC
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.WindFreeze));
			}

			// Token: 0x06004971 RID: 18801 RVA: 0x006A220E File Offset: 0x006A040E
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.FreezeWindDirectionAndStrength";
			}

			// Token: 0x06004972 RID: 18802 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004973 RID: 18803 RVA: 0x006A21C0 File Offset: 0x006A03C0
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x06004974 RID: 18804 RVA: 0x006A2218 File Offset: 0x006A0418
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x06004975 RID: 18805 RVA: 0x006A21EB File Offset: 0x006A03EB
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x0200094E RID: 2382
		public class FreezeRainPower : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x06004977 RID: 18807 RVA: 0x006A2233 File Offset: 0x006A0433
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.RainFreeze));
			}

			// Token: 0x06004978 RID: 18808 RVA: 0x006A2245 File Offset: 0x006A0445
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.FreezeRainPower";
			}

			// Token: 0x06004979 RID: 18809 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x0600497A RID: 18810 RVA: 0x006A21C0 File Offset: 0x006A03C0
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x0600497B RID: 18811 RVA: 0x006A224C File Offset: 0x006A044C
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x0600497C RID: 18812 RVA: 0x006A21EB File Offset: 0x006A03EB
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x0200094F RID: 2383
		public class StopBiomeSpreadPower : CreativePowers.ASharedTogglePower, IPersistentPerWorldContent
		{
			// Token: 0x0600497E RID: 18814 RVA: 0x006A2267 File Offset: 0x006A0467
			internal override void CustomizeButton(UIElement button)
			{
				button.Append(CreativePowersHelper.GetIconImage(CreativePowersHelper.CreativePowerIconLocations.StopBiomeSpread));
			}

			// Token: 0x0600497F RID: 18815 RVA: 0x006A2279 File Offset: 0x006A0479
			internal override string GetButtonTextKey()
			{
				return "CreativePowers.StopBiomeSpread";
			}

			// Token: 0x06004980 RID: 18816 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004981 RID: 18817 RVA: 0x006A21C0 File Offset: 0x006A03C0
			public void Save(BinaryWriter writer)
			{
				writer.Write(base.Enabled);
			}

			// Token: 0x06004982 RID: 18818 RVA: 0x006A2280 File Offset: 0x006A0480
			public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				bool powerInfo = reader.ReadBoolean();
				base.SetPowerInfo(powerInfo);
			}

			// Token: 0x06004983 RID: 18819 RVA: 0x006A21EB File Offset: 0x006A03EB
			public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				reader.ReadBoolean();
			}
		}

		// Token: 0x02000950 RID: 2384
		public class SpawnRateSliderPerPlayerPower : CreativePowers.APerPlayerSliderPower, IPersistentPerPlayerContent
		{
			// Token: 0x1700053A RID: 1338
			// (get) Token: 0x06004985 RID: 18821 RVA: 0x006A229B File Offset: 0x006A049B
			// (set) Token: 0x06004986 RID: 18822 RVA: 0x006A22A3 File Offset: 0x006A04A3
			public float StrengthMultiplierToGiveNPCs { get; private set; }

			// Token: 0x06004987 RID: 18823 RVA: 0x006A22AC File Offset: 0x006A04AC
			public SpawnRateSliderPerPlayerPower()
			{
				this._powerNameKey = "CreativePowers.NPCSpawnRateSlider";
				this._sliderDefaultValue = 0.5f;
				this._iconLocation = CreativePowersHelper.CreativePowerIconLocations.EnemySpawnRate;
			}

			// Token: 0x06004988 RID: 18824 RVA: 0x006A22D5 File Offset: 0x006A04D5
			public bool GetShouldDisableSpawnsFor(int playerIndex)
			{
				if (!this._cachePerPlayer.IndexInRange(playerIndex))
				{
					return false;
				}
				if (playerIndex == Main.myPlayer)
				{
					return this._sliderCurrentValueCache == 0f;
				}
				return this._cachePerPlayer[playerIndex] == 0f;
			}

			// Token: 0x06004989 RID: 18825 RVA: 0x0001997E File Offset: 0x00017B7E
			internal override void UpdateInfoFromSliderValueCache()
			{
			}

			// Token: 0x0600498A RID: 18826 RVA: 0x006A230C File Offset: 0x006A050C
			public override float RemapSliderValueToPowerValue(float sliderValue)
			{
				if (sliderValue < 0.5f)
				{
					return Utils.Remap(sliderValue, 0f, 0.5f, 0.1f, 1f, true);
				}
				return Utils.Remap(sliderValue, 0.5f, 1f, 1f, 10f, true);
			}

			// Token: 0x0600498B RID: 18827 RVA: 0x006A2358 File Offset: 0x006A0558
			public override UIElement ProvideSlider()
			{
				UIVerticalSlider uiverticalSlider = CreativePowersHelper.CreateSlider(new Func<float>(base.GetSliderValue), new Action<float>(base.SetValueKeyboard), new Action(base.SetValueGamepad));
				uiverticalSlider.OnUpdate += this.UpdateSliderAndShowMultiplierMouseOver;
				UIPanel uipanel = new UIPanel();
				uipanel.Width = new StyleDimension(77f, 0f);
				uipanel.Height = new StyleDimension(180f, 0f);
				uipanel.HAlign = 0f;
				uipanel.VAlign = 0.5f;
				uipanel.Append(uiverticalSlider);
				uipanel.OnUpdate += CreativePowersHelper.UpdateUseMouseInterface;
				UIText uitext = new UIText("x10", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0f
				};
				uitext.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext.OnMouseOut += this.Button_OnMouseOut;
				uitext.OnMouseOver += this.Button_OnMouseOver;
				uitext.OnLeftClick += this.topText_OnClick;
				uipanel.Append(uitext);
				UIText uitext2 = new UIText("x1", 1f, false)
				{
					HAlign = 1f,
					VAlign = 0.5f
				};
				uitext2.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext2.OnMouseOut += this.Button_OnMouseOut;
				uitext2.OnMouseOver += this.Button_OnMouseOver;
				uitext2.OnLeftClick += this.middleText_OnClick;
				uipanel.Append(uitext2);
				UIText uitext3 = new UIText("x0", 1f, false)
				{
					HAlign = 1f,
					VAlign = 1f
				};
				uitext3.OnUpdate += this.UpdateMouseOverNoItemText;
				uitext3.OnMouseOut += this.Button_OnMouseOut;
				uitext3.OnMouseOver += this.Button_OnMouseOver;
				uitext3.OnLeftClick += this.bottomText_OnClick;
				uipanel.Append(uitext3);
				return uipanel;
			}

			// Token: 0x0600498C RID: 18828 RVA: 0x006A2564 File Offset: 0x006A0764
			private void Button_OnMouseOut(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Color.Black;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600498D RID: 18829 RVA: 0x006A259C File Offset: 0x006A079C
			private void Button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
			{
				UIText uitext = listeningElement as UIText;
				if (uitext != null)
				{
					uitext.ShadowColor = Main.OurFavoriteColor;
				}
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600498E RID: 18830 RVA: 0x006A25D3 File Offset: 0x006A07D3
			private void topText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboard(1f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x0600498F RID: 18831 RVA: 0x006A25F5 File Offset: 0x006A07F5
			private void middleText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboard(0.5f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004990 RID: 18832 RVA: 0x006A2617 File Offset: 0x006A0817
			private void bottomText_OnClick(UIMouseEvent evt, UIElement listeningElement)
			{
				base.SetValueKeyboard(0f);
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}

			// Token: 0x06004991 RID: 18833 RVA: 0x006A263C File Offset: 0x006A083C
			private void UpdateMouseOverNoItemText(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06004992 RID: 18834 RVA: 0x006A2668 File Offset: 0x006A0868
			private void UpdateSliderAndShowMultiplierMouseOver(UIElement affectedElement)
			{
				if (affectedElement.IsMouseHovering)
				{
					string cursorText = "x" + this.RemapSliderValueToPowerValue(base.GetSliderValue()).ToString("F2");
					if (this.GetShouldDisableSpawnsFor(Main.myPlayer))
					{
						cursorText = Language.GetTextValue(this._powerNameKey + "EnemySpawnsDisabled");
					}
					CreativePowersHelper.AddPermissionTextIfNeeded(this, ref cursorText);
					Main.instance.MouseTextNoOverride(cursorText, 0, 0, -1, -1, -1, -1, 0);
				}
			}

			// Token: 0x06004993 RID: 18835 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool GetIsUnlocked()
			{
				return true;
			}

			// Token: 0x06004994 RID: 18836 RVA: 0x006A26E0 File Offset: 0x006A08E0
			public void Save(Player player, BinaryWriter writer)
			{
				float sliderCurrentValueCache = this._sliderCurrentValueCache;
				writer.Write(sliderCurrentValueCache);
			}

			// Token: 0x06004995 RID: 18837 RVA: 0x006A26FB File Offset: 0x006A08FB
			public void ResetDataForNewPlayer(Player player)
			{
				player.savedPerPlayerFieldsThatArentInThePlayerClass.spawnRatePowerSliderValue = this._sliderDefaultValue;
			}

			// Token: 0x06004996 RID: 18838 RVA: 0x006A2710 File Offset: 0x006A0910
			public void Load(Player player, BinaryReader reader, int gameVersionSaveWasMadeOn)
			{
				float spawnRatePowerSliderValue = reader.ReadSingle();
				player.savedPerPlayerFieldsThatArentInThePlayerClass.spawnRatePowerSliderValue = spawnRatePowerSliderValue;
			}

			// Token: 0x06004997 RID: 18839 RVA: 0x006A2730 File Offset: 0x006A0930
			public void ApplyLoadedDataToOutOfPlayerFields(Player player)
			{
				base.PushChangeAndSetSlider(player.savedPerPlayerFieldsThatArentInThePlayerClass.spawnRatePowerSliderValue);
			}
		}
	}
}
