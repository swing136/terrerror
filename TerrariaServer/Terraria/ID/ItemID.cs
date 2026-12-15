using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Reflection;
using Terraria.DataStructures;
using Terraria.GameContent.Items;

namespace Terraria.ID
{
	// Token: 0x02000415 RID: 1045
	public class ItemID
	{
		// Token: 0x0600298E RID: 10638 RVA: 0x00569FBC File Offset: 0x005681BC
		private static Dictionary<string, short> GenerateLegacyItemDictionary()
		{
			return new Dictionary<string, short>
			{
				{
					"Iron Pickaxe",
					1
				},
				{
					"Dirt Block",
					2
				},
				{
					"Stone Block",
					3
				},
				{
					"Iron Broadsword",
					4
				},
				{
					"Mushroom",
					5
				},
				{
					"Iron Shortsword",
					6
				},
				{
					"Iron Hammer",
					7
				},
				{
					"Torch",
					8
				},
				{
					"Wood",
					9
				},
				{
					"Iron Axe",
					10
				},
				{
					"Iron Ore",
					11
				},
				{
					"Copper Ore",
					12
				},
				{
					"Gold Ore",
					13
				},
				{
					"Silver Ore",
					14
				},
				{
					"Copper Watch",
					15
				},
				{
					"Silver Watch",
					16
				},
				{
					"Gold Watch",
					17
				},
				{
					"Depth Meter",
					18
				},
				{
					"Gold Bar",
					19
				},
				{
					"Copper Bar",
					20
				},
				{
					"Silver Bar",
					21
				},
				{
					"Iron Bar",
					22
				},
				{
					"Gel",
					23
				},
				{
					"Wooden Sword",
					24
				},
				{
					"Wooden Door",
					25
				},
				{
					"Stone Wall",
					26
				},
				{
					"Acorn",
					27
				},
				{
					"Lesser Healing Potion",
					28
				},
				{
					"Life Crystal",
					29
				},
				{
					"Dirt Wall",
					30
				},
				{
					"Bottle",
					31
				},
				{
					"Wooden Table",
					32
				},
				{
					"Furnace",
					33
				},
				{
					"Wooden Chair",
					34
				},
				{
					"Iron Anvil",
					35
				},
				{
					"Work Bench",
					36
				},
				{
					"Goggles",
					37
				},
				{
					"Lens",
					38
				},
				{
					"Wooden Bow",
					39
				},
				{
					"Wooden Arrow",
					40
				},
				{
					"Flaming Arrow",
					41
				},
				{
					"Shuriken",
					42
				},
				{
					"Suspicious Looking Eye",
					43
				},
				{
					"Demon Bow",
					44
				},
				{
					"War Axe of the Night",
					45
				},
				{
					"Light's Bane",
					46
				},
				{
					"Unholy Arrow",
					47
				},
				{
					"Chest",
					48
				},
				{
					"Band of Regeneration",
					49
				},
				{
					"Magic Mirror",
					50
				},
				{
					"Jester's Arrow",
					51
				},
				{
					"Angel Statue",
					52
				},
				{
					"Cloud in a Bottle",
					53
				},
				{
					"Hermes Boots",
					54
				},
				{
					"Enchanted Boomerang",
					55
				},
				{
					"Demonite Ore",
					56
				},
				{
					"Demonite Bar",
					57
				},
				{
					"Heart",
					58
				},
				{
					"Corrupt Seeds",
					59
				},
				{
					"Vile Mushroom",
					60
				},
				{
					"Ebonstone Block",
					61
				},
				{
					"Grass Seeds",
					62
				},
				{
					"Sunflower",
					63
				},
				{
					"Vilethorn",
					64
				},
				{
					"Starfury",
					65
				},
				{
					"Purification Powder",
					66
				},
				{
					"Vile Powder",
					67
				},
				{
					"Rotten Chunk",
					68
				},
				{
					"Worm Tooth",
					69
				},
				{
					"Worm Food",
					70
				},
				{
					"Copper Coin",
					71
				},
				{
					"Silver Coin",
					72
				},
				{
					"Gold Coin",
					73
				},
				{
					"Platinum Coin",
					74
				},
				{
					"Fallen Star",
					75
				},
				{
					"Copper Greaves",
					76
				},
				{
					"Iron Greaves",
					77
				},
				{
					"Silver Greaves",
					78
				},
				{
					"Gold Greaves",
					79
				},
				{
					"Copper Chainmail",
					80
				},
				{
					"Iron Chainmail",
					81
				},
				{
					"Silver Chainmail",
					82
				},
				{
					"Gold Chainmail",
					83
				},
				{
					"Grappling Hook",
					84
				},
				{
					"Chain",
					85
				},
				{
					"Shadow Scale",
					86
				},
				{
					"Piggy Bank",
					87
				},
				{
					"Mining Helmet",
					88
				},
				{
					"Copper Helmet",
					89
				},
				{
					"Iron Helmet",
					90
				},
				{
					"Silver Helmet",
					91
				},
				{
					"Gold Helmet",
					92
				},
				{
					"Wood Wall",
					93
				},
				{
					"Wood Platform",
					94
				},
				{
					"Flintlock Pistol",
					95
				},
				{
					"Musket",
					96
				},
				{
					"Musket Ball",
					97
				},
				{
					"Minishark",
					98
				},
				{
					"Iron Bow",
					99
				},
				{
					"Shadow Greaves",
					100
				},
				{
					"Shadow Scalemail",
					101
				},
				{
					"Shadow Helmet",
					102
				},
				{
					"Nightmare Pickaxe",
					103
				},
				{
					"The Breaker",
					104
				},
				{
					"Candle",
					105
				},
				{
					"Copper Chandelier",
					106
				},
				{
					"Silver Chandelier",
					107
				},
				{
					"Gold Chandelier",
					108
				},
				{
					"Mana Crystal",
					109
				},
				{
					"Lesser Mana Potion",
					110
				},
				{
					"Band of Starpower",
					111
				},
				{
					"Flower of Fire",
					112
				},
				{
					"Magic Missile",
					113
				},
				{
					"Dirt Rod",
					114
				},
				{
					"Shadow Orb",
					115
				},
				{
					"Meteorite",
					116
				},
				{
					"Meteorite Bar",
					117
				},
				{
					"Hook",
					118
				},
				{
					"Flamarang",
					119
				},
				{
					"Molten Fury",
					120
				},
				{
					"Fiery Greatsword",
					121
				},
				{
					"Molten Pickaxe",
					122
				},
				{
					"Meteor Helmet",
					123
				},
				{
					"Meteor Suit",
					124
				},
				{
					"Meteor Leggings",
					125
				},
				{
					"Bottled Water",
					126
				},
				{
					"Space Gun",
					127
				},
				{
					"Rocket Boots",
					128
				},
				{
					"Gray Brick",
					129
				},
				{
					"Gray Brick Wall",
					130
				},
				{
					"Red Brick",
					131
				},
				{
					"Red Brick Wall",
					132
				},
				{
					"Clay Block",
					133
				},
				{
					"Blue Brick",
					134
				},
				{
					"Blue Brick Wall",
					135
				},
				{
					"Chain Lantern",
					136
				},
				{
					"Green Brick",
					137
				},
				{
					"Green Brick Wall",
					138
				},
				{
					"Pink Brick",
					139
				},
				{
					"Pink Brick Wall",
					140
				},
				{
					"Gold Brick",
					141
				},
				{
					"Gold Brick Wall",
					142
				},
				{
					"Silver Brick",
					143
				},
				{
					"Silver Brick Wall",
					144
				},
				{
					"Copper Brick",
					145
				},
				{
					"Copper Brick Wall",
					146
				},
				{
					"Spike",
					147
				},
				{
					"Water Candle",
					148
				},
				{
					"Book",
					149
				},
				{
					"Cobweb",
					150
				},
				{
					"Necro Helmet",
					151
				},
				{
					"Necro Breastplate",
					152
				},
				{
					"Necro Greaves",
					153
				},
				{
					"Bone",
					154
				},
				{
					"Muramasa",
					155
				},
				{
					"Cobalt Shield",
					156
				},
				{
					"Aqua Scepter",
					157
				},
				{
					"Lucky Horseshoe",
					158
				},
				{
					"Shiny Red Balloon",
					159
				},
				{
					"Harpoon",
					160
				},
				{
					"Spiky Ball",
					161
				},
				{
					"Ball O' Hurt",
					162
				},
				{
					"Blue Moon",
					163
				},
				{
					"Handgun",
					164
				},
				{
					"Water Bolt",
					165
				},
				{
					"Bomb",
					166
				},
				{
					"Dynamite",
					167
				},
				{
					"Grenade",
					168
				},
				{
					"Sand Block",
					169
				},
				{
					"Glass",
					170
				},
				{
					"Sign",
					171
				},
				{
					"Ash Block",
					172
				},
				{
					"Obsidian",
					173
				},
				{
					"Hellstone",
					174
				},
				{
					"Hellstone Bar",
					175
				},
				{
					"Mud Block",
					176
				},
				{
					"Sapphire",
					177
				},
				{
					"Ruby",
					178
				},
				{
					"Emerald",
					179
				},
				{
					"Topaz",
					180
				},
				{
					"Amethyst",
					181
				},
				{
					"Diamond",
					182
				},
				{
					"Glowing Mushroom",
					183
				},
				{
					"Star",
					184
				},
				{
					"Ivy Whip",
					185
				},
				{
					"Breathing Reed",
					186
				},
				{
					"Flipper",
					187
				},
				{
					"Healing Potion",
					188
				},
				{
					"Mana Potion",
					189
				},
				{
					"Blade of Grass",
					190
				},
				{
					"Thorn Chakram",
					191
				},
				{
					"Obsidian Brick",
					192
				},
				{
					"Obsidian Skull",
					193
				},
				{
					"Mushroom Grass Seeds",
					194
				},
				{
					"Jungle Grass Seeds",
					195
				},
				{
					"Wooden Hammer",
					196
				},
				{
					"Star Cannon",
					197
				},
				{
					"Blue Phaseblade",
					198
				},
				{
					"Red Phaseblade",
					199
				},
				{
					"Green Phaseblade",
					200
				},
				{
					"Purple Phaseblade",
					201
				},
				{
					"White Phaseblade",
					202
				},
				{
					"Yellow Phaseblade",
					203
				},
				{
					"Meteor Hamaxe",
					204
				},
				{
					"Empty Bucket",
					205
				},
				{
					"Water Bucket",
					206
				},
				{
					"Lava Bucket",
					207
				},
				{
					"Jungle Rose",
					208
				},
				{
					"Stinger",
					209
				},
				{
					"Vine",
					210
				},
				{
					"Feral Claws",
					211
				},
				{
					"Anklet of the Wind",
					212
				},
				{
					"Staff of Regrowth",
					213
				},
				{
					"Hellstone Brick",
					214
				},
				{
					"Whoopie Cushion",
					215
				},
				{
					"Shackle",
					216
				},
				{
					"Molten Hamaxe",
					217
				},
				{
					"Flamelash",
					218
				},
				{
					"Phoenix Blaster",
					219
				},
				{
					"Sunfury",
					220
				},
				{
					"Hellforge",
					221
				},
				{
					"Clay Pot",
					222
				},
				{
					"Nature's Gift",
					223
				},
				{
					"Bed",
					224
				},
				{
					"Silk",
					225
				},
				{
					"Lesser Restoration Potion",
					226
				},
				{
					"Restoration Potion",
					227
				},
				{
					"Jungle Hat",
					228
				},
				{
					"Jungle Shirt",
					229
				},
				{
					"Jungle Pants",
					230
				},
				{
					"Molten Helmet",
					231
				},
				{
					"Molten Breastplate",
					232
				},
				{
					"Molten Greaves",
					233
				},
				{
					"Meteor Shot",
					234
				},
				{
					"Sticky Bomb",
					235
				},
				{
					"Black Lens",
					236
				},
				{
					"Sunglasses",
					237
				},
				{
					"Wizard Hat",
					238
				},
				{
					"Top Hat",
					239
				},
				{
					"Tuxedo Shirt",
					240
				},
				{
					"Tuxedo Pants",
					241
				},
				{
					"Summer Hat",
					242
				},
				{
					"Bunny Hood",
					243
				},
				{
					"Plumber's Hat",
					244
				},
				{
					"Plumber's Shirt",
					245
				},
				{
					"Plumber's Pants",
					246
				},
				{
					"Hero's Hat",
					247
				},
				{
					"Hero's Shirt",
					248
				},
				{
					"Hero's Pants",
					249
				},
				{
					"Fish Bowl",
					250
				},
				{
					"Archaeologist's Hat",
					251
				},
				{
					"Archaeologist's Jacket",
					252
				},
				{
					"Archaeologist's Pants",
					253
				},
				{
					"Black Thread",
					254
				},
				{
					"Green Thread",
					255
				},
				{
					"Ninja Hood",
					256
				},
				{
					"Ninja Shirt",
					257
				},
				{
					"Ninja Pants",
					258
				},
				{
					"Leather",
					259
				},
				{
					"Red Hat",
					260
				},
				{
					"Goldfish",
					261
				},
				{
					"Robe",
					262
				},
				{
					"Robot Hat",
					263
				},
				{
					"Gold Crown",
					264
				},
				{
					"Hellfire Arrow",
					265
				},
				{
					"Sandgun",
					266
				},
				{
					"Guide Voodoo Doll",
					267
				},
				{
					"Diving Helmet",
					268
				},
				{
					"Familiar Shirt",
					269
				},
				{
					"Familiar Pants",
					270
				},
				{
					"Familiar Wig",
					271
				},
				{
					"Demon Scythe",
					272
				},
				{
					"Night's Edge",
					273
				},
				{
					"Dark Lance",
					274
				},
				{
					"Coral",
					275
				},
				{
					"Cactus",
					276
				},
				{
					"Trident",
					277
				},
				{
					"Silver Bullet",
					278
				},
				{
					"Throwing Knife",
					279
				},
				{
					"Spear",
					280
				},
				{
					"Blowpipe",
					281
				},
				{
					"Glowstick",
					282
				},
				{
					"Seed",
					283
				},
				{
					"Wooden Boomerang",
					284
				},
				{
					"Aglet",
					285
				},
				{
					"Sticky Glowstick",
					286
				},
				{
					"Poisoned Knife",
					287
				},
				{
					"Obsidian Skin Potion",
					288
				},
				{
					"Regeneration Potion",
					289
				},
				{
					"Swiftness Potion",
					290
				},
				{
					"Gills Potion",
					291
				},
				{
					"Ironskin Potion",
					292
				},
				{
					"Mana Regeneration Potion",
					293
				},
				{
					"Magic Power Potion",
					294
				},
				{
					"Featherfall Potion",
					295
				},
				{
					"Spelunker Potion",
					296
				},
				{
					"Invisibility Potion",
					297
				},
				{
					"Shine Potion",
					298
				},
				{
					"Night Owl Potion",
					299
				},
				{
					"Battle Potion",
					300
				},
				{
					"Thorns Potion",
					301
				},
				{
					"Water Walking Potion",
					302
				},
				{
					"Archery Potion",
					303
				},
				{
					"Hunter Potion",
					304
				},
				{
					"Gravitation Potion",
					305
				},
				{
					"Gold Chest",
					306
				},
				{
					"Daybloom Seeds",
					307
				},
				{
					"Moonglow Seeds",
					308
				},
				{
					"Blinkroot Seeds",
					309
				},
				{
					"Deathweed Seeds",
					310
				},
				{
					"Waterleaf Seeds",
					311
				},
				{
					"Fireblossom Seeds",
					312
				},
				{
					"Daybloom",
					313
				},
				{
					"Moonglow",
					314
				},
				{
					"Blinkroot",
					315
				},
				{
					"Deathweed",
					316
				},
				{
					"Waterleaf",
					317
				},
				{
					"Fireblossom",
					318
				},
				{
					"Shark Fin",
					319
				},
				{
					"Feather",
					320
				},
				{
					"Tombstone",
					321
				},
				{
					"Mime Mask",
					322
				},
				{
					"Antlion Mandible",
					323
				},
				{
					"Illegal Gun Parts",
					324
				},
				{
					"The Doctor's Shirt",
					325
				},
				{
					"The Doctor's Pants",
					326
				},
				{
					"Golden Key",
					327
				},
				{
					"Shadow Chest",
					328
				},
				{
					"Shadow Key",
					329
				},
				{
					"Obsidian Brick Wall",
					330
				},
				{
					"Jungle Spores",
					331
				},
				{
					"Loom",
					332
				},
				{
					"Piano",
					333
				},
				{
					"Dresser",
					334
				},
				{
					"Bench",
					335
				},
				{
					"Bathtub",
					336
				},
				{
					"Red Banner",
					337
				},
				{
					"Green Banner",
					338
				},
				{
					"Blue Banner",
					339
				},
				{
					"Yellow Banner",
					340
				},
				{
					"Lamp Post",
					341
				},
				{
					"Tiki Torch",
					342
				},
				{
					"Barrel",
					343
				},
				{
					"Chinese Lantern",
					344
				},
				{
					"Cooking Pot",
					345
				},
				{
					"Safe",
					346
				},
				{
					"Skull Lantern",
					347
				},
				{
					"Trash Can",
					348
				},
				{
					"Candelabra",
					349
				},
				{
					"Pink Vase",
					350
				},
				{
					"Mug",
					351
				},
				{
					"Keg",
					352
				},
				{
					"Ale",
					353
				},
				{
					"Bookcase",
					354
				},
				{
					"Throne",
					355
				},
				{
					"Bowl",
					356
				},
				{
					"Bowl of Soup",
					357
				},
				{
					"Toilet",
					358
				},
				{
					"Grandfather Clock",
					359
				},
				{
					"Armor Statue",
					360
				},
				{
					"Goblin Battle Standard",
					361
				},
				{
					"Tattered Cloth",
					362
				},
				{
					"Sawmill",
					363
				},
				{
					"Cobalt Ore",
					364
				},
				{
					"Mythril Ore",
					365
				},
				{
					"Adamantite Ore",
					366
				},
				{
					"Pwnhammer",
					367
				},
				{
					"Excalibur",
					368
				},
				{
					"Hallowed Seeds",
					369
				},
				{
					"Ebonsand Block",
					370
				},
				{
					"Cobalt Hat",
					371
				},
				{
					"Cobalt Helmet",
					372
				},
				{
					"Cobalt Mask",
					373
				},
				{
					"Cobalt Breastplate",
					374
				},
				{
					"Cobalt Leggings",
					375
				},
				{
					"Mythril Hood",
					376
				},
				{
					"Mythril Helmet",
					377
				},
				{
					"Mythril Hat",
					378
				},
				{
					"Mythril Chainmail",
					379
				},
				{
					"Mythril Greaves",
					380
				},
				{
					"Cobalt Bar",
					381
				},
				{
					"Mythril Bar",
					382
				},
				{
					"Cobalt Chainsaw",
					383
				},
				{
					"Mythril Chainsaw",
					384
				},
				{
					"Cobalt Drill",
					385
				},
				{
					"Mythril Drill",
					386
				},
				{
					"Adamantite Chainsaw",
					387
				},
				{
					"Adamantite Drill",
					388
				},
				{
					"Dao of Pow",
					389
				},
				{
					"Mythril Halberd",
					390
				},
				{
					"Adamantite Bar",
					391
				},
				{
					"Glass Wall",
					392
				},
				{
					"Compass",
					393
				},
				{
					"Diving Gear",
					394
				},
				{
					"GPS",
					395
				},
				{
					"Obsidian Horseshoe",
					396
				},
				{
					"Obsidian Shield",
					397
				},
				{
					"Tinkerer's Workshop",
					398
				},
				{
					"Cloud in a Balloon",
					399
				},
				{
					"Adamantite Headgear",
					400
				},
				{
					"Adamantite Helmet",
					401
				},
				{
					"Adamantite Mask",
					402
				},
				{
					"Adamantite Breastplate",
					403
				},
				{
					"Adamantite Leggings",
					404
				},
				{
					"Spectre Boots",
					405
				},
				{
					"Adamantite Glaive",
					406
				},
				{
					"Toolbelt",
					407
				},
				{
					"Pearlsand Block",
					408
				},
				{
					"Pearlstone Block",
					409
				},
				{
					"Mining Shirt",
					410
				},
				{
					"Mining Pants",
					411
				},
				{
					"Pearlstone Brick",
					412
				},
				{
					"Iridescent Brick",
					413
				},
				{
					"Mudstone Brick",
					414
				},
				{
					"Cobalt Brick",
					415
				},
				{
					"Mythril Brick",
					416
				},
				{
					"Pearlstone Brick Wall",
					417
				},
				{
					"Iridescent Brick Wall",
					418
				},
				{
					"Mudstone Brick Wall",
					419
				},
				{
					"Cobalt Brick Wall",
					420
				},
				{
					"Mythril Brick Wall",
					421
				},
				{
					"Holy Water",
					422
				},
				{
					"Unholy Water",
					423
				},
				{
					"Silt Block",
					424
				},
				{
					"Fairy Bell",
					425
				},
				{
					"Breaker Blade",
					426
				},
				{
					"Blue Torch",
					427
				},
				{
					"Red Torch",
					428
				},
				{
					"Green Torch",
					429
				},
				{
					"Purple Torch",
					430
				},
				{
					"White Torch",
					431
				},
				{
					"Yellow Torch",
					432
				},
				{
					"Demon Torch",
					433
				},
				{
					"Clockwork Assault Rifle",
					434
				},
				{
					"Cobalt Repeater",
					435
				},
				{
					"Mythril Repeater",
					436
				},
				{
					"Dual Hook",
					437
				},
				{
					"Star Statue",
					438
				},
				{
					"Sword Statue",
					439
				},
				{
					"Slime Statue",
					440
				},
				{
					"Goblin Statue",
					441
				},
				{
					"Shield Statue",
					442
				},
				{
					"Bat Statue",
					443
				},
				{
					"Fish Statue",
					444
				},
				{
					"Bunny Statue",
					445
				},
				{
					"Skeleton Statue",
					446
				},
				{
					"Reaper Statue",
					447
				},
				{
					"Woman Statue",
					448
				},
				{
					"Imp Statue",
					449
				},
				{
					"Gargoyle Statue",
					450
				},
				{
					"Gloom Statue",
					451
				},
				{
					"Hornet Statue",
					452
				},
				{
					"Bomb Statue",
					453
				},
				{
					"Crab Statue",
					454
				},
				{
					"Hammer Statue",
					455
				},
				{
					"Potion Statue",
					456
				},
				{
					"Spear Statue",
					457
				},
				{
					"Cross Statue",
					458
				},
				{
					"Jellyfish Statue",
					459
				},
				{
					"Bow Statue",
					460
				},
				{
					"Boomerang Statue",
					461
				},
				{
					"Boot Statue",
					462
				},
				{
					"Chest Statue",
					463
				},
				{
					"Bird Statue",
					464
				},
				{
					"Axe Statue",
					465
				},
				{
					"Corrupt Statue",
					466
				},
				{
					"Tree Statue",
					467
				},
				{
					"Anvil Statue",
					468
				},
				{
					"Pickaxe Statue",
					469
				},
				{
					"Mushroom Statue",
					470
				},
				{
					"Eyeball Statue",
					471
				},
				{
					"Pillar Statue",
					472
				},
				{
					"Heart Statue",
					473
				},
				{
					"Pot Statue",
					474
				},
				{
					"Sunflower Statue",
					475
				},
				{
					"King Statue",
					476
				},
				{
					"Queen Statue",
					477
				},
				{
					"Piranha Statue",
					478
				},
				{
					"Planked Wall",
					479
				},
				{
					"Wooden Beam",
					480
				},
				{
					"Adamantite Repeater",
					481
				},
				{
					"Adamantite Sword",
					482
				},
				{
					"Cobalt Sword",
					483
				},
				{
					"Mythril Sword",
					484
				},
				{
					"Moon Charm",
					485
				},
				{
					"Ruler",
					486
				},
				{
					"Crystal Ball",
					487
				},
				{
					"Disco Ball",
					488
				},
				{
					"Sorcerer Emblem",
					489
				},
				{
					"Warrior Emblem",
					490
				},
				{
					"Ranger Emblem",
					491
				},
				{
					"Demon Wings",
					492
				},
				{
					"Angel Wings",
					493
				},
				{
					"Magical Harp",
					494
				},
				{
					"Rainbow Rod",
					495
				},
				{
					"Ice Rod",
					496
				},
				{
					"Neptune's Shell",
					497
				},
				{
					"Mannequin",
					498
				},
				{
					"Greater Healing Potion",
					499
				},
				{
					"Greater Mana Potion",
					500
				},
				{
					"Pixie Dust",
					501
				},
				{
					"Crystal Shard",
					502
				},
				{
					"Clown Hat",
					503
				},
				{
					"Clown Shirt",
					504
				},
				{
					"Clown Pants",
					505
				},
				{
					"Flamethrower",
					506
				},
				{
					"Bell",
					507
				},
				{
					"Harp",
					508
				},
				{
					"Red Wrench",
					509
				},
				{
					"Wire Cutter",
					510
				},
				{
					"Active Stone Block",
					511
				},
				{
					"Inactive Stone Block",
					512
				},
				{
					"Lever",
					513
				},
				{
					"Laser Rifle",
					514
				},
				{
					"Crystal Bullet",
					515
				},
				{
					"Holy Arrow",
					516
				},
				{
					"Magic Dagger",
					517
				},
				{
					"Crystal Storm",
					518
				},
				{
					"Cursed Flames",
					519
				},
				{
					"Soul of Light",
					520
				},
				{
					"Soul of Night",
					521
				},
				{
					"Cursed Flame",
					522
				},
				{
					"Cursed Torch",
					523
				},
				{
					"Adamantite Forge",
					524
				},
				{
					"Mythril Anvil",
					525
				},
				{
					"Unicorn Horn",
					526
				},
				{
					"Dark Shard",
					527
				},
				{
					"Light Shard",
					528
				},
				{
					"Red Pressure Plate",
					529
				},
				{
					"Wire",
					530
				},
				{
					"Spell Tome",
					531
				},
				{
					"Star Cloak",
					532
				},
				{
					"Megashark",
					533
				},
				{
					"Shotgun",
					534
				},
				{
					"Philosopher's Stone",
					535
				},
				{
					"Titan Glove",
					536
				},
				{
					"Cobalt Naginata",
					537
				},
				{
					"Switch",
					538
				},
				{
					"Dart Trap",
					539
				},
				{
					"Boulder",
					540
				},
				{
					"Green Pressure Plate",
					541
				},
				{
					"Gray Pressure Plate",
					542
				},
				{
					"Brown Pressure Plate",
					543
				},
				{
					"Mechanical Eye",
					544
				},
				{
					"Cursed Arrow",
					545
				},
				{
					"Cursed Bullet",
					546
				},
				{
					"Soul of Fright",
					547
				},
				{
					"Soul of Might",
					548
				},
				{
					"Soul of Sight",
					549
				},
				{
					"Gungnir",
					550
				},
				{
					"Hallowed Plate Mail",
					551
				},
				{
					"Hallowed Greaves",
					552
				},
				{
					"Hallowed Helmet",
					553
				},
				{
					"Cross Necklace",
					554
				},
				{
					"Mana Flower",
					555
				},
				{
					"Mechanical Worm",
					556
				},
				{
					"Mechanical Skull",
					557
				},
				{
					"Hallowed Headgear",
					558
				},
				{
					"Hallowed Mask",
					559
				},
				{
					"Slime Crown",
					560
				},
				{
					"Light Disc",
					561
				},
				{
					"Music Box (Overworld Day)",
					562
				},
				{
					"Music Box (Eerie)",
					563
				},
				{
					"Music Box (Night)",
					564
				},
				{
					"Music Box (Title)",
					565
				},
				{
					"Music Box (Underground)",
					566
				},
				{
					"Music Box (Boss 1)",
					567
				},
				{
					"Music Box (Jungle)",
					568
				},
				{
					"Music Box (Corruption)",
					569
				},
				{
					"Music Box (Underground Corruption)",
					570
				},
				{
					"Music Box (The Hallow)",
					571
				},
				{
					"Music Box (Boss 2)",
					572
				},
				{
					"Music Box (Underground Hallow)",
					573
				},
				{
					"Music Box (Boss 3)",
					574
				},
				{
					"Soul of Flight",
					575
				},
				{
					"Music Box",
					576
				},
				{
					"Demonite Brick",
					577
				},
				{
					"Hallowed Repeater",
					578
				},
				{
					"Drax",
					579
				},
				{
					"Explosives",
					580
				},
				{
					"Inlet Pump",
					581
				},
				{
					"Outlet Pump",
					582
				},
				{
					"1 Second Timer",
					583
				},
				{
					"3 Second Timer",
					584
				},
				{
					"5 Second Timer",
					585
				},
				{
					"Candy Cane Block",
					586
				},
				{
					"Candy Cane Wall",
					587
				},
				{
					"Santa Hat",
					588
				},
				{
					"Santa Shirt",
					589
				},
				{
					"Santa Pants",
					590
				},
				{
					"Green Candy Cane Block",
					591
				},
				{
					"Green Candy Cane Wall",
					592
				},
				{
					"Snow Block",
					593
				},
				{
					"Snow Brick",
					594
				},
				{
					"Snow Brick Wall",
					595
				},
				{
					"Blue Light",
					596
				},
				{
					"Red Light",
					597
				},
				{
					"Green Light",
					598
				},
				{
					"Blue Present",
					599
				},
				{
					"Green Present",
					600
				},
				{
					"Yellow Present",
					601
				},
				{
					"Snow Globe",
					602
				},
				{
					"Carrot",
					603
				},
				{
					"Yellow Phasesaber",
					3769
				},
				{
					"White Phasesaber",
					3768
				},
				{
					"Purple Phasesaber",
					3767
				},
				{
					"Green Phasesaber",
					3766
				},
				{
					"Red Phasesaber",
					3765
				},
				{
					"Blue Phasesaber",
					3764
				},
				{
					"Platinum Bow",
					3480
				},
				{
					"Platinum Hammer",
					3481
				},
				{
					"Platinum Axe",
					3482
				},
				{
					"Platinum Shortsword",
					3483
				},
				{
					"Platinum Broadsword",
					3484
				},
				{
					"Platinum Pickaxe",
					3485
				},
				{
					"Tungsten Bow",
					3486
				},
				{
					"Tungsten Hammer",
					3487
				},
				{
					"Tungsten Axe",
					3488
				},
				{
					"Tungsten Shortsword",
					3489
				},
				{
					"Tungsten Broadsword",
					3490
				},
				{
					"Tungsten Pickaxe",
					3491
				},
				{
					"Lead Bow",
					3492
				},
				{
					"Lead Hammer",
					3493
				},
				{
					"Lead Axe",
					3494
				},
				{
					"Lead Shortsword",
					3495
				},
				{
					"Lead Broadsword",
					3496
				},
				{
					"Lead Pickaxe",
					3497
				},
				{
					"Tin Bow",
					3498
				},
				{
					"Tin Hammer",
					3499
				},
				{
					"Tin Axe",
					3500
				},
				{
					"Tin Shortsword",
					3501
				},
				{
					"Tin Broadsword",
					3502
				},
				{
					"Tin Pickaxe",
					3503
				},
				{
					"Copper Bow",
					3504
				},
				{
					"Copper Hammer",
					3505
				},
				{
					"Copper Axe",
					3506
				},
				{
					"Copper Shortsword",
					3507
				},
				{
					"Copper Broadsword",
					3508
				},
				{
					"Copper Pickaxe",
					3509
				},
				{
					"Silver Bow",
					3510
				},
				{
					"Silver Hammer",
					3511
				},
				{
					"Silver Axe",
					3512
				},
				{
					"Silver Shortsword",
					3513
				},
				{
					"Silver Broadsword",
					3514
				},
				{
					"Silver Pickaxe",
					3515
				},
				{
					"Gold Bow",
					3516
				},
				{
					"Gold Hammer",
					3517
				},
				{
					"Gold Axe",
					3518
				},
				{
					"Gold Shortsword",
					3519
				},
				{
					"Gold Broadsword",
					3520
				},
				{
					"Gold Pickaxe",
					3521
				}
			};
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x0056C6FC File Offset: 0x0056A8FC
		public static short FromNetId(short id)
		{
			switch (id)
			{
			case -48:
				return 3480;
			case -47:
				return 3481;
			case -46:
				return 3482;
			case -45:
				return 3483;
			case -44:
				return 3484;
			case -43:
				return 3485;
			case -42:
				return 3486;
			case -41:
				return 3487;
			case -40:
				return 3488;
			case -39:
				return 3489;
			case -38:
				return 3490;
			case -37:
				return 3491;
			case -36:
				return 3492;
			case -35:
				return 3493;
			case -34:
				return 3494;
			case -33:
				return 3495;
			case -32:
				return 3496;
			case -31:
				return 3497;
			case -30:
				return 3498;
			case -29:
				return 3499;
			case -28:
				return 3500;
			case -27:
				return 3501;
			case -26:
				return 3502;
			case -25:
				return 3503;
			case -24:
				return 3769;
			case -23:
				return 3768;
			case -22:
				return 3767;
			case -21:
				return 3766;
			case -20:
				return 3765;
			case -19:
				return 3764;
			case -18:
				return 3504;
			case -17:
				return 3505;
			case -16:
				return 3506;
			case -15:
				return 3507;
			case -14:
				return 3508;
			case -13:
				return 3509;
			case -12:
				return 3510;
			case -11:
				return 3511;
			case -10:
				return 3512;
			case -9:
				return 3513;
			case -8:
				return 3514;
			case -7:
				return 3515;
			case -6:
				return 3516;
			case -5:
				return 3517;
			case -4:
				return 3518;
			case -3:
				return 3519;
			case -2:
				return 3520;
			case -1:
				return 3521;
			default:
				return id;
			}
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x0056C8F8 File Offset: 0x0056AAF8
		public static short FromLegacyName(string name, int release)
		{
			if (ItemID._legacyItemLookup == null)
			{
				ItemID._legacyItemLookup = ItemID.GenerateLegacyItemDictionary();
			}
			if (release <= 4)
			{
				if (name == "Cobalt Helmet")
				{
					name = "Jungle Hat";
				}
				else if (name == "Cobalt Breastplate")
				{
					name = "Jungle Shirt";
				}
				else if (name == "Cobalt Greaves")
				{
					name = "Jungle Pants";
				}
			}
			if (release <= 13 && name == "Jungle Rose")
			{
				name = "Jungle Spores";
			}
			if (release <= 20)
			{
				if (name == "Gills potion")
				{
					name = "Gills Potion";
				}
				else if (name == "Thorn Chakrum")
				{
					name = "Thorn Chakram";
				}
				else if (name == "Ball 'O Hurt")
				{
					name = "Ball O' Hurt";
				}
			}
			if (release <= 41 && name == "Iron Chain")
			{
				name = "Chain";
			}
			if (release <= 44 && name == "Orb of Light")
			{
				name = "Shadow Orb";
			}
			if (release <= 46)
			{
				if (name == "Black Dye")
				{
					name = "Black Thread";
				}
				if (name == "Green Dye")
				{
					name = "Green Thread";
				}
			}
			short result;
			if (ItemID._legacyItemLookup.TryGetValue(name, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x0400337D RID: 13181
		private static Dictionary<string, short> _legacyItemLookup;

		// Token: 0x0400337E RID: 13182
		public const short YellowPhasesaberOld = -24;

		// Token: 0x0400337F RID: 13183
		public const short WhitePhasesaberOld = -23;

		// Token: 0x04003380 RID: 13184
		public const short PurplePhasesaberOld = -22;

		// Token: 0x04003381 RID: 13185
		public const short GreenPhasesaberOld = -21;

		// Token: 0x04003382 RID: 13186
		public const short RedPhasesaberOld = -20;

		// Token: 0x04003383 RID: 13187
		public const short BluePhasesaberOld = -19;

		// Token: 0x04003384 RID: 13188
		public const short PlatinumBowOld = -48;

		// Token: 0x04003385 RID: 13189
		public const short PlatinumHammerOld = -47;

		// Token: 0x04003386 RID: 13190
		public const short PlatinumAxeOld = -46;

		// Token: 0x04003387 RID: 13191
		public const short PlatinumShortswordOld = -45;

		// Token: 0x04003388 RID: 13192
		public const short PlatinumBroadswordOld = -44;

		// Token: 0x04003389 RID: 13193
		public const short PlatinumPickaxeOld = -43;

		// Token: 0x0400338A RID: 13194
		public const short TungstenBowOld = -42;

		// Token: 0x0400338B RID: 13195
		public const short TungstenHammerOld = -41;

		// Token: 0x0400338C RID: 13196
		public const short TungstenAxeOld = -40;

		// Token: 0x0400338D RID: 13197
		public const short TungstenShortswordOld = -39;

		// Token: 0x0400338E RID: 13198
		public const short TungstenBroadswordOld = -38;

		// Token: 0x0400338F RID: 13199
		public const short TungstenPickaxeOld = -37;

		// Token: 0x04003390 RID: 13200
		public const short LeadBowOld = -36;

		// Token: 0x04003391 RID: 13201
		public const short LeadHammerOld = -35;

		// Token: 0x04003392 RID: 13202
		public const short LeadAxeOld = -34;

		// Token: 0x04003393 RID: 13203
		public const short LeadShortswordOld = -33;

		// Token: 0x04003394 RID: 13204
		public const short LeadBroadswordOld = -32;

		// Token: 0x04003395 RID: 13205
		public const short LeadPickaxeOld = -31;

		// Token: 0x04003396 RID: 13206
		public const short TinBowOld = -30;

		// Token: 0x04003397 RID: 13207
		public const short TinHammerOld = -29;

		// Token: 0x04003398 RID: 13208
		public const short TinAxeOld = -28;

		// Token: 0x04003399 RID: 13209
		public const short TinShortswordOld = -27;

		// Token: 0x0400339A RID: 13210
		public const short TinBroadswordOld = -26;

		// Token: 0x0400339B RID: 13211
		public const short TinPickaxeOld = -25;

		// Token: 0x0400339C RID: 13212
		public const short CopperBowOld = -18;

		// Token: 0x0400339D RID: 13213
		public const short CopperHammerOld = -17;

		// Token: 0x0400339E RID: 13214
		public const short CopperAxeOld = -16;

		// Token: 0x0400339F RID: 13215
		public const short CopperShortswordOld = -15;

		// Token: 0x040033A0 RID: 13216
		public const short CopperBroadswordOld = -14;

		// Token: 0x040033A1 RID: 13217
		public const short CopperPickaxeOld = -13;

		// Token: 0x040033A2 RID: 13218
		public const short SilverBowOld = -12;

		// Token: 0x040033A3 RID: 13219
		public const short SilverHammerOld = -11;

		// Token: 0x040033A4 RID: 13220
		public const short SilverAxeOld = -10;

		// Token: 0x040033A5 RID: 13221
		public const short SilverShortswordOld = -9;

		// Token: 0x040033A6 RID: 13222
		public const short SilverBroadswordOld = -8;

		// Token: 0x040033A7 RID: 13223
		public const short SilverPickaxeOld = -7;

		// Token: 0x040033A8 RID: 13224
		public const short GoldBowOld = -6;

		// Token: 0x040033A9 RID: 13225
		public const short GoldHammerOld = -5;

		// Token: 0x040033AA RID: 13226
		public const short GoldAxeOld = -4;

		// Token: 0x040033AB RID: 13227
		public const short GoldShortswordOld = -3;

		// Token: 0x040033AC RID: 13228
		public const short GoldBroadswordOld = -2;

		// Token: 0x040033AD RID: 13229
		public const short GoldPickaxeOld = -1;

		// Token: 0x040033AE RID: 13230
		public const short None = 0;

		// Token: 0x040033AF RID: 13231
		public const short IronPickaxe = 1;

		// Token: 0x040033B0 RID: 13232
		public const short DirtBlock = 2;

		// Token: 0x040033B1 RID: 13233
		public const short StoneBlock = 3;

		// Token: 0x040033B2 RID: 13234
		public const short IronBroadsword = 4;

		// Token: 0x040033B3 RID: 13235
		public const short Mushroom = 5;

		// Token: 0x040033B4 RID: 13236
		public const short IronShortsword = 6;

		// Token: 0x040033B5 RID: 13237
		public const short IronHammer = 7;

		// Token: 0x040033B6 RID: 13238
		public const short Torch = 8;

		// Token: 0x040033B7 RID: 13239
		public const short Wood = 9;

		// Token: 0x040033B8 RID: 13240
		public const short IronAxe = 10;

		// Token: 0x040033B9 RID: 13241
		public const short IronOre = 11;

		// Token: 0x040033BA RID: 13242
		public const short CopperOre = 12;

		// Token: 0x040033BB RID: 13243
		public const short GoldOre = 13;

		// Token: 0x040033BC RID: 13244
		public const short SilverOre = 14;

		// Token: 0x040033BD RID: 13245
		public const short CopperWatch = 15;

		// Token: 0x040033BE RID: 13246
		public const short SilverWatch = 16;

		// Token: 0x040033BF RID: 13247
		public const short GoldWatch = 17;

		// Token: 0x040033C0 RID: 13248
		public const short DepthMeter = 18;

		// Token: 0x040033C1 RID: 13249
		public const short GoldBar = 19;

		// Token: 0x040033C2 RID: 13250
		public const short CopperBar = 20;

		// Token: 0x040033C3 RID: 13251
		public const short SilverBar = 21;

		// Token: 0x040033C4 RID: 13252
		public const short IronBar = 22;

		// Token: 0x040033C5 RID: 13253
		public const short Gel = 23;

		// Token: 0x040033C6 RID: 13254
		public const short WoodenSword = 24;

		// Token: 0x040033C7 RID: 13255
		public const short WoodenDoor = 25;

		// Token: 0x040033C8 RID: 13256
		public const short StoneWall = 26;

		// Token: 0x040033C9 RID: 13257
		public const short Acorn = 27;

		// Token: 0x040033CA RID: 13258
		public const short LesserHealingPotion = 28;

		// Token: 0x040033CB RID: 13259
		public const short LifeCrystal = 29;

		// Token: 0x040033CC RID: 13260
		public const short DirtWall = 30;

		// Token: 0x040033CD RID: 13261
		public const short Bottle = 31;

		// Token: 0x040033CE RID: 13262
		public const short WoodenTable = 32;

		// Token: 0x040033CF RID: 13263
		public const short Furnace = 33;

		// Token: 0x040033D0 RID: 13264
		public const short WoodenChair = 34;

		// Token: 0x040033D1 RID: 13265
		public const short IronAnvil = 35;

		// Token: 0x040033D2 RID: 13266
		public const short WorkBench = 36;

		// Token: 0x040033D3 RID: 13267
		public const short Goggles = 37;

		// Token: 0x040033D4 RID: 13268
		public const short Lens = 38;

		// Token: 0x040033D5 RID: 13269
		public const short WoodenBow = 39;

		// Token: 0x040033D6 RID: 13270
		public const short WoodenArrow = 40;

		// Token: 0x040033D7 RID: 13271
		public const short FlamingArrow = 41;

		// Token: 0x040033D8 RID: 13272
		public const short Shuriken = 42;

		// Token: 0x040033D9 RID: 13273
		public const short SuspiciousLookingEye = 43;

		// Token: 0x040033DA RID: 13274
		public const short DemonBow = 44;

		// Token: 0x040033DB RID: 13275
		public const short WarAxeoftheNight = 45;

		// Token: 0x040033DC RID: 13276
		public const short LightsBane = 46;

		// Token: 0x040033DD RID: 13277
		public const short UnholyArrow = 47;

		// Token: 0x040033DE RID: 13278
		public const short Chest = 48;

		// Token: 0x040033DF RID: 13279
		public const short BandofRegeneration = 49;

		// Token: 0x040033E0 RID: 13280
		public const short MagicMirror = 50;

		// Token: 0x040033E1 RID: 13281
		public const short JestersArrow = 51;

		// Token: 0x040033E2 RID: 13282
		public const short AngelStatue = 52;

		// Token: 0x040033E3 RID: 13283
		public const short CloudinaBottle = 53;

		// Token: 0x040033E4 RID: 13284
		public const short HermesBoots = 54;

		// Token: 0x040033E5 RID: 13285
		public const short EnchantedBoomerang = 55;

		// Token: 0x040033E6 RID: 13286
		public const short DemoniteOre = 56;

		// Token: 0x040033E7 RID: 13287
		public const short DemoniteBar = 57;

		// Token: 0x040033E8 RID: 13288
		public const short Heart = 58;

		// Token: 0x040033E9 RID: 13289
		public const short CorruptSeeds = 59;

		// Token: 0x040033EA RID: 13290
		public const short VileMushroom = 60;

		// Token: 0x040033EB RID: 13291
		public const short EbonstoneBlock = 61;

		// Token: 0x040033EC RID: 13292
		public const short GrassSeeds = 62;

		// Token: 0x040033ED RID: 13293
		public const short Sunflower = 63;

		// Token: 0x040033EE RID: 13294
		public const short Vilethorn = 64;

		// Token: 0x040033EF RID: 13295
		public const short Starfury = 65;

		// Token: 0x040033F0 RID: 13296
		public const short PurificationPowder = 66;

		// Token: 0x040033F1 RID: 13297
		public const short VilePowder = 67;

		// Token: 0x040033F2 RID: 13298
		public const short RottenChunk = 68;

		// Token: 0x040033F3 RID: 13299
		public const short WormTooth = 69;

		// Token: 0x040033F4 RID: 13300
		public const short WormFood = 70;

		// Token: 0x040033F5 RID: 13301
		public const short CopperCoin = 71;

		// Token: 0x040033F6 RID: 13302
		public const short SilverCoin = 72;

		// Token: 0x040033F7 RID: 13303
		public const short GoldCoin = 73;

		// Token: 0x040033F8 RID: 13304
		public const short PlatinumCoin = 74;

		// Token: 0x040033F9 RID: 13305
		public const short FallenStar = 75;

		// Token: 0x040033FA RID: 13306
		public const short CopperGreaves = 76;

		// Token: 0x040033FB RID: 13307
		public const short IronGreaves = 77;

		// Token: 0x040033FC RID: 13308
		public const short SilverGreaves = 78;

		// Token: 0x040033FD RID: 13309
		public const short GoldGreaves = 79;

		// Token: 0x040033FE RID: 13310
		public const short CopperChainmail = 80;

		// Token: 0x040033FF RID: 13311
		public const short IronChainmail = 81;

		// Token: 0x04003400 RID: 13312
		public const short SilverChainmail = 82;

		// Token: 0x04003401 RID: 13313
		public const short GoldChainmail = 83;

		// Token: 0x04003402 RID: 13314
		public const short GrapplingHook = 84;

		// Token: 0x04003403 RID: 13315
		public const short Chain = 85;

		// Token: 0x04003404 RID: 13316
		public const short ShadowScale = 86;

		// Token: 0x04003405 RID: 13317
		public const short PiggyBank = 87;

		// Token: 0x04003406 RID: 13318
		public const short MiningHelmet = 88;

		// Token: 0x04003407 RID: 13319
		public const short CopperHelmet = 89;

		// Token: 0x04003408 RID: 13320
		public const short IronHelmet = 90;

		// Token: 0x04003409 RID: 13321
		public const short SilverHelmet = 91;

		// Token: 0x0400340A RID: 13322
		public const short GoldHelmet = 92;

		// Token: 0x0400340B RID: 13323
		public const short WoodWall = 93;

		// Token: 0x0400340C RID: 13324
		public const short WoodPlatform = 94;

		// Token: 0x0400340D RID: 13325
		public const short FlintlockPistol = 95;

		// Token: 0x0400340E RID: 13326
		public const short Musket = 96;

		// Token: 0x0400340F RID: 13327
		public const short MusketBall = 97;

		// Token: 0x04003410 RID: 13328
		public const short Minishark = 98;

		// Token: 0x04003411 RID: 13329
		public const short IronBow = 99;

		// Token: 0x04003412 RID: 13330
		public const short ShadowGreaves = 100;

		// Token: 0x04003413 RID: 13331
		public const short ShadowScalemail = 101;

		// Token: 0x04003414 RID: 13332
		public const short ShadowHelmet = 102;

		// Token: 0x04003415 RID: 13333
		public const short NightmarePickaxe = 103;

		// Token: 0x04003416 RID: 13334
		public const short TheBreaker = 104;

		// Token: 0x04003417 RID: 13335
		public const short Candle = 105;

		// Token: 0x04003418 RID: 13336
		public const short CopperChandelier = 106;

		// Token: 0x04003419 RID: 13337
		public const short SilverChandelier = 107;

		// Token: 0x0400341A RID: 13338
		public const short GoldChandelier = 108;

		// Token: 0x0400341B RID: 13339
		public const short ManaCrystal = 109;

		// Token: 0x0400341C RID: 13340
		public const short LesserManaPotion = 110;

		// Token: 0x0400341D RID: 13341
		public const short BandofStarpower = 111;

		// Token: 0x0400341E RID: 13342
		public const short FlowerofFire = 112;

		// Token: 0x0400341F RID: 13343
		public const short MagicMissile = 113;

		// Token: 0x04003420 RID: 13344
		public const short DirtRod = 114;

		// Token: 0x04003421 RID: 13345
		public const short ShadowOrb = 115;

		// Token: 0x04003422 RID: 13346
		public const short Meteorite = 116;

		// Token: 0x04003423 RID: 13347
		public const short MeteoriteBar = 117;

		// Token: 0x04003424 RID: 13348
		public const short Hook = 118;

		// Token: 0x04003425 RID: 13349
		public const short Flamarang = 119;

		// Token: 0x04003426 RID: 13350
		public const short MoltenFury = 120;

		// Token: 0x04003427 RID: 13351
		public const short FieryGreatsword = 121;

		// Token: 0x04003428 RID: 13352
		public const short MoltenPickaxe = 122;

		// Token: 0x04003429 RID: 13353
		public const short MeteorHelmet = 123;

		// Token: 0x0400342A RID: 13354
		public const short MeteorSuit = 124;

		// Token: 0x0400342B RID: 13355
		public const short MeteorLeggings = 125;

		// Token: 0x0400342C RID: 13356
		public const short BottledWater = 126;

		// Token: 0x0400342D RID: 13357
		public const short SpaceGun = 127;

		// Token: 0x0400342E RID: 13358
		public const short RocketBoots = 128;

		// Token: 0x0400342F RID: 13359
		public const short GrayBrick = 129;

		// Token: 0x04003430 RID: 13360
		public const short GrayBrickWall = 130;

		// Token: 0x04003431 RID: 13361
		public const short RedBrick = 131;

		// Token: 0x04003432 RID: 13362
		public const short RedBrickWall = 132;

		// Token: 0x04003433 RID: 13363
		public const short ClayBlock = 133;

		// Token: 0x04003434 RID: 13364
		public const short BlueBrick = 134;

		// Token: 0x04003435 RID: 13365
		public const short BlueBrickWall = 135;

		// Token: 0x04003436 RID: 13366
		public const short ChainLantern = 136;

		// Token: 0x04003437 RID: 13367
		public const short GreenBrick = 137;

		// Token: 0x04003438 RID: 13368
		public const short GreenBrickWall = 138;

		// Token: 0x04003439 RID: 13369
		public const short PinkBrick = 139;

		// Token: 0x0400343A RID: 13370
		public const short PinkBrickWall = 140;

		// Token: 0x0400343B RID: 13371
		public const short GoldBrick = 141;

		// Token: 0x0400343C RID: 13372
		public const short GoldBrickWall = 142;

		// Token: 0x0400343D RID: 13373
		public const short SilverBrick = 143;

		// Token: 0x0400343E RID: 13374
		public const short SilverBrickWall = 144;

		// Token: 0x0400343F RID: 13375
		public const short CopperBrick = 145;

		// Token: 0x04003440 RID: 13376
		public const short CopperBrickWall = 146;

		// Token: 0x04003441 RID: 13377
		public const short Spike = 147;

		// Token: 0x04003442 RID: 13378
		public const short WaterCandle = 148;

		// Token: 0x04003443 RID: 13379
		public const short Book = 149;

		// Token: 0x04003444 RID: 13380
		public const short Cobweb = 150;

		// Token: 0x04003445 RID: 13381
		public const short NecroHelmet = 151;

		// Token: 0x04003446 RID: 13382
		public const short NecroBreastplate = 152;

		// Token: 0x04003447 RID: 13383
		public const short NecroGreaves = 153;

		// Token: 0x04003448 RID: 13384
		public const short Bone = 154;

		// Token: 0x04003449 RID: 13385
		public const short Muramasa = 155;

		// Token: 0x0400344A RID: 13386
		public const short CobaltShield = 156;

		// Token: 0x0400344B RID: 13387
		public const short AquaScepter = 157;

		// Token: 0x0400344C RID: 13388
		public const short LuckyHorseshoe = 158;

		// Token: 0x0400344D RID: 13389
		public const short ShinyRedBalloon = 159;

		// Token: 0x0400344E RID: 13390
		public const short Harpoon = 160;

		// Token: 0x0400344F RID: 13391
		public const short SpikyBall = 161;

		// Token: 0x04003450 RID: 13392
		public const short BallOHurt = 162;

		// Token: 0x04003451 RID: 13393
		public const short BlueMoon = 163;

		// Token: 0x04003452 RID: 13394
		public const short Handgun = 164;

		// Token: 0x04003453 RID: 13395
		public const short WaterBolt = 165;

		// Token: 0x04003454 RID: 13396
		public const short Bomb = 166;

		// Token: 0x04003455 RID: 13397
		public const short Dynamite = 167;

		// Token: 0x04003456 RID: 13398
		public const short Grenade = 168;

		// Token: 0x04003457 RID: 13399
		public const short SandBlock = 169;

		// Token: 0x04003458 RID: 13400
		public const short Glass = 170;

		// Token: 0x04003459 RID: 13401
		public const short Sign = 171;

		// Token: 0x0400345A RID: 13402
		public const short AshBlock = 172;

		// Token: 0x0400345B RID: 13403
		public const short Obsidian = 173;

		// Token: 0x0400345C RID: 13404
		public const short Hellstone = 174;

		// Token: 0x0400345D RID: 13405
		public const short HellstoneBar = 175;

		// Token: 0x0400345E RID: 13406
		public const short MudBlock = 176;

		// Token: 0x0400345F RID: 13407
		public const short Sapphire = 177;

		// Token: 0x04003460 RID: 13408
		public const short Ruby = 178;

		// Token: 0x04003461 RID: 13409
		public const short Emerald = 179;

		// Token: 0x04003462 RID: 13410
		public const short Topaz = 180;

		// Token: 0x04003463 RID: 13411
		public const short Amethyst = 181;

		// Token: 0x04003464 RID: 13412
		public const short Diamond = 182;

		// Token: 0x04003465 RID: 13413
		public const short GlowingMushroom = 183;

		// Token: 0x04003466 RID: 13414
		public const short Star = 184;

		// Token: 0x04003467 RID: 13415
		public const short IvyWhip = 185;

		// Token: 0x04003468 RID: 13416
		public const short BreathingReed = 186;

		// Token: 0x04003469 RID: 13417
		public const short Flipper = 187;

		// Token: 0x0400346A RID: 13418
		public const short HealingPotion = 188;

		// Token: 0x0400346B RID: 13419
		public const short ManaPotion = 189;

		// Token: 0x0400346C RID: 13420
		public const short BladeofGrass = 190;

		// Token: 0x0400346D RID: 13421
		public const short ThornChakram = 191;

		// Token: 0x0400346E RID: 13422
		public const short ObsidianBrick = 192;

		// Token: 0x0400346F RID: 13423
		public const short ObsidianSkull = 193;

		// Token: 0x04003470 RID: 13424
		public const short MushroomGrassSeeds = 194;

		// Token: 0x04003471 RID: 13425
		public const short JungleGrassSeeds = 195;

		// Token: 0x04003472 RID: 13426
		public const short WoodenHammer = 196;

		// Token: 0x04003473 RID: 13427
		public const short StarCannon = 197;

		// Token: 0x04003474 RID: 13428
		public const short BluePhaseblade = 198;

		// Token: 0x04003475 RID: 13429
		public const short RedPhaseblade = 199;

		// Token: 0x04003476 RID: 13430
		public const short GreenPhaseblade = 200;

		// Token: 0x04003477 RID: 13431
		public const short PurplePhaseblade = 201;

		// Token: 0x04003478 RID: 13432
		public const short WhitePhaseblade = 202;

		// Token: 0x04003479 RID: 13433
		public const short YellowPhaseblade = 203;

		// Token: 0x0400347A RID: 13434
		public const short MeteorHamaxe = 204;

		// Token: 0x0400347B RID: 13435
		public const short EmptyBucket = 205;

		// Token: 0x0400347C RID: 13436
		public const short WaterBucket = 206;

		// Token: 0x0400347D RID: 13437
		public const short LavaBucket = 207;

		// Token: 0x0400347E RID: 13438
		public const short JungleRose = 208;

		// Token: 0x0400347F RID: 13439
		public const short Stinger = 209;

		// Token: 0x04003480 RID: 13440
		public const short Vine = 210;

		// Token: 0x04003481 RID: 13441
		public const short FeralClaws = 211;

		// Token: 0x04003482 RID: 13442
		public const short AnkletoftheWind = 212;

		// Token: 0x04003483 RID: 13443
		public const short StaffofRegrowth = 213;

		// Token: 0x04003484 RID: 13444
		public const short HellstoneBrick = 214;

		// Token: 0x04003485 RID: 13445
		public const short WhoopieCushion = 215;

		// Token: 0x04003486 RID: 13446
		public const short Shackle = 216;

		// Token: 0x04003487 RID: 13447
		public const short MoltenHamaxe = 217;

		// Token: 0x04003488 RID: 13448
		public const short Flamelash = 218;

		// Token: 0x04003489 RID: 13449
		public const short PhoenixBlaster = 219;

		// Token: 0x0400348A RID: 13450
		public const short Sunfury = 220;

		// Token: 0x0400348B RID: 13451
		public const short Hellforge = 221;

		// Token: 0x0400348C RID: 13452
		public const short ClayPot = 222;

		// Token: 0x0400348D RID: 13453
		public const short NaturesGift = 223;

		// Token: 0x0400348E RID: 13454
		public const short Bed = 224;

		// Token: 0x0400348F RID: 13455
		public const short Silk = 225;

		// Token: 0x04003490 RID: 13456
		public const short LesserRestorationPotion = 226;

		// Token: 0x04003491 RID: 13457
		public const short RestorationPotion = 227;

		// Token: 0x04003492 RID: 13458
		public const short JungleHat = 228;

		// Token: 0x04003493 RID: 13459
		public const short JungleShirt = 229;

		// Token: 0x04003494 RID: 13460
		public const short JunglePants = 230;

		// Token: 0x04003495 RID: 13461
		public const short MoltenHelmet = 231;

		// Token: 0x04003496 RID: 13462
		public const short MoltenBreastplate = 232;

		// Token: 0x04003497 RID: 13463
		public const short MoltenGreaves = 233;

		// Token: 0x04003498 RID: 13464
		public const short MeteorShot = 234;

		// Token: 0x04003499 RID: 13465
		public const short StickyBomb = 235;

		// Token: 0x0400349A RID: 13466
		public const short BlackLens = 236;

		// Token: 0x0400349B RID: 13467
		public const short Sunglasses = 237;

		// Token: 0x0400349C RID: 13468
		public const short WizardHat = 238;

		// Token: 0x0400349D RID: 13469
		public const short TopHat = 239;

		// Token: 0x0400349E RID: 13470
		public const short TuxedoShirt = 240;

		// Token: 0x0400349F RID: 13471
		public const short TuxedoPants = 241;

		// Token: 0x040034A0 RID: 13472
		public const short SummerHat = 242;

		// Token: 0x040034A1 RID: 13473
		public const short BunnyHood = 243;

		// Token: 0x040034A2 RID: 13474
		public const short PlumbersHat = 244;

		// Token: 0x040034A3 RID: 13475
		public const short PlumbersShirt = 245;

		// Token: 0x040034A4 RID: 13476
		public const short PlumbersPants = 246;

		// Token: 0x040034A5 RID: 13477
		public const short HerosHat = 247;

		// Token: 0x040034A6 RID: 13478
		public const short HerosShirt = 248;

		// Token: 0x040034A7 RID: 13479
		public const short HerosPants = 249;

		// Token: 0x040034A8 RID: 13480
		public const short FishBowl = 250;

		// Token: 0x040034A9 RID: 13481
		public const short ArchaeologistsHat = 251;

		// Token: 0x040034AA RID: 13482
		public const short ArchaeologistsJacket = 252;

		// Token: 0x040034AB RID: 13483
		public const short ArchaeologistsPants = 253;

		// Token: 0x040034AC RID: 13484
		public const short BlackThread = 254;

		// Token: 0x040034AD RID: 13485
		public const short GreenThread = 255;

		// Token: 0x040034AE RID: 13486
		public const short NinjaHood = 256;

		// Token: 0x040034AF RID: 13487
		public const short NinjaShirt = 257;

		// Token: 0x040034B0 RID: 13488
		public const short NinjaPants = 258;

		// Token: 0x040034B1 RID: 13489
		public const short Leather = 259;

		// Token: 0x040034B2 RID: 13490
		public const short RedHat = 260;

		// Token: 0x040034B3 RID: 13491
		public const short Goldfish = 261;

		// Token: 0x040034B4 RID: 13492
		public const short Robe = 262;

		// Token: 0x040034B5 RID: 13493
		public const short RobotHat = 263;

		// Token: 0x040034B6 RID: 13494
		public const short GoldCrown = 264;

		// Token: 0x040034B7 RID: 13495
		public const short HellfireArrow = 265;

		// Token: 0x040034B8 RID: 13496
		public const short Sandgun = 266;

		// Token: 0x040034B9 RID: 13497
		public const short GuideVoodooDoll = 267;

		// Token: 0x040034BA RID: 13498
		public const short DivingHelmet = 268;

		// Token: 0x040034BB RID: 13499
		public const short FamiliarShirt = 269;

		// Token: 0x040034BC RID: 13500
		public const short FamiliarPants = 270;

		// Token: 0x040034BD RID: 13501
		public const short FamiliarWig = 271;

		// Token: 0x040034BE RID: 13502
		public const short DemonScythe = 272;

		// Token: 0x040034BF RID: 13503
		public const short NightsEdge = 273;

		// Token: 0x040034C0 RID: 13504
		public const short DarkLance = 274;

		// Token: 0x040034C1 RID: 13505
		public const short Coral = 275;

		// Token: 0x040034C2 RID: 13506
		public const short Cactus = 276;

		// Token: 0x040034C3 RID: 13507
		public const short Trident = 277;

		// Token: 0x040034C4 RID: 13508
		public const short SilverBullet = 278;

		// Token: 0x040034C5 RID: 13509
		public const short ThrowingKnife = 279;

		// Token: 0x040034C6 RID: 13510
		public const short Spear = 280;

		// Token: 0x040034C7 RID: 13511
		public const short Blowpipe = 281;

		// Token: 0x040034C8 RID: 13512
		public const short Glowstick = 282;

		// Token: 0x040034C9 RID: 13513
		public const short Seed = 283;

		// Token: 0x040034CA RID: 13514
		public const short WoodenBoomerang = 284;

		// Token: 0x040034CB RID: 13515
		public const short Aglet = 285;

		// Token: 0x040034CC RID: 13516
		public const short StickyGlowstick = 286;

		// Token: 0x040034CD RID: 13517
		public const short PoisonedKnife = 287;

		// Token: 0x040034CE RID: 13518
		public const short ObsidianSkinPotion = 288;

		// Token: 0x040034CF RID: 13519
		public const short RegenerationPotion = 289;

		// Token: 0x040034D0 RID: 13520
		public const short SwiftnessPotion = 290;

		// Token: 0x040034D1 RID: 13521
		public const short GillsPotion = 291;

		// Token: 0x040034D2 RID: 13522
		public const short IronskinPotion = 292;

		// Token: 0x040034D3 RID: 13523
		public const short ManaRegenerationPotion = 293;

		// Token: 0x040034D4 RID: 13524
		public const short MagicPowerPotion = 294;

		// Token: 0x040034D5 RID: 13525
		public const short FeatherfallPotion = 295;

		// Token: 0x040034D6 RID: 13526
		public const short SpelunkerPotion = 296;

		// Token: 0x040034D7 RID: 13527
		public const short InvisibilityPotion = 297;

		// Token: 0x040034D8 RID: 13528
		public const short ShinePotion = 298;

		// Token: 0x040034D9 RID: 13529
		public const short NightOwlPotion = 299;

		// Token: 0x040034DA RID: 13530
		public const short BattlePotion = 300;

		// Token: 0x040034DB RID: 13531
		public const short ThornsPotion = 301;

		// Token: 0x040034DC RID: 13532
		public const short WaterWalkingPotion = 302;

		// Token: 0x040034DD RID: 13533
		public const short ArcheryPotion = 303;

		// Token: 0x040034DE RID: 13534
		public const short HunterPotion = 304;

		// Token: 0x040034DF RID: 13535
		public const short GravitationPotion = 305;

		// Token: 0x040034E0 RID: 13536
		public const short GoldChest = 306;

		// Token: 0x040034E1 RID: 13537
		public const short DaybloomSeeds = 307;

		// Token: 0x040034E2 RID: 13538
		public const short MoonglowSeeds = 308;

		// Token: 0x040034E3 RID: 13539
		public const short BlinkrootSeeds = 309;

		// Token: 0x040034E4 RID: 13540
		public const short DeathweedSeeds = 310;

		// Token: 0x040034E5 RID: 13541
		public const short WaterleafSeeds = 311;

		// Token: 0x040034E6 RID: 13542
		public const short FireblossomSeeds = 312;

		// Token: 0x040034E7 RID: 13543
		public const short Daybloom = 313;

		// Token: 0x040034E8 RID: 13544
		public const short Moonglow = 314;

		// Token: 0x040034E9 RID: 13545
		public const short Blinkroot = 315;

		// Token: 0x040034EA RID: 13546
		public const short Deathweed = 316;

		// Token: 0x040034EB RID: 13547
		public const short Waterleaf = 317;

		// Token: 0x040034EC RID: 13548
		public const short Fireblossom = 318;

		// Token: 0x040034ED RID: 13549
		public const short SharkFin = 319;

		// Token: 0x040034EE RID: 13550
		public const short Feather = 320;

		// Token: 0x040034EF RID: 13551
		public const short Tombstone = 321;

		// Token: 0x040034F0 RID: 13552
		public const short MimeMask = 322;

		// Token: 0x040034F1 RID: 13553
		public const short AntlionMandible = 323;

		// Token: 0x040034F2 RID: 13554
		public const short IllegalGunParts = 324;

		// Token: 0x040034F3 RID: 13555
		public const short TheDoctorsShirt = 325;

		// Token: 0x040034F4 RID: 13556
		public const short TheDoctorsPants = 326;

		// Token: 0x040034F5 RID: 13557
		public const short GoldenKey = 327;

		// Token: 0x040034F6 RID: 13558
		public const short ShadowChest = 328;

		// Token: 0x040034F7 RID: 13559
		public const short ShadowKey = 329;

		// Token: 0x040034F8 RID: 13560
		public const short ObsidianBrickWall = 330;

		// Token: 0x040034F9 RID: 13561
		public const short JungleSpores = 331;

		// Token: 0x040034FA RID: 13562
		public const short Loom = 332;

		// Token: 0x040034FB RID: 13563
		public const short Piano = 333;

		// Token: 0x040034FC RID: 13564
		public const short Dresser = 334;

		// Token: 0x040034FD RID: 13565
		public const short Bench = 335;

		// Token: 0x040034FE RID: 13566
		public const short Bathtub = 336;

		// Token: 0x040034FF RID: 13567
		public const short RedBanner = 337;

		// Token: 0x04003500 RID: 13568
		public const short GreenBanner = 338;

		// Token: 0x04003501 RID: 13569
		public const short BlueBanner = 339;

		// Token: 0x04003502 RID: 13570
		public const short YellowBanner = 340;

		// Token: 0x04003503 RID: 13571
		public const short LampPost = 341;

		// Token: 0x04003504 RID: 13572
		public const short TikiTorch = 342;

		// Token: 0x04003505 RID: 13573
		public const short Barrel = 343;

		// Token: 0x04003506 RID: 13574
		public const short ChineseLantern = 344;

		// Token: 0x04003507 RID: 13575
		public const short CookingPot = 345;

		// Token: 0x04003508 RID: 13576
		public const short Safe = 346;

		// Token: 0x04003509 RID: 13577
		public const short SkullLantern = 347;

		// Token: 0x0400350A RID: 13578
		public const short TrashCan = 348;

		// Token: 0x0400350B RID: 13579
		public const short Candelabra = 349;

		// Token: 0x0400350C RID: 13580
		public const short PinkVase = 350;

		// Token: 0x0400350D RID: 13581
		public const short Mug = 351;

		// Token: 0x0400350E RID: 13582
		public const short Keg = 352;

		// Token: 0x0400350F RID: 13583
		public const short Ale = 353;

		// Token: 0x04003510 RID: 13584
		public const short Bookcase = 354;

		// Token: 0x04003511 RID: 13585
		public const short Throne = 355;

		// Token: 0x04003512 RID: 13586
		public const short Bowl = 356;

		// Token: 0x04003513 RID: 13587
		public const short BowlofSoup = 357;

		// Token: 0x04003514 RID: 13588
		public const short Toilet = 358;

		// Token: 0x04003515 RID: 13589
		public const short GrandfatherClock = 359;

		// Token: 0x04003516 RID: 13590
		public const short ArmorStatue = 360;

		// Token: 0x04003517 RID: 13591
		public const short GoblinBattleStandard = 361;

		// Token: 0x04003518 RID: 13592
		public const short TatteredCloth = 362;

		// Token: 0x04003519 RID: 13593
		public const short Sawmill = 363;

		// Token: 0x0400351A RID: 13594
		public const short CobaltOre = 364;

		// Token: 0x0400351B RID: 13595
		public const short MythrilOre = 365;

		// Token: 0x0400351C RID: 13596
		public const short AdamantiteOre = 366;

		// Token: 0x0400351D RID: 13597
		public const short Pwnhammer = 367;

		// Token: 0x0400351E RID: 13598
		public const short Excalibur = 368;

		// Token: 0x0400351F RID: 13599
		public const short HallowedSeeds = 369;

		// Token: 0x04003520 RID: 13600
		public const short EbonsandBlock = 370;

		// Token: 0x04003521 RID: 13601
		public const short CobaltHat = 371;

		// Token: 0x04003522 RID: 13602
		public const short CobaltHelmet = 372;

		// Token: 0x04003523 RID: 13603
		public const short CobaltMask = 373;

		// Token: 0x04003524 RID: 13604
		public const short CobaltBreastplate = 374;

		// Token: 0x04003525 RID: 13605
		public const short CobaltLeggings = 375;

		// Token: 0x04003526 RID: 13606
		public const short MythrilHood = 376;

		// Token: 0x04003527 RID: 13607
		public const short MythrilHelmet = 377;

		// Token: 0x04003528 RID: 13608
		public const short MythrilHat = 378;

		// Token: 0x04003529 RID: 13609
		public const short MythrilChainmail = 379;

		// Token: 0x0400352A RID: 13610
		public const short MythrilGreaves = 380;

		// Token: 0x0400352B RID: 13611
		public const short CobaltBar = 381;

		// Token: 0x0400352C RID: 13612
		public const short MythrilBar = 382;

		// Token: 0x0400352D RID: 13613
		public const short CobaltChainsaw = 383;

		// Token: 0x0400352E RID: 13614
		public const short MythrilChainsaw = 384;

		// Token: 0x0400352F RID: 13615
		public const short CobaltDrill = 385;

		// Token: 0x04003530 RID: 13616
		public const short MythrilDrill = 386;

		// Token: 0x04003531 RID: 13617
		public const short AdamantiteChainsaw = 387;

		// Token: 0x04003532 RID: 13618
		public const short AdamantiteDrill = 388;

		// Token: 0x04003533 RID: 13619
		public const short DaoofPow = 389;

		// Token: 0x04003534 RID: 13620
		public const short MythrilHalberd = 390;

		// Token: 0x04003535 RID: 13621
		public const short AdamantiteBar = 391;

		// Token: 0x04003536 RID: 13622
		public const short GlassWall = 392;

		// Token: 0x04003537 RID: 13623
		public const short Compass = 393;

		// Token: 0x04003538 RID: 13624
		public const short DivingGear = 394;

		// Token: 0x04003539 RID: 13625
		public const short GPS = 395;

		// Token: 0x0400353A RID: 13626
		public const short ObsidianHorseshoe = 396;

		// Token: 0x0400353B RID: 13627
		public const short ObsidianShield = 397;

		// Token: 0x0400353C RID: 13628
		public const short TinkerersWorkshop = 398;

		// Token: 0x0400353D RID: 13629
		public const short CloudinaBalloon = 399;

		// Token: 0x0400353E RID: 13630
		public const short AdamantiteHeadgear = 400;

		// Token: 0x0400353F RID: 13631
		public const short AdamantiteHelmet = 401;

		// Token: 0x04003540 RID: 13632
		public const short AdamantiteMask = 402;

		// Token: 0x04003541 RID: 13633
		public const short AdamantiteBreastplate = 403;

		// Token: 0x04003542 RID: 13634
		public const short AdamantiteLeggings = 404;

		// Token: 0x04003543 RID: 13635
		public const short SpectreBoots = 405;

		// Token: 0x04003544 RID: 13636
		public const short AdamantiteGlaive = 406;

		// Token: 0x04003545 RID: 13637
		public const short Toolbelt = 407;

		// Token: 0x04003546 RID: 13638
		public const short PearlsandBlock = 408;

		// Token: 0x04003547 RID: 13639
		public const short PearlstoneBlock = 409;

		// Token: 0x04003548 RID: 13640
		public const short MiningShirt = 410;

		// Token: 0x04003549 RID: 13641
		public const short MiningPants = 411;

		// Token: 0x0400354A RID: 13642
		public const short PearlstoneBrick = 412;

		// Token: 0x0400354B RID: 13643
		public const short IridescentBrick = 413;

		// Token: 0x0400354C RID: 13644
		public const short MudstoneBlock = 414;

		// Token: 0x0400354D RID: 13645
		public const short CobaltBrick = 415;

		// Token: 0x0400354E RID: 13646
		public const short MythrilBrick = 416;

		// Token: 0x0400354F RID: 13647
		public const short PearlstoneBrickWall = 417;

		// Token: 0x04003550 RID: 13648
		public const short IridescentBrickWall = 418;

		// Token: 0x04003551 RID: 13649
		public const short MudstoneBrickWall = 419;

		// Token: 0x04003552 RID: 13650
		public const short CobaltBrickWall = 420;

		// Token: 0x04003553 RID: 13651
		public const short MythrilBrickWall = 421;

		// Token: 0x04003554 RID: 13652
		public const short HolyWater = 422;

		// Token: 0x04003555 RID: 13653
		public const short UnholyWater = 423;

		// Token: 0x04003556 RID: 13654
		public const short SiltBlock = 424;

		// Token: 0x04003557 RID: 13655
		public const short FairyBell = 425;

		// Token: 0x04003558 RID: 13656
		public const short BreakerBlade = 426;

		// Token: 0x04003559 RID: 13657
		public const short BlueTorch = 427;

		// Token: 0x0400355A RID: 13658
		public const short RedTorch = 428;

		// Token: 0x0400355B RID: 13659
		public const short GreenTorch = 429;

		// Token: 0x0400355C RID: 13660
		public const short PurpleTorch = 430;

		// Token: 0x0400355D RID: 13661
		public const short WhiteTorch = 431;

		// Token: 0x0400355E RID: 13662
		public const short YellowTorch = 432;

		// Token: 0x0400355F RID: 13663
		public const short DemonTorch = 433;

		// Token: 0x04003560 RID: 13664
		public const short ClockworkAssaultRifle = 434;

		// Token: 0x04003561 RID: 13665
		public const short CobaltRepeater = 435;

		// Token: 0x04003562 RID: 13666
		public const short MythrilRepeater = 436;

		// Token: 0x04003563 RID: 13667
		public const short DualHook = 437;

		// Token: 0x04003564 RID: 13668
		public const short StarStatue = 438;

		// Token: 0x04003565 RID: 13669
		public const short SwordStatue = 439;

		// Token: 0x04003566 RID: 13670
		public const short SlimeStatue = 440;

		// Token: 0x04003567 RID: 13671
		public const short GoblinStatue = 441;

		// Token: 0x04003568 RID: 13672
		public const short ShieldStatue = 442;

		// Token: 0x04003569 RID: 13673
		public const short BatStatue = 443;

		// Token: 0x0400356A RID: 13674
		public const short FishStatue = 444;

		// Token: 0x0400356B RID: 13675
		public const short BunnyStatue = 445;

		// Token: 0x0400356C RID: 13676
		public const short SkeletonStatue = 446;

		// Token: 0x0400356D RID: 13677
		public const short ReaperStatue = 447;

		// Token: 0x0400356E RID: 13678
		public const short WomanStatue = 448;

		// Token: 0x0400356F RID: 13679
		public const short ImpStatue = 449;

		// Token: 0x04003570 RID: 13680
		public const short GargoyleStatue = 450;

		// Token: 0x04003571 RID: 13681
		public const short GloomStatue = 451;

		// Token: 0x04003572 RID: 13682
		public const short HornetStatue = 452;

		// Token: 0x04003573 RID: 13683
		public const short BombStatue = 453;

		// Token: 0x04003574 RID: 13684
		public const short CrabStatue = 454;

		// Token: 0x04003575 RID: 13685
		public const short HammerStatue = 455;

		// Token: 0x04003576 RID: 13686
		public const short PotionStatue = 456;

		// Token: 0x04003577 RID: 13687
		public const short SpearStatue = 457;

		// Token: 0x04003578 RID: 13688
		public const short CrossStatue = 458;

		// Token: 0x04003579 RID: 13689
		public const short JellyfishStatue = 459;

		// Token: 0x0400357A RID: 13690
		public const short BowStatue = 460;

		// Token: 0x0400357B RID: 13691
		public const short BoomerangStatue = 461;

		// Token: 0x0400357C RID: 13692
		public const short BootStatue = 462;

		// Token: 0x0400357D RID: 13693
		public const short ChestStatue = 463;

		// Token: 0x0400357E RID: 13694
		public const short BirdStatue = 464;

		// Token: 0x0400357F RID: 13695
		public const short AxeStatue = 465;

		// Token: 0x04003580 RID: 13696
		public const short CorruptStatue = 466;

		// Token: 0x04003581 RID: 13697
		public const short TreeStatue = 467;

		// Token: 0x04003582 RID: 13698
		public const short AnvilStatue = 468;

		// Token: 0x04003583 RID: 13699
		public const short PickaxeStatue = 469;

		// Token: 0x04003584 RID: 13700
		public const short MushroomStatue = 470;

		// Token: 0x04003585 RID: 13701
		public const short EyeballStatue = 471;

		// Token: 0x04003586 RID: 13702
		public const short PillarStatue = 472;

		// Token: 0x04003587 RID: 13703
		public const short HeartStatue = 473;

		// Token: 0x04003588 RID: 13704
		public const short PotStatue = 474;

		// Token: 0x04003589 RID: 13705
		public const short SunflowerStatue = 475;

		// Token: 0x0400358A RID: 13706
		public const short KingStatue = 476;

		// Token: 0x0400358B RID: 13707
		public const short QueenStatue = 477;

		// Token: 0x0400358C RID: 13708
		public const short PiranhaStatue = 478;

		// Token: 0x0400358D RID: 13709
		public const short PlankedWall = 479;

		// Token: 0x0400358E RID: 13710
		public const short WoodenBeam = 480;

		// Token: 0x0400358F RID: 13711
		public const short AdamantiteRepeater = 481;

		// Token: 0x04003590 RID: 13712
		public const short AdamantiteSword = 482;

		// Token: 0x04003591 RID: 13713
		public const short CobaltSword = 483;

		// Token: 0x04003592 RID: 13714
		public const short MythrilSword = 484;

		// Token: 0x04003593 RID: 13715
		public const short MoonCharm = 485;

		// Token: 0x04003594 RID: 13716
		public const short Ruler = 486;

		// Token: 0x04003595 RID: 13717
		public const short CrystalBall = 487;

		// Token: 0x04003596 RID: 13718
		public const short DiscoBall = 488;

		// Token: 0x04003597 RID: 13719
		public const short SorcererEmblem = 489;

		// Token: 0x04003598 RID: 13720
		public const short WarriorEmblem = 490;

		// Token: 0x04003599 RID: 13721
		public const short RangerEmblem = 491;

		// Token: 0x0400359A RID: 13722
		public const short DemonWings = 492;

		// Token: 0x0400359B RID: 13723
		public const short AngelWings = 493;

		// Token: 0x0400359C RID: 13724
		public const short MagicalHarp = 494;

		// Token: 0x0400359D RID: 13725
		public const short RainbowRod = 495;

		// Token: 0x0400359E RID: 13726
		public const short IceRod = 496;

		// Token: 0x0400359F RID: 13727
		public const short NeptunesShell = 497;

		// Token: 0x040035A0 RID: 13728
		public const short Mannequin = 498;

		// Token: 0x040035A1 RID: 13729
		public const short GreaterHealingPotion = 499;

		// Token: 0x040035A2 RID: 13730
		public const short GreaterManaPotion = 500;

		// Token: 0x040035A3 RID: 13731
		public const short PixieDust = 501;

		// Token: 0x040035A4 RID: 13732
		public const short CrystalShard = 502;

		// Token: 0x040035A5 RID: 13733
		public const short ClownHat = 503;

		// Token: 0x040035A6 RID: 13734
		public const short ClownShirt = 504;

		// Token: 0x040035A7 RID: 13735
		public const short ClownPants = 505;

		// Token: 0x040035A8 RID: 13736
		public const short Flamethrower = 506;

		// Token: 0x040035A9 RID: 13737
		public const short Bell = 507;

		// Token: 0x040035AA RID: 13738
		public const short Harp = 508;

		// Token: 0x040035AB RID: 13739
		public const short Wrench = 509;

		// Token: 0x040035AC RID: 13740
		public const short WireCutter = 510;

		// Token: 0x040035AD RID: 13741
		public const short ActiveStoneBlock = 511;

		// Token: 0x040035AE RID: 13742
		public const short InactiveStoneBlock = 512;

		// Token: 0x040035AF RID: 13743
		public const short Lever = 513;

		// Token: 0x040035B0 RID: 13744
		public const short LaserRifle = 514;

		// Token: 0x040035B1 RID: 13745
		public const short CrystalBullet = 515;

		// Token: 0x040035B2 RID: 13746
		public const short HolyArrow = 516;

		// Token: 0x040035B3 RID: 13747
		public const short MagicDagger = 517;

		// Token: 0x040035B4 RID: 13748
		public const short CrystalStorm = 518;

		// Token: 0x040035B5 RID: 13749
		public const short CursedFlames = 519;

		// Token: 0x040035B6 RID: 13750
		public const short SoulofLight = 520;

		// Token: 0x040035B7 RID: 13751
		public const short SoulofNight = 521;

		// Token: 0x040035B8 RID: 13752
		public const short CursedFlame = 522;

		// Token: 0x040035B9 RID: 13753
		public const short CursedTorch = 523;

		// Token: 0x040035BA RID: 13754
		public const short AdamantiteForge = 524;

		// Token: 0x040035BB RID: 13755
		public const short MythrilAnvil = 525;

		// Token: 0x040035BC RID: 13756
		public const short UnicornHorn = 526;

		// Token: 0x040035BD RID: 13757
		public const short DarkShard = 527;

		// Token: 0x040035BE RID: 13758
		public const short LightShard = 528;

		// Token: 0x040035BF RID: 13759
		public const short RedPressurePlate = 529;

		// Token: 0x040035C0 RID: 13760
		public const short Wire = 530;

		// Token: 0x040035C1 RID: 13761
		public const short SpellTome = 531;

		// Token: 0x040035C2 RID: 13762
		public const short StarCloak = 532;

		// Token: 0x040035C3 RID: 13763
		public const short Megashark = 533;

		// Token: 0x040035C4 RID: 13764
		public const short Shotgun = 534;

		// Token: 0x040035C5 RID: 13765
		public const short PhilosophersStone = 535;

		// Token: 0x040035C6 RID: 13766
		public const short TitanGlove = 536;

		// Token: 0x040035C7 RID: 13767
		public const short CobaltNaginata = 537;

		// Token: 0x040035C8 RID: 13768
		public const short Switch = 538;

		// Token: 0x040035C9 RID: 13769
		public const short DartTrap = 539;

		// Token: 0x040035CA RID: 13770
		public const short Boulder = 540;

		// Token: 0x040035CB RID: 13771
		public const short GreenPressurePlate = 541;

		// Token: 0x040035CC RID: 13772
		public const short GrayPressurePlate = 542;

		// Token: 0x040035CD RID: 13773
		public const short BrownPressurePlate = 543;

		// Token: 0x040035CE RID: 13774
		public const short MechanicalEye = 544;

		// Token: 0x040035CF RID: 13775
		public const short CursedArrow = 545;

		// Token: 0x040035D0 RID: 13776
		public const short CursedBullet = 546;

		// Token: 0x040035D1 RID: 13777
		public const short SoulofFright = 547;

		// Token: 0x040035D2 RID: 13778
		public const short SoulofMight = 548;

		// Token: 0x040035D3 RID: 13779
		public const short SoulofSight = 549;

		// Token: 0x040035D4 RID: 13780
		public const short Gungnir = 550;

		// Token: 0x040035D5 RID: 13781
		public const short HallowedPlateMail = 551;

		// Token: 0x040035D6 RID: 13782
		public const short HallowedGreaves = 552;

		// Token: 0x040035D7 RID: 13783
		public const short HallowedHelmet = 553;

		// Token: 0x040035D8 RID: 13784
		public const short CrossNecklace = 554;

		// Token: 0x040035D9 RID: 13785
		public const short ManaFlower = 555;

		// Token: 0x040035DA RID: 13786
		public const short MechanicalWorm = 556;

		// Token: 0x040035DB RID: 13787
		public const short MechanicalSkull = 557;

		// Token: 0x040035DC RID: 13788
		public const short HallowedHeadgear = 558;

		// Token: 0x040035DD RID: 13789
		public const short HallowedMask = 559;

		// Token: 0x040035DE RID: 13790
		public const short SlimeCrown = 560;

		// Token: 0x040035DF RID: 13791
		public const short LightDisc = 561;

		// Token: 0x040035E0 RID: 13792
		public const short MusicBoxOverworldDay = 562;

		// Token: 0x040035E1 RID: 13793
		public const short MusicBoxEerie = 563;

		// Token: 0x040035E2 RID: 13794
		public const short MusicBoxNight = 564;

		// Token: 0x040035E3 RID: 13795
		public const short MusicBoxTitle = 565;

		// Token: 0x040035E4 RID: 13796
		public const short MusicBoxUnderground = 566;

		// Token: 0x040035E5 RID: 13797
		public const short MusicBoxBoss1 = 567;

		// Token: 0x040035E6 RID: 13798
		public const short MusicBoxJungle = 568;

		// Token: 0x040035E7 RID: 13799
		public const short MusicBoxCorruption = 569;

		// Token: 0x040035E8 RID: 13800
		public const short MusicBoxUndergroundCorruption = 570;

		// Token: 0x040035E9 RID: 13801
		public const short MusicBoxTheHallow = 571;

		// Token: 0x040035EA RID: 13802
		public const short MusicBoxBoss2 = 572;

		// Token: 0x040035EB RID: 13803
		public const short MusicBoxUndergroundHallow = 573;

		// Token: 0x040035EC RID: 13804
		public const short MusicBoxBoss3 = 574;

		// Token: 0x040035ED RID: 13805
		public const short SoulofFlight = 575;

		// Token: 0x040035EE RID: 13806
		public const short MusicBox = 576;

		// Token: 0x040035EF RID: 13807
		public const short DemoniteBrick = 577;

		// Token: 0x040035F0 RID: 13808
		public const short HallowedRepeater = 578;

		// Token: 0x040035F1 RID: 13809
		public const short Drax = 579;

		// Token: 0x040035F2 RID: 13810
		public const short Explosives = 580;

		// Token: 0x040035F3 RID: 13811
		public const short InletPump = 581;

		// Token: 0x040035F4 RID: 13812
		public const short OutletPump = 582;

		// Token: 0x040035F5 RID: 13813
		public const short Timer1Second = 583;

		// Token: 0x040035F6 RID: 13814
		public const short Timer3Second = 584;

		// Token: 0x040035F7 RID: 13815
		public const short Timer5Second = 585;

		// Token: 0x040035F8 RID: 13816
		public const short CandyCaneBlock = 586;

		// Token: 0x040035F9 RID: 13817
		public const short CandyCaneWall = 587;

		// Token: 0x040035FA RID: 13818
		public const short SantaHat = 588;

		// Token: 0x040035FB RID: 13819
		public const short SantaShirt = 589;

		// Token: 0x040035FC RID: 13820
		public const short SantaPants = 590;

		// Token: 0x040035FD RID: 13821
		public const short GreenCandyCaneBlock = 591;

		// Token: 0x040035FE RID: 13822
		public const short GreenCandyCaneWall = 592;

		// Token: 0x040035FF RID: 13823
		public const short SnowBlock = 593;

		// Token: 0x04003600 RID: 13824
		public const short SnowBrick = 594;

		// Token: 0x04003601 RID: 13825
		public const short SnowBrickWall = 595;

		// Token: 0x04003602 RID: 13826
		public const short BlueLight = 596;

		// Token: 0x04003603 RID: 13827
		public const short RedLight = 597;

		// Token: 0x04003604 RID: 13828
		public const short GreenLight = 598;

		// Token: 0x04003605 RID: 13829
		public const short BluePresent = 599;

		// Token: 0x04003606 RID: 13830
		public const short GreenPresent = 600;

		// Token: 0x04003607 RID: 13831
		public const short YellowPresent = 601;

		// Token: 0x04003608 RID: 13832
		public const short SnowGlobe = 602;

		// Token: 0x04003609 RID: 13833
		public const short Carrot = 603;

		// Token: 0x0400360A RID: 13834
		public const short AdamantiteBeam = 604;

		// Token: 0x0400360B RID: 13835
		public const short AdamantiteBeamWall = 605;

		// Token: 0x0400360C RID: 13836
		public const short DemoniteBrickWall = 606;

		// Token: 0x0400360D RID: 13837
		public const short SandstoneBrick = 607;

		// Token: 0x0400360E RID: 13838
		public const short SandstoneBrickWall = 608;

		// Token: 0x0400360F RID: 13839
		public const short EbonstoneBrick = 609;

		// Token: 0x04003610 RID: 13840
		public const short EbonstoneBrickWall = 610;

		// Token: 0x04003611 RID: 13841
		public const short RedStucco = 611;

		// Token: 0x04003612 RID: 13842
		public const short YellowStucco = 612;

		// Token: 0x04003613 RID: 13843
		public const short GreenStucco = 613;

		// Token: 0x04003614 RID: 13844
		public const short GrayStucco = 614;

		// Token: 0x04003615 RID: 13845
		public const short RedStuccoWall = 615;

		// Token: 0x04003616 RID: 13846
		public const short YellowStuccoWall = 616;

		// Token: 0x04003617 RID: 13847
		public const short GreenStuccoWall = 617;

		// Token: 0x04003618 RID: 13848
		public const short GrayStuccoWall = 618;

		// Token: 0x04003619 RID: 13849
		public const short Ebonwood = 619;

		// Token: 0x0400361A RID: 13850
		public const short RichMahogany = 620;

		// Token: 0x0400361B RID: 13851
		public const short Pearlwood = 621;

		// Token: 0x0400361C RID: 13852
		public const short EbonwoodWall = 622;

		// Token: 0x0400361D RID: 13853
		public const short RichMahoganyWall = 623;

		// Token: 0x0400361E RID: 13854
		public const short PearlwoodWall = 624;

		// Token: 0x0400361F RID: 13855
		public const short EbonwoodChest = 625;

		// Token: 0x04003620 RID: 13856
		public const short RichMahoganyChest = 626;

		// Token: 0x04003621 RID: 13857
		public const short PearlwoodChest = 627;

		// Token: 0x04003622 RID: 13858
		public const short EbonwoodChair = 628;

		// Token: 0x04003623 RID: 13859
		public const short RichMahoganyChair = 629;

		// Token: 0x04003624 RID: 13860
		public const short PearlwoodChair = 630;

		// Token: 0x04003625 RID: 13861
		public const short EbonwoodPlatform = 631;

		// Token: 0x04003626 RID: 13862
		public const short RichMahoganyPlatform = 632;

		// Token: 0x04003627 RID: 13863
		public const short PearlwoodPlatform = 633;

		// Token: 0x04003628 RID: 13864
		public const short BonePlatform = 634;

		// Token: 0x04003629 RID: 13865
		public const short EbonwoodWorkBench = 635;

		// Token: 0x0400362A RID: 13866
		public const short RichMahoganyWorkBench = 636;

		// Token: 0x0400362B RID: 13867
		public const short PearlwoodWorkBench = 637;

		// Token: 0x0400362C RID: 13868
		public const short EbonwoodTable = 638;

		// Token: 0x0400362D RID: 13869
		public const short RichMahoganyTable = 639;

		// Token: 0x0400362E RID: 13870
		public const short PearlwoodTable = 640;

		// Token: 0x0400362F RID: 13871
		public const short EbonwoodPiano = 641;

		// Token: 0x04003630 RID: 13872
		public const short RichMahoganyPiano = 642;

		// Token: 0x04003631 RID: 13873
		public const short PearlwoodPiano = 643;

		// Token: 0x04003632 RID: 13874
		public const short EbonwoodBed = 644;

		// Token: 0x04003633 RID: 13875
		public const short RichMahoganyBed = 645;

		// Token: 0x04003634 RID: 13876
		public const short PearlwoodBed = 646;

		// Token: 0x04003635 RID: 13877
		public const short EbonwoodDresser = 647;

		// Token: 0x04003636 RID: 13878
		public const short RichMahoganyDresser = 648;

		// Token: 0x04003637 RID: 13879
		public const short PearlwoodDresser = 649;

		// Token: 0x04003638 RID: 13880
		public const short EbonwoodDoor = 650;

		// Token: 0x04003639 RID: 13881
		public const short RichMahoganyDoor = 651;

		// Token: 0x0400363A RID: 13882
		public const short PearlwoodDoor = 652;

		// Token: 0x0400363B RID: 13883
		public const short EbonwoodSword = 653;

		// Token: 0x0400363C RID: 13884
		public const short EbonwoodHammer = 654;

		// Token: 0x0400363D RID: 13885
		public const short EbonwoodBow = 655;

		// Token: 0x0400363E RID: 13886
		public const short RichMahoganySword = 656;

		// Token: 0x0400363F RID: 13887
		public const short RichMahoganyHammer = 657;

		// Token: 0x04003640 RID: 13888
		public const short RichMahoganyBow = 658;

		// Token: 0x04003641 RID: 13889
		public const short PearlwoodSword = 659;

		// Token: 0x04003642 RID: 13890
		public const short PearlwoodHammer = 660;

		// Token: 0x04003643 RID: 13891
		public const short PearlwoodBow = 661;

		// Token: 0x04003644 RID: 13892
		public const short RainbowBrick = 662;

		// Token: 0x04003645 RID: 13893
		public const short RainbowBrickWall = 663;

		// Token: 0x04003646 RID: 13894
		public const short IceBlock = 664;

		// Token: 0x04003647 RID: 13895
		public const short RedsWings = 665;

		// Token: 0x04003648 RID: 13896
		public const short RedsHelmet = 666;

		// Token: 0x04003649 RID: 13897
		public const short RedsBreastplate = 667;

		// Token: 0x0400364A RID: 13898
		public const short RedsLeggings = 668;

		// Token: 0x0400364B RID: 13899
		public const short Fish = 669;

		// Token: 0x0400364C RID: 13900
		public const short IceBoomerang = 670;

		// Token: 0x0400364D RID: 13901
		public const short Keybrand = 671;

		// Token: 0x0400364E RID: 13902
		public const short Cutlass = 672;

		// Token: 0x0400364F RID: 13903
		public const short BorealWoodWorkBench = 673;

		// Token: 0x04003650 RID: 13904
		public const short TrueExcalibur = 674;

		// Token: 0x04003651 RID: 13905
		public const short TrueNightsEdge = 675;

		// Token: 0x04003652 RID: 13906
		public const short Frostbrand = 676;

		// Token: 0x04003653 RID: 13907
		public const short BorealWoodTable = 677;

		// Token: 0x04003654 RID: 13908
		public const short RedPotion = 678;

		// Token: 0x04003655 RID: 13909
		public const short TacticalShotgun = 679;

		// Token: 0x04003656 RID: 13910
		public const short IvyChest = 680;

		// Token: 0x04003657 RID: 13911
		public const short IceChest = 681;

		// Token: 0x04003658 RID: 13912
		public const short Marrow = 682;

		// Token: 0x04003659 RID: 13913
		public const short UnholyTrident = 683;

		// Token: 0x0400365A RID: 13914
		public const short FrostHelmet = 684;

		// Token: 0x0400365B RID: 13915
		public const short FrostBreastplate = 685;

		// Token: 0x0400365C RID: 13916
		public const short FrostLeggings = 686;

		// Token: 0x0400365D RID: 13917
		public const short TinHelmet = 687;

		// Token: 0x0400365E RID: 13918
		public const short TinChainmail = 688;

		// Token: 0x0400365F RID: 13919
		public const short TinGreaves = 689;

		// Token: 0x04003660 RID: 13920
		public const short LeadHelmet = 690;

		// Token: 0x04003661 RID: 13921
		public const short LeadChainmail = 691;

		// Token: 0x04003662 RID: 13922
		public const short LeadGreaves = 692;

		// Token: 0x04003663 RID: 13923
		public const short TungstenHelmet = 693;

		// Token: 0x04003664 RID: 13924
		public const short TungstenChainmail = 694;

		// Token: 0x04003665 RID: 13925
		public const short TungstenGreaves = 695;

		// Token: 0x04003666 RID: 13926
		public const short PlatinumHelmet = 696;

		// Token: 0x04003667 RID: 13927
		public const short PlatinumChainmail = 697;

		// Token: 0x04003668 RID: 13928
		public const short PlatinumGreaves = 698;

		// Token: 0x04003669 RID: 13929
		public const short TinOre = 699;

		// Token: 0x0400366A RID: 13930
		public const short LeadOre = 700;

		// Token: 0x0400366B RID: 13931
		public const short TungstenOre = 701;

		// Token: 0x0400366C RID: 13932
		public const short PlatinumOre = 702;

		// Token: 0x0400366D RID: 13933
		public const short TinBar = 703;

		// Token: 0x0400366E RID: 13934
		public const short LeadBar = 704;

		// Token: 0x0400366F RID: 13935
		public const short TungstenBar = 705;

		// Token: 0x04003670 RID: 13936
		public const short PlatinumBar = 706;

		// Token: 0x04003671 RID: 13937
		public const short TinWatch = 707;

		// Token: 0x04003672 RID: 13938
		public const short TungstenWatch = 708;

		// Token: 0x04003673 RID: 13939
		public const short PlatinumWatch = 709;

		// Token: 0x04003674 RID: 13940
		public const short TinChandelier = 710;

		// Token: 0x04003675 RID: 13941
		public const short TungstenChandelier = 711;

		// Token: 0x04003676 RID: 13942
		public const short PlatinumChandelier = 712;

		// Token: 0x04003677 RID: 13943
		public const short PlatinumCandle = 713;

		// Token: 0x04003678 RID: 13944
		public const short PlatinumCandelabra = 714;

		// Token: 0x04003679 RID: 13945
		public const short PlatinumCrown = 715;

		// Token: 0x0400367A RID: 13946
		public const short LeadAnvil = 716;

		// Token: 0x0400367B RID: 13947
		public const short TinBrick = 717;

		// Token: 0x0400367C RID: 13948
		public const short TungstenBrick = 718;

		// Token: 0x0400367D RID: 13949
		public const short PlatinumBrick = 719;

		// Token: 0x0400367E RID: 13950
		public const short TinBrickWall = 720;

		// Token: 0x0400367F RID: 13951
		public const short TungstenBrickWall = 721;

		// Token: 0x04003680 RID: 13952
		public const short PlatinumBrickWall = 722;

		// Token: 0x04003681 RID: 13953
		public const short BeamSword = 723;

		// Token: 0x04003682 RID: 13954
		public const short IceBlade = 724;

		// Token: 0x04003683 RID: 13955
		public const short IceBow = 725;

		// Token: 0x04003684 RID: 13956
		public const short FrostStaff = 726;

		// Token: 0x04003685 RID: 13957
		public const short WoodHelmet = 727;

		// Token: 0x04003686 RID: 13958
		public const short WoodBreastplate = 728;

		// Token: 0x04003687 RID: 13959
		public const short WoodGreaves = 729;

		// Token: 0x04003688 RID: 13960
		public const short EbonwoodHelmet = 730;

		// Token: 0x04003689 RID: 13961
		public const short EbonwoodBreastplate = 731;

		// Token: 0x0400368A RID: 13962
		public const short EbonwoodGreaves = 732;

		// Token: 0x0400368B RID: 13963
		public const short RichMahoganyHelmet = 733;

		// Token: 0x0400368C RID: 13964
		public const short RichMahoganyBreastplate = 734;

		// Token: 0x0400368D RID: 13965
		public const short RichMahoganyGreaves = 735;

		// Token: 0x0400368E RID: 13966
		public const short PearlwoodHelmet = 736;

		// Token: 0x0400368F RID: 13967
		public const short PearlwoodBreastplate = 737;

		// Token: 0x04003690 RID: 13968
		public const short PearlwoodGreaves = 738;

		// Token: 0x04003691 RID: 13969
		public const short AmethystStaff = 739;

		// Token: 0x04003692 RID: 13970
		public const short TopazStaff = 740;

		// Token: 0x04003693 RID: 13971
		public const short SapphireStaff = 741;

		// Token: 0x04003694 RID: 13972
		public const short EmeraldStaff = 742;

		// Token: 0x04003695 RID: 13973
		public const short RubyStaff = 743;

		// Token: 0x04003696 RID: 13974
		public const short DiamondStaff = 744;

		// Token: 0x04003697 RID: 13975
		public const short GrassWall = 745;

		// Token: 0x04003698 RID: 13976
		public const short JungleWall = 746;

		// Token: 0x04003699 RID: 13977
		public const short FlowerWall = 747;

		// Token: 0x0400369A RID: 13978
		public const short Jetpack = 748;

		// Token: 0x0400369B RID: 13979
		public const short ButterflyWings = 749;

		// Token: 0x0400369C RID: 13980
		public const short CactusWall = 750;

		// Token: 0x0400369D RID: 13981
		public const short Cloud = 751;

		// Token: 0x0400369E RID: 13982
		public const short CloudWall = 752;

		// Token: 0x0400369F RID: 13983
		public const short Seaweed = 753;

		// Token: 0x040036A0 RID: 13984
		public const short RuneHat = 754;

		// Token: 0x040036A1 RID: 13985
		public const short RuneRobe = 755;

		// Token: 0x040036A2 RID: 13986
		public const short MushroomSpear = 756;

		// Token: 0x040036A3 RID: 13987
		public const short TerraBlade = 757;

		// Token: 0x040036A4 RID: 13988
		public const short GrenadeLauncher = 758;

		// Token: 0x040036A5 RID: 13989
		public const short RocketLauncher = 759;

		// Token: 0x040036A6 RID: 13990
		public const short ProximityMineLauncher = 760;

		// Token: 0x040036A7 RID: 13991
		public const short FairyWings = 761;

		// Token: 0x040036A8 RID: 13992
		public const short SlimeBlock = 762;

		// Token: 0x040036A9 RID: 13993
		public const short FleshBlock = 763;

		// Token: 0x040036AA RID: 13994
		public const short MushroomWall = 764;

		// Token: 0x040036AB RID: 13995
		public const short RainCloud = 765;

		// Token: 0x040036AC RID: 13996
		public const short BoneBlock = 766;

		// Token: 0x040036AD RID: 13997
		public const short FrozenSlimeBlock = 767;

		// Token: 0x040036AE RID: 13998
		public const short BoneBlockWall = 768;

		// Token: 0x040036AF RID: 13999
		public const short SlimeBlockWall = 769;

		// Token: 0x040036B0 RID: 14000
		public const short FleshBlockWall = 770;

		// Token: 0x040036B1 RID: 14001
		public const short RocketI = 771;

		// Token: 0x040036B2 RID: 14002
		public const short RocketII = 772;

		// Token: 0x040036B3 RID: 14003
		public const short RocketIII = 773;

		// Token: 0x040036B4 RID: 14004
		public const short RocketIV = 774;

		// Token: 0x040036B5 RID: 14005
		public const short AsphaltBlock = 775;

		// Token: 0x040036B6 RID: 14006
		public const short CobaltPickaxe = 776;

		// Token: 0x040036B7 RID: 14007
		public const short MythrilPickaxe = 777;

		// Token: 0x040036B8 RID: 14008
		public const short AdamantitePickaxe = 778;

		// Token: 0x040036B9 RID: 14009
		public const short Clentaminator = 779;

		// Token: 0x040036BA RID: 14010
		public const short GreenSolution = 780;

		// Token: 0x040036BB RID: 14011
		public const short BlueSolution = 781;

		// Token: 0x040036BC RID: 14012
		public const short PurpleSolution = 782;

		// Token: 0x040036BD RID: 14013
		public const short DarkBlueSolution = 783;

		// Token: 0x040036BE RID: 14014
		public const short RedSolution = 784;

		// Token: 0x040036BF RID: 14015
		public const short HarpyWings = 785;

		// Token: 0x040036C0 RID: 14016
		public const short BoneWings = 786;

		// Token: 0x040036C1 RID: 14017
		public const short Hammush = 787;

		// Token: 0x040036C2 RID: 14018
		public const short NettleBurst = 788;

		// Token: 0x040036C3 RID: 14019
		public const short AnkhBanner = 789;

		// Token: 0x040036C4 RID: 14020
		public const short SnakeBanner = 790;

		// Token: 0x040036C5 RID: 14021
		public const short OmegaBanner = 791;

		// Token: 0x040036C6 RID: 14022
		public const short CrimsonHelmet = 792;

		// Token: 0x040036C7 RID: 14023
		public const short CrimsonScalemail = 793;

		// Token: 0x040036C8 RID: 14024
		public const short CrimsonGreaves = 794;

		// Token: 0x040036C9 RID: 14025
		public const short BloodButcherer = 795;

		// Token: 0x040036CA RID: 14026
		public const short TendonBow = 796;

		// Token: 0x040036CB RID: 14027
		public const short FleshGrinder = 797;

		// Token: 0x040036CC RID: 14028
		public const short DeathbringerPickaxe = 798;

		// Token: 0x040036CD RID: 14029
		public const short BloodLustCluster = 799;

		// Token: 0x040036CE RID: 14030
		public const short TheUndertaker = 800;

		// Token: 0x040036CF RID: 14031
		public const short TheMeatball = 801;

		// Token: 0x040036D0 RID: 14032
		public const short TheRottedFork = 802;

		// Token: 0x040036D1 RID: 14033
		public const short EskimoHood = 803;

		// Token: 0x040036D2 RID: 14034
		public const short EskimoCoat = 804;

		// Token: 0x040036D3 RID: 14035
		public const short EskimoPants = 805;

		// Token: 0x040036D4 RID: 14036
		public const short LivingWoodChair = 806;

		// Token: 0x040036D5 RID: 14037
		public const short CactusChair = 807;

		// Token: 0x040036D6 RID: 14038
		public const short BoneChair = 808;

		// Token: 0x040036D7 RID: 14039
		public const short FleshChair = 809;

		// Token: 0x040036D8 RID: 14040
		public const short MushroomChair = 810;

		// Token: 0x040036D9 RID: 14041
		public const short BoneWorkBench = 811;

		// Token: 0x040036DA RID: 14042
		public const short CactusWorkBench = 812;

		// Token: 0x040036DB RID: 14043
		public const short FleshWorkBench = 813;

		// Token: 0x040036DC RID: 14044
		public const short MushroomWorkBench = 814;

		// Token: 0x040036DD RID: 14045
		public const short SlimeWorkBench = 815;

		// Token: 0x040036DE RID: 14046
		public const short CactusDoor = 816;

		// Token: 0x040036DF RID: 14047
		public const short FleshDoor = 817;

		// Token: 0x040036E0 RID: 14048
		public const short MushroomDoor = 818;

		// Token: 0x040036E1 RID: 14049
		public const short LivingWoodDoor = 819;

		// Token: 0x040036E2 RID: 14050
		public const short BoneDoor = 820;

		// Token: 0x040036E3 RID: 14051
		public const short FlameWings = 821;

		// Token: 0x040036E4 RID: 14052
		public const short FrozenWings = 822;

		// Token: 0x040036E5 RID: 14053
		public const short GhostWings = 823;

		// Token: 0x040036E6 RID: 14054
		public const short SunplateBlock = 824;

		// Token: 0x040036E7 RID: 14055
		public const short DiscWall = 825;

		// Token: 0x040036E8 RID: 14056
		public const short SkywareChair = 826;

		// Token: 0x040036E9 RID: 14057
		public const short BoneTable = 827;

		// Token: 0x040036EA RID: 14058
		public const short FleshTable = 828;

		// Token: 0x040036EB RID: 14059
		public const short LivingWoodTable = 829;

		// Token: 0x040036EC RID: 14060
		public const short SkywareTable = 830;

		// Token: 0x040036ED RID: 14061
		public const short LivingWoodChest = 831;

		// Token: 0x040036EE RID: 14062
		public const short LivingWoodWand = 832;

		// Token: 0x040036EF RID: 14063
		public const short PurpleIceBlock = 833;

		// Token: 0x040036F0 RID: 14064
		public const short PinkIceBlock = 834;

		// Token: 0x040036F1 RID: 14065
		public const short RedIceBlock = 835;

		// Token: 0x040036F2 RID: 14066
		public const short CrimstoneBlock = 836;

		// Token: 0x040036F3 RID: 14067
		public const short SkywareDoor = 837;

		// Token: 0x040036F4 RID: 14068
		public const short SkywareChest = 838;

		// Token: 0x040036F5 RID: 14069
		public const short SteampunkHat = 839;

		// Token: 0x040036F6 RID: 14070
		public const short SteampunkShirt = 840;

		// Token: 0x040036F7 RID: 14071
		public const short SteampunkPants = 841;

		// Token: 0x040036F8 RID: 14072
		public const short BeeHat = 842;

		// Token: 0x040036F9 RID: 14073
		public const short BeeShirt = 843;

		// Token: 0x040036FA RID: 14074
		public const short BeePants = 844;

		// Token: 0x040036FB RID: 14075
		public const short WorldBanner = 845;

		// Token: 0x040036FC RID: 14076
		public const short SunBanner = 846;

		// Token: 0x040036FD RID: 14077
		public const short GravityBanner = 847;

		// Token: 0x040036FE RID: 14078
		public const short PharaohsMask = 848;

		// Token: 0x040036FF RID: 14079
		public const short Actuator = 849;

		// Token: 0x04003700 RID: 14080
		public const short BlueWrench = 850;

		// Token: 0x04003701 RID: 14081
		public const short GreenWrench = 851;

		// Token: 0x04003702 RID: 14082
		public const short BluePressurePlate = 852;

		// Token: 0x04003703 RID: 14083
		public const short YellowPressurePlate = 853;

		// Token: 0x04003704 RID: 14084
		public const short DiscountCard = 854;

		// Token: 0x04003705 RID: 14085
		public const short LuckyCoin = 855;

		// Token: 0x04003706 RID: 14086
		public const short UnicornonaStick = 856;

		// Token: 0x04003707 RID: 14087
		public const short SandstorminaBottle = 857;

		// Token: 0x04003708 RID: 14088
		public const short BorealWoodSofa = 858;

		// Token: 0x04003709 RID: 14089
		public const short BeachBall = 859;

		// Token: 0x0400370A RID: 14090
		public const short CharmofMyths = 860;

		// Token: 0x0400370B RID: 14091
		public const short MoonShell = 861;

		// Token: 0x0400370C RID: 14092
		public const short StarVeil = 862;

		// Token: 0x0400370D RID: 14093
		public const short WaterWalkingBoots = 863;

		// Token: 0x0400370E RID: 14094
		public const short Tiara = 864;

		// Token: 0x0400370F RID: 14095
		public const short PrincessDress = 865;

		// Token: 0x04003710 RID: 14096
		public const short PharaohsRobe = 866;

		// Token: 0x04003711 RID: 14097
		public const short GreenCap = 867;

		// Token: 0x04003712 RID: 14098
		public const short MushroomCap = 868;

		// Token: 0x04003713 RID: 14099
		public const short TamOShanter = 869;

		// Token: 0x04003714 RID: 14100
		public const short MummyMask = 870;

		// Token: 0x04003715 RID: 14101
		public const short MummyShirt = 871;

		// Token: 0x04003716 RID: 14102
		public const short MummyPants = 872;

		// Token: 0x04003717 RID: 14103
		public const short CowboyHat = 873;

		// Token: 0x04003718 RID: 14104
		public const short CowboyJacket = 874;

		// Token: 0x04003719 RID: 14105
		public const short CowboyPants = 875;

		// Token: 0x0400371A RID: 14106
		public const short PirateHat = 876;

		// Token: 0x0400371B RID: 14107
		public const short PirateShirt = 877;

		// Token: 0x0400371C RID: 14108
		public const short PiratePants = 878;

		// Token: 0x0400371D RID: 14109
		public const short VikingHelmet = 879;

		// Token: 0x0400371E RID: 14110
		public const short CrimtaneOre = 880;

		// Token: 0x0400371F RID: 14111
		public const short CactusSword = 881;

		// Token: 0x04003720 RID: 14112
		public const short CactusPickaxe = 882;

		// Token: 0x04003721 RID: 14113
		public const short IceBrick = 883;

		// Token: 0x04003722 RID: 14114
		public const short IceBrickWall = 884;

		// Token: 0x04003723 RID: 14115
		public const short AdhesiveBandage = 885;

		// Token: 0x04003724 RID: 14116
		public const short ArmorPolish = 886;

		// Token: 0x04003725 RID: 14117
		public const short Bezoar = 887;

		// Token: 0x04003726 RID: 14118
		public const short Blindfold = 888;

		// Token: 0x04003727 RID: 14119
		public const short FastClock = 889;

		// Token: 0x04003728 RID: 14120
		public const short Megaphone = 890;

		// Token: 0x04003729 RID: 14121
		public const short Nazar = 891;

		// Token: 0x0400372A RID: 14122
		public const short Vitamins = 892;

		// Token: 0x0400372B RID: 14123
		public const short TrifoldMap = 893;

		// Token: 0x0400372C RID: 14124
		public const short CactusHelmet = 894;

		// Token: 0x0400372D RID: 14125
		public const short CactusBreastplate = 895;

		// Token: 0x0400372E RID: 14126
		public const short CactusLeggings = 896;

		// Token: 0x0400372F RID: 14127
		public const short PowerGlove = 897;

		// Token: 0x04003730 RID: 14128
		public const short LightningBoots = 898;

		// Token: 0x04003731 RID: 14129
		public const short SunStone = 899;

		// Token: 0x04003732 RID: 14130
		public const short MoonStone = 900;

		// Token: 0x04003733 RID: 14131
		public const short ArmorBracing = 901;

		// Token: 0x04003734 RID: 14132
		public const short MedicatedBandage = 902;

		// Token: 0x04003735 RID: 14133
		public const short ThePlan = 903;

		// Token: 0x04003736 RID: 14134
		public const short CountercurseMantra = 904;

		// Token: 0x04003737 RID: 14135
		public const short CoinGun = 905;

		// Token: 0x04003738 RID: 14136
		public const short LavaCharm = 906;

		// Token: 0x04003739 RID: 14137
		public const short ObsidianWaterWalkingBoots = 907;

		// Token: 0x0400373A RID: 14138
		public const short LavaWaders = 908;

		// Token: 0x0400373B RID: 14139
		public const short PureWaterFountain = 909;

		// Token: 0x0400373C RID: 14140
		public const short DesertWaterFountain = 910;

		// Token: 0x0400373D RID: 14141
		public const short Shadewood = 911;

		// Token: 0x0400373E RID: 14142
		public const short ShadewoodDoor = 912;

		// Token: 0x0400373F RID: 14143
		public const short ShadewoodPlatform = 913;

		// Token: 0x04003740 RID: 14144
		public const short ShadewoodChest = 914;

		// Token: 0x04003741 RID: 14145
		public const short ShadewoodChair = 915;

		// Token: 0x04003742 RID: 14146
		public const short ShadewoodWorkBench = 916;

		// Token: 0x04003743 RID: 14147
		public const short ShadewoodTable = 917;

		// Token: 0x04003744 RID: 14148
		public const short ShadewoodDresser = 918;

		// Token: 0x04003745 RID: 14149
		public const short ShadewoodPiano = 919;

		// Token: 0x04003746 RID: 14150
		public const short ShadewoodBed = 920;

		// Token: 0x04003747 RID: 14151
		public const short ShadewoodSword = 921;

		// Token: 0x04003748 RID: 14152
		public const short ShadewoodHammer = 922;

		// Token: 0x04003749 RID: 14153
		public const short ShadewoodBow = 923;

		// Token: 0x0400374A RID: 14154
		public const short ShadewoodHelmet = 924;

		// Token: 0x0400374B RID: 14155
		public const short ShadewoodBreastplate = 925;

		// Token: 0x0400374C RID: 14156
		public const short ShadewoodGreaves = 926;

		// Token: 0x0400374D RID: 14157
		public const short ShadewoodWall = 927;

		// Token: 0x0400374E RID: 14158
		public const short Cannon = 928;

		// Token: 0x0400374F RID: 14159
		public const short Cannonball = 929;

		// Token: 0x04003750 RID: 14160
		public const short FlareGun = 930;

		// Token: 0x04003751 RID: 14161
		public const short Flare = 931;

		// Token: 0x04003752 RID: 14162
		public const short BoneWand = 932;

		// Token: 0x04003753 RID: 14163
		public const short LeafWand = 933;

		// Token: 0x04003754 RID: 14164
		public const short FlyingCarpet = 934;

		// Token: 0x04003755 RID: 14165
		public const short AvengerEmblem = 935;

		// Token: 0x04003756 RID: 14166
		public const short MechanicalGlove = 936;

		// Token: 0x04003757 RID: 14167
		public const short LandMine = 937;

		// Token: 0x04003758 RID: 14168
		public const short PaladinsShield = 938;

		// Token: 0x04003759 RID: 14169
		public const short WebSlinger = 939;

		// Token: 0x0400375A RID: 14170
		public const short JungleWaterFountain = 940;

		// Token: 0x0400375B RID: 14171
		public const short IcyWaterFountain = 941;

		// Token: 0x0400375C RID: 14172
		public const short CorruptWaterFountain = 942;

		// Token: 0x0400375D RID: 14173
		public const short CrimsonWaterFountain = 943;

		// Token: 0x0400375E RID: 14174
		public const short HallowedWaterFountain = 944;

		// Token: 0x0400375F RID: 14175
		public const short BloodWaterFountain = 945;

		// Token: 0x04003760 RID: 14176
		public const short Umbrella = 946;

		// Token: 0x04003761 RID: 14177
		public const short ChlorophyteOre = 947;

		// Token: 0x04003762 RID: 14178
		public const short SteampunkWings = 948;

		// Token: 0x04003763 RID: 14179
		public const short Snowball = 949;

		// Token: 0x04003764 RID: 14180
		public const short IceSkates = 950;

		// Token: 0x04003765 RID: 14181
		public const short SnowballLauncher = 951;

		// Token: 0x04003766 RID: 14182
		public const short WebCoveredChest = 952;

		// Token: 0x04003767 RID: 14183
		public const short ClimbingClaws = 953;

		// Token: 0x04003768 RID: 14184
		public const short AncientIronHelmet = 954;

		// Token: 0x04003769 RID: 14185
		public const short AncientGoldHelmet = 955;

		// Token: 0x0400376A RID: 14186
		public const short AncientShadowHelmet = 956;

		// Token: 0x0400376B RID: 14187
		public const short AncientShadowScalemail = 957;

		// Token: 0x0400376C RID: 14188
		public const short AncientShadowGreaves = 958;

		// Token: 0x0400376D RID: 14189
		public const short AncientNecroHelmet = 959;

		// Token: 0x0400376E RID: 14190
		public const short AncientCobaltHelmet = 960;

		// Token: 0x0400376F RID: 14191
		public const short AncientCobaltBreastplate = 961;

		// Token: 0x04003770 RID: 14192
		public const short AncientCobaltLeggings = 962;

		// Token: 0x04003771 RID: 14193
		public const short BlackBelt = 963;

		// Token: 0x04003772 RID: 14194
		public const short Boomstick = 964;

		// Token: 0x04003773 RID: 14195
		public const short Rope = 965;

		// Token: 0x04003774 RID: 14196
		public const short Campfire = 966;

		// Token: 0x04003775 RID: 14197
		public const short Marshmallow = 967;

		// Token: 0x04003776 RID: 14198
		public const short MarshmallowonaStick = 968;

		// Token: 0x04003777 RID: 14199
		public const short CookedMarshmallow = 969;

		// Token: 0x04003778 RID: 14200
		public const short RedRocket = 970;

		// Token: 0x04003779 RID: 14201
		public const short GreenRocket = 971;

		// Token: 0x0400377A RID: 14202
		public const short BlueRocket = 972;

		// Token: 0x0400377B RID: 14203
		public const short YellowRocket = 973;

		// Token: 0x0400377C RID: 14204
		public const short IceTorch = 974;

		// Token: 0x0400377D RID: 14205
		public const short ShoeSpikes = 975;

		// Token: 0x0400377E RID: 14206
		public const short TigerClimbingGear = 976;

		// Token: 0x0400377F RID: 14207
		public const short Tabi = 977;

		// Token: 0x04003780 RID: 14208
		public const short PinkEskimoHood = 978;

		// Token: 0x04003781 RID: 14209
		public const short PinkEskimoCoat = 979;

		// Token: 0x04003782 RID: 14210
		public const short PinkEskimoPants = 980;

		// Token: 0x04003783 RID: 14211
		public const short PinkThread = 981;

		// Token: 0x04003784 RID: 14212
		public const short ManaRegenerationBand = 982;

		// Token: 0x04003785 RID: 14213
		public const short SandstorminaBalloon = 983;

		// Token: 0x04003786 RID: 14214
		public const short MasterNinjaGear = 984;

		// Token: 0x04003787 RID: 14215
		public const short RopeCoil = 985;

		// Token: 0x04003788 RID: 14216
		public const short Blowgun = 986;

		// Token: 0x04003789 RID: 14217
		public const short BlizzardinaBottle = 987;

		// Token: 0x0400378A RID: 14218
		public const short FrostburnArrow = 988;

		// Token: 0x0400378B RID: 14219
		public const short EnchantedSword = 989;

		// Token: 0x0400378C RID: 14220
		public const short PickaxeAxe = 990;

		// Token: 0x0400378D RID: 14221
		public const short CobaltWaraxe = 991;

		// Token: 0x0400378E RID: 14222
		public const short MythrilWaraxe = 992;

		// Token: 0x0400378F RID: 14223
		public const short AdamantiteWaraxe = 993;

		// Token: 0x04003790 RID: 14224
		public const short EatersBone = 994;

		// Token: 0x04003791 RID: 14225
		public const short BlendOMatic = 995;

		// Token: 0x04003792 RID: 14226
		public const short MeatGrinder = 996;

		// Token: 0x04003793 RID: 14227
		public const short Extractinator = 997;

		// Token: 0x04003794 RID: 14228
		public const short Solidifier = 998;

		// Token: 0x04003795 RID: 14229
		public const short Amber = 999;

		// Token: 0x04003796 RID: 14230
		public const short ConfettiGun = 1000;

		// Token: 0x04003797 RID: 14231
		public const short ChlorophyteMask = 1001;

		// Token: 0x04003798 RID: 14232
		public const short ChlorophyteHelmet = 1002;

		// Token: 0x04003799 RID: 14233
		public const short ChlorophyteHeadgear = 1003;

		// Token: 0x0400379A RID: 14234
		public const short ChlorophytePlateMail = 1004;

		// Token: 0x0400379B RID: 14235
		public const short ChlorophyteGreaves = 1005;

		// Token: 0x0400379C RID: 14236
		public const short ChlorophyteBar = 1006;

		// Token: 0x0400379D RID: 14237
		public const short RedDye = 1007;

		// Token: 0x0400379E RID: 14238
		public const short OrangeDye = 1008;

		// Token: 0x0400379F RID: 14239
		public const short YellowDye = 1009;

		// Token: 0x040037A0 RID: 14240
		public const short LimeDye = 1010;

		// Token: 0x040037A1 RID: 14241
		public const short GreenDye = 1011;

		// Token: 0x040037A2 RID: 14242
		public const short TealDye = 1012;

		// Token: 0x040037A3 RID: 14243
		public const short CyanDye = 1013;

		// Token: 0x040037A4 RID: 14244
		public const short SkyBlueDye = 1014;

		// Token: 0x040037A5 RID: 14245
		public const short BlueDye = 1015;

		// Token: 0x040037A6 RID: 14246
		public const short PurpleDye = 1016;

		// Token: 0x040037A7 RID: 14247
		public const short VioletDye = 1017;

		// Token: 0x040037A8 RID: 14248
		public const short PinkDye = 1018;

		// Token: 0x040037A9 RID: 14249
		public const short RedandBlackDye = 1019;

		// Token: 0x040037AA RID: 14250
		public const short OrangeandBlackDye = 1020;

		// Token: 0x040037AB RID: 14251
		public const short YellowandBlackDye = 1021;

		// Token: 0x040037AC RID: 14252
		public const short LimeandBlackDye = 1022;

		// Token: 0x040037AD RID: 14253
		public const short GreenandBlackDye = 1023;

		// Token: 0x040037AE RID: 14254
		public const short TealandBlackDye = 1024;

		// Token: 0x040037AF RID: 14255
		public const short CyanandBlackDye = 1025;

		// Token: 0x040037B0 RID: 14256
		public const short SkyBlueandBlackDye = 1026;

		// Token: 0x040037B1 RID: 14257
		public const short BlueandBlackDye = 1027;

		// Token: 0x040037B2 RID: 14258
		public const short PurpleandBlackDye = 1028;

		// Token: 0x040037B3 RID: 14259
		public const short VioletandBlackDye = 1029;

		// Token: 0x040037B4 RID: 14260
		public const short PinkandBlackDye = 1030;

		// Token: 0x040037B5 RID: 14261
		public const short FlameDye = 1031;

		// Token: 0x040037B6 RID: 14262
		public const short FlameAndBlackDye = 1032;

		// Token: 0x040037B7 RID: 14263
		public const short GreenFlameDye = 1033;

		// Token: 0x040037B8 RID: 14264
		public const short GreenFlameAndBlackDye = 1034;

		// Token: 0x040037B9 RID: 14265
		public const short BlueFlameDye = 1035;

		// Token: 0x040037BA RID: 14266
		public const short BlueFlameAndBlackDye = 1036;

		// Token: 0x040037BB RID: 14267
		public const short SilverDye = 1037;

		// Token: 0x040037BC RID: 14268
		public const short BrightRedDye = 1038;

		// Token: 0x040037BD RID: 14269
		public const short BrightOrangeDye = 1039;

		// Token: 0x040037BE RID: 14270
		public const short BrightYellowDye = 1040;

		// Token: 0x040037BF RID: 14271
		public const short BrightLimeDye = 1041;

		// Token: 0x040037C0 RID: 14272
		public const short BrightGreenDye = 1042;

		// Token: 0x040037C1 RID: 14273
		public const short BrightTealDye = 1043;

		// Token: 0x040037C2 RID: 14274
		public const short BrightCyanDye = 1044;

		// Token: 0x040037C3 RID: 14275
		public const short BrightSkyBlueDye = 1045;

		// Token: 0x040037C4 RID: 14276
		public const short BrightBlueDye = 1046;

		// Token: 0x040037C5 RID: 14277
		public const short BrightPurpleDye = 1047;

		// Token: 0x040037C6 RID: 14278
		public const short BrightVioletDye = 1048;

		// Token: 0x040037C7 RID: 14279
		public const short BrightPinkDye = 1049;

		// Token: 0x040037C8 RID: 14280
		public const short BlackDye = 1050;

		// Token: 0x040037C9 RID: 14281
		public const short RedandSilverDye = 1051;

		// Token: 0x040037CA RID: 14282
		public const short OrangeandSilverDye = 1052;

		// Token: 0x040037CB RID: 14283
		public const short YellowandSilverDye = 1053;

		// Token: 0x040037CC RID: 14284
		public const short LimeandSilverDye = 1054;

		// Token: 0x040037CD RID: 14285
		public const short GreenandSilverDye = 1055;

		// Token: 0x040037CE RID: 14286
		public const short TealandSilverDye = 1056;

		// Token: 0x040037CF RID: 14287
		public const short CyanandSilverDye = 1057;

		// Token: 0x040037D0 RID: 14288
		public const short SkyBlueandSilverDye = 1058;

		// Token: 0x040037D1 RID: 14289
		public const short BlueandSilverDye = 1059;

		// Token: 0x040037D2 RID: 14290
		public const short PurpleandSilverDye = 1060;

		// Token: 0x040037D3 RID: 14291
		public const short VioletandSilverDye = 1061;

		// Token: 0x040037D4 RID: 14292
		public const short PinkandSilverDye = 1062;

		// Token: 0x040037D5 RID: 14293
		public const short IntenseFlameDye = 1063;

		// Token: 0x040037D6 RID: 14294
		public const short IntenseGreenFlameDye = 1064;

		// Token: 0x040037D7 RID: 14295
		public const short IntenseBlueFlameDye = 1065;

		// Token: 0x040037D8 RID: 14296
		public const short RainbowDye = 1066;

		// Token: 0x040037D9 RID: 14297
		public const short IntenseRainbowDye = 1067;

		// Token: 0x040037DA RID: 14298
		public const short YellowGradientDye = 1068;

		// Token: 0x040037DB RID: 14299
		public const short CyanGradientDye = 1069;

		// Token: 0x040037DC RID: 14300
		public const short VioletGradientDye = 1070;

		// Token: 0x040037DD RID: 14301
		public const short Paintbrush = 1071;

		// Token: 0x040037DE RID: 14302
		public const short PaintRoller = 1072;

		// Token: 0x040037DF RID: 14303
		public const short RedPaint = 1073;

		// Token: 0x040037E0 RID: 14304
		public const short OrangePaint = 1074;

		// Token: 0x040037E1 RID: 14305
		public const short YellowPaint = 1075;

		// Token: 0x040037E2 RID: 14306
		public const short LimePaint = 1076;

		// Token: 0x040037E3 RID: 14307
		public const short GreenPaint = 1077;

		// Token: 0x040037E4 RID: 14308
		public const short TealPaint = 1078;

		// Token: 0x040037E5 RID: 14309
		public const short CyanPaint = 1079;

		// Token: 0x040037E6 RID: 14310
		public const short SkyBluePaint = 1080;

		// Token: 0x040037E7 RID: 14311
		public const short BluePaint = 1081;

		// Token: 0x040037E8 RID: 14312
		public const short PurplePaint = 1082;

		// Token: 0x040037E9 RID: 14313
		public const short VioletPaint = 1083;

		// Token: 0x040037EA RID: 14314
		public const short PinkPaint = 1084;

		// Token: 0x040037EB RID: 14315
		public const short DeepRedPaint = 1085;

		// Token: 0x040037EC RID: 14316
		public const short DeepOrangePaint = 1086;

		// Token: 0x040037ED RID: 14317
		public const short DeepYellowPaint = 1087;

		// Token: 0x040037EE RID: 14318
		public const short DeepLimePaint = 1088;

		// Token: 0x040037EF RID: 14319
		public const short DeepGreenPaint = 1089;

		// Token: 0x040037F0 RID: 14320
		public const short DeepTealPaint = 1090;

		// Token: 0x040037F1 RID: 14321
		public const short DeepCyanPaint = 1091;

		// Token: 0x040037F2 RID: 14322
		public const short DeepSkyBluePaint = 1092;

		// Token: 0x040037F3 RID: 14323
		public const short DeepBluePaint = 1093;

		// Token: 0x040037F4 RID: 14324
		public const short DeepPurplePaint = 1094;

		// Token: 0x040037F5 RID: 14325
		public const short DeepVioletPaint = 1095;

		// Token: 0x040037F6 RID: 14326
		public const short DeepPinkPaint = 1096;

		// Token: 0x040037F7 RID: 14327
		public const short BlackPaint = 1097;

		// Token: 0x040037F8 RID: 14328
		public const short WhitePaint = 1098;

		// Token: 0x040037F9 RID: 14329
		public const short GrayPaint = 1099;

		// Token: 0x040037FA RID: 14330
		public const short PaintScraper = 1100;

		// Token: 0x040037FB RID: 14331
		public const short LihzahrdBrick = 1101;

		// Token: 0x040037FC RID: 14332
		public const short LihzahrdBrickWall = 1102;

		// Token: 0x040037FD RID: 14333
		public const short SlushBlock = 1103;

		// Token: 0x040037FE RID: 14334
		public const short PalladiumOre = 1104;

		// Token: 0x040037FF RID: 14335
		public const short OrichalcumOre = 1105;

		// Token: 0x04003800 RID: 14336
		public const short TitaniumOre = 1106;

		// Token: 0x04003801 RID: 14337
		public const short TealMushroom = 1107;

		// Token: 0x04003802 RID: 14338
		public const short GreenMushroom = 1108;

		// Token: 0x04003803 RID: 14339
		public const short SkyBlueFlower = 1109;

		// Token: 0x04003804 RID: 14340
		public const short YellowMarigold = 1110;

		// Token: 0x04003805 RID: 14341
		public const short BlueBerries = 1111;

		// Token: 0x04003806 RID: 14342
		public const short LimeKelp = 1112;

		// Token: 0x04003807 RID: 14343
		public const short PinkPricklyPear = 1113;

		// Token: 0x04003808 RID: 14344
		public const short OrangeBloodroot = 1114;

		// Token: 0x04003809 RID: 14345
		public const short RedHusk = 1115;

		// Token: 0x0400380A RID: 14346
		public const short CyanHusk = 1116;

		// Token: 0x0400380B RID: 14347
		public const short VioletHusk = 1117;

		// Token: 0x0400380C RID: 14348
		public const short PurpleMucos = 1118;

		// Token: 0x0400380D RID: 14349
		public const short BlackInk = 1119;

		// Token: 0x0400380E RID: 14350
		public const short DyeVat = 1120;

		// Token: 0x0400380F RID: 14351
		public const short BeeGun = 1121;

		// Token: 0x04003810 RID: 14352
		public const short PossessedHatchet = 1122;

		// Token: 0x04003811 RID: 14353
		public const short BeeKeeper = 1123;

		// Token: 0x04003812 RID: 14354
		public const short Hive = 1124;

		// Token: 0x04003813 RID: 14355
		public const short HoneyBlock = 1125;

		// Token: 0x04003814 RID: 14356
		public const short HiveWall = 1126;

		// Token: 0x04003815 RID: 14357
		public const short CrispyHoneyBlock = 1127;

		// Token: 0x04003816 RID: 14358
		public const short HoneyBucket = 1128;

		// Token: 0x04003817 RID: 14359
		public const short HiveWand = 1129;

		// Token: 0x04003818 RID: 14360
		public const short Beenade = 1130;

		// Token: 0x04003819 RID: 14361
		public const short GravityGlobe = 1131;

		// Token: 0x0400381A RID: 14362
		public const short HoneyComb = 1132;

		// Token: 0x0400381B RID: 14363
		public const short Abeemination = 1133;

		// Token: 0x0400381C RID: 14364
		public const short BottledHoney = 1134;

		// Token: 0x0400381D RID: 14365
		public const short RainHat = 1135;

		// Token: 0x0400381E RID: 14366
		public const short RainCoat = 1136;

		// Token: 0x0400381F RID: 14367
		public const short LihzahrdDoor = 1137;

		// Token: 0x04003820 RID: 14368
		public const short DungeonDoor = 1138;

		// Token: 0x04003821 RID: 14369
		public const short LeadDoor = 1139;

		// Token: 0x04003822 RID: 14370
		public const short IronDoor = 1140;

		// Token: 0x04003823 RID: 14371
		public const short TempleKey = 1141;

		// Token: 0x04003824 RID: 14372
		public const short LihzahrdChest = 1142;

		// Token: 0x04003825 RID: 14373
		public const short LihzahrdChair = 1143;

		// Token: 0x04003826 RID: 14374
		public const short LihzahrdTable = 1144;

		// Token: 0x04003827 RID: 14375
		public const short LihzahrdWorkBench = 1145;

		// Token: 0x04003828 RID: 14376
		public const short SuperDartTrap = 1146;

		// Token: 0x04003829 RID: 14377
		public const short FlameTrap = 1147;

		// Token: 0x0400382A RID: 14378
		public const short SpikyBallTrap = 1148;

		// Token: 0x0400382B RID: 14379
		public const short SpearTrap = 1149;

		// Token: 0x0400382C RID: 14380
		public const short WoodenSpike = 1150;

		// Token: 0x0400382D RID: 14381
		public const short LihzahrdPressurePlate = 1151;

		// Token: 0x0400382E RID: 14382
		public const short LihzahrdStatue = 1152;

		// Token: 0x0400382F RID: 14383
		public const short LihzahrdWatcherStatue = 1153;

		// Token: 0x04003830 RID: 14384
		public const short LihzahrdGuardianStatue = 1154;

		// Token: 0x04003831 RID: 14385
		public const short WaspGun = 1155;

		// Token: 0x04003832 RID: 14386
		public const short PiranhaGun = 1156;

		// Token: 0x04003833 RID: 14387
		public const short PygmyStaff = 1157;

		// Token: 0x04003834 RID: 14388
		public const short PygmyNecklace = 1158;

		// Token: 0x04003835 RID: 14389
		public const short TikiMask = 1159;

		// Token: 0x04003836 RID: 14390
		public const short TikiShirt = 1160;

		// Token: 0x04003837 RID: 14391
		public const short TikiPants = 1161;

		// Token: 0x04003838 RID: 14392
		public const short LeafWings = 1162;

		// Token: 0x04003839 RID: 14393
		public const short BlizzardinaBalloon = 1163;

		// Token: 0x0400383A RID: 14394
		public const short BundleofBalloons = 1164;

		// Token: 0x0400383B RID: 14395
		public const short BatWings = 1165;

		// Token: 0x0400383C RID: 14396
		public const short BoneSword = 1166;

		// Token: 0x0400383D RID: 14397
		public const short HerculesBeetle = 1167;

		// Token: 0x0400383E RID: 14398
		public const short SmokeBomb = 1168;

		// Token: 0x0400383F RID: 14399
		public const short BoneKey = 1169;

		// Token: 0x04003840 RID: 14400
		public const short Nectar = 1170;

		// Token: 0x04003841 RID: 14401
		public const short TikiTotem = 1171;

		// Token: 0x04003842 RID: 14402
		public const short LizardEgg = 1172;

		// Token: 0x04003843 RID: 14403
		public const short GraveMarker = 1173;

		// Token: 0x04003844 RID: 14404
		public const short CrossGraveMarker = 1174;

		// Token: 0x04003845 RID: 14405
		public const short Headstone = 1175;

		// Token: 0x04003846 RID: 14406
		public const short Gravestone = 1176;

		// Token: 0x04003847 RID: 14407
		public const short Obelisk = 1177;

		// Token: 0x04003848 RID: 14408
		public const short LeafBlower = 1178;

		// Token: 0x04003849 RID: 14409
		public const short ChlorophyteBullet = 1179;

		// Token: 0x0400384A RID: 14410
		public const short ParrotCracker = 1180;

		// Token: 0x0400384B RID: 14411
		public const short StrangeGlowingMushroom = 1181;

		// Token: 0x0400384C RID: 14412
		public const short Seedling = 1182;

		// Token: 0x0400384D RID: 14413
		public const short WispinaBottle = 1183;

		// Token: 0x0400384E RID: 14414
		public const short PalladiumBar = 1184;

		// Token: 0x0400384F RID: 14415
		public const short PalladiumSword = 1185;

		// Token: 0x04003850 RID: 14416
		public const short PalladiumPike = 1186;

		// Token: 0x04003851 RID: 14417
		public const short PalladiumRepeater = 1187;

		// Token: 0x04003852 RID: 14418
		public const short PalladiumPickaxe = 1188;

		// Token: 0x04003853 RID: 14419
		public const short PalladiumDrill = 1189;

		// Token: 0x04003854 RID: 14420
		public const short PalladiumChainsaw = 1190;

		// Token: 0x04003855 RID: 14421
		public const short OrichalcumBar = 1191;

		// Token: 0x04003856 RID: 14422
		public const short OrichalcumSword = 1192;

		// Token: 0x04003857 RID: 14423
		public const short OrichalcumHalberd = 1193;

		// Token: 0x04003858 RID: 14424
		public const short OrichalcumRepeater = 1194;

		// Token: 0x04003859 RID: 14425
		public const short OrichalcumPickaxe = 1195;

		// Token: 0x0400385A RID: 14426
		public const short OrichalcumDrill = 1196;

		// Token: 0x0400385B RID: 14427
		public const short OrichalcumChainsaw = 1197;

		// Token: 0x0400385C RID: 14428
		public const short TitaniumBar = 1198;

		// Token: 0x0400385D RID: 14429
		public const short TitaniumSword = 1199;

		// Token: 0x0400385E RID: 14430
		public const short TitaniumTrident = 1200;

		// Token: 0x0400385F RID: 14431
		public const short TitaniumRepeater = 1201;

		// Token: 0x04003860 RID: 14432
		public const short TitaniumPickaxe = 1202;

		// Token: 0x04003861 RID: 14433
		public const short TitaniumDrill = 1203;

		// Token: 0x04003862 RID: 14434
		public const short TitaniumChainsaw = 1204;

		// Token: 0x04003863 RID: 14435
		public const short PalladiumMask = 1205;

		// Token: 0x04003864 RID: 14436
		public const short PalladiumHelmet = 1206;

		// Token: 0x04003865 RID: 14437
		public const short PalladiumHeadgear = 1207;

		// Token: 0x04003866 RID: 14438
		public const short PalladiumBreastplate = 1208;

		// Token: 0x04003867 RID: 14439
		public const short PalladiumLeggings = 1209;

		// Token: 0x04003868 RID: 14440
		public const short OrichalcumMask = 1210;

		// Token: 0x04003869 RID: 14441
		public const short OrichalcumHelmet = 1211;

		// Token: 0x0400386A RID: 14442
		public const short OrichalcumHeadgear = 1212;

		// Token: 0x0400386B RID: 14443
		public const short OrichalcumBreastplate = 1213;

		// Token: 0x0400386C RID: 14444
		public const short OrichalcumLeggings = 1214;

		// Token: 0x0400386D RID: 14445
		public const short TitaniumMask = 1215;

		// Token: 0x0400386E RID: 14446
		public const short TitaniumHelmet = 1216;

		// Token: 0x0400386F RID: 14447
		public const short TitaniumHeadgear = 1217;

		// Token: 0x04003870 RID: 14448
		public const short TitaniumBreastplate = 1218;

		// Token: 0x04003871 RID: 14449
		public const short TitaniumLeggings = 1219;

		// Token: 0x04003872 RID: 14450
		public const short OrichalcumAnvil = 1220;

		// Token: 0x04003873 RID: 14451
		public const short TitaniumForge = 1221;

		// Token: 0x04003874 RID: 14452
		public const short PalladiumWaraxe = 1222;

		// Token: 0x04003875 RID: 14453
		public const short OrichalcumWaraxe = 1223;

		// Token: 0x04003876 RID: 14454
		public const short TitaniumWaraxe = 1224;

		// Token: 0x04003877 RID: 14455
		public const short HallowedBar = 1225;

		// Token: 0x04003878 RID: 14456
		public const short ChlorophyteClaymore = 1226;

		// Token: 0x04003879 RID: 14457
		public const short ChlorophyteSaber = 1227;

		// Token: 0x0400387A RID: 14458
		public const short ChlorophytePartisan = 1228;

		// Token: 0x0400387B RID: 14459
		public const short ChlorophyteShotbow = 1229;

		// Token: 0x0400387C RID: 14460
		public const short ChlorophytePickaxe = 1230;

		// Token: 0x0400387D RID: 14461
		public const short ChlorophyteDrill = 1231;

		// Token: 0x0400387E RID: 14462
		public const short ChlorophyteChainsaw = 1232;

		// Token: 0x0400387F RID: 14463
		public const short ChlorophyteGreataxe = 1233;

		// Token: 0x04003880 RID: 14464
		public const short ChlorophyteWarhammer = 1234;

		// Token: 0x04003881 RID: 14465
		public const short ChlorophyteArrow = 1235;

		// Token: 0x04003882 RID: 14466
		public const short AmethystHook = 1236;

		// Token: 0x04003883 RID: 14467
		public const short TopazHook = 1237;

		// Token: 0x04003884 RID: 14468
		public const short SapphireHook = 1238;

		// Token: 0x04003885 RID: 14469
		public const short EmeraldHook = 1239;

		// Token: 0x04003886 RID: 14470
		public const short RubyHook = 1240;

		// Token: 0x04003887 RID: 14471
		public const short DiamondHook = 1241;

		// Token: 0x04003888 RID: 14472
		public const short AmberMosquito = 1242;

		// Token: 0x04003889 RID: 14473
		public const short UmbrellaHat = 1243;

		// Token: 0x0400388A RID: 14474
		public const short NimbusRod = 1244;

		// Token: 0x0400388B RID: 14475
		public const short OrangeTorch = 1245;

		// Token: 0x0400388C RID: 14476
		public const short CrimsandBlock = 1246;

		// Token: 0x0400388D RID: 14477
		public const short BeeCloak = 1247;

		// Token: 0x0400388E RID: 14478
		public const short EyeoftheGolem = 1248;

		// Token: 0x0400388F RID: 14479
		public const short HoneyBalloon = 1249;

		// Token: 0x04003890 RID: 14480
		public const short BlueHorseshoeBalloon = 1250;

		// Token: 0x04003891 RID: 14481
		public const short WhiteHorseshoeBalloon = 1251;

		// Token: 0x04003892 RID: 14482
		public const short YellowHorseshoeBalloon = 1252;

		// Token: 0x04003893 RID: 14483
		public const short FrozenTurtleShell = 1253;

		// Token: 0x04003894 RID: 14484
		public const short SniperRifle = 1254;

		// Token: 0x04003895 RID: 14485
		public const short VenusMagnum = 1255;

		// Token: 0x04003896 RID: 14486
		public const short CrimsonRod = 1256;

		// Token: 0x04003897 RID: 14487
		public const short CrimtaneBar = 1257;

		// Token: 0x04003898 RID: 14488
		public const short Stynger = 1258;

		// Token: 0x04003899 RID: 14489
		public const short FlowerPow = 1259;

		// Token: 0x0400389A RID: 14490
		public const short RainbowGun = 1260;

		// Token: 0x0400389B RID: 14491
		public const short StyngerBolt = 1261;

		// Token: 0x0400389C RID: 14492
		public const short ChlorophyteJackhammer = 1262;

		// Token: 0x0400389D RID: 14493
		public const short Teleporter = 1263;

		// Token: 0x0400389E RID: 14494
		public const short FlowerofFrost = 1264;

		// Token: 0x0400389F RID: 14495
		public const short Uzi = 1265;

		// Token: 0x040038A0 RID: 14496
		public const short MagnetSphere = 1266;

		// Token: 0x040038A1 RID: 14497
		public const short PurpleStainedGlass = 1267;

		// Token: 0x040038A2 RID: 14498
		public const short YellowStainedGlass = 1268;

		// Token: 0x040038A3 RID: 14499
		public const short BlueStainedGlass = 1269;

		// Token: 0x040038A4 RID: 14500
		public const short GreenStainedGlass = 1270;

		// Token: 0x040038A5 RID: 14501
		public const short RedStainedGlass = 1271;

		// Token: 0x040038A6 RID: 14502
		public const short MulticoloredStainedGlass = 1272;

		// Token: 0x040038A7 RID: 14503
		public const short SkeletronHand = 1273;

		// Token: 0x040038A8 RID: 14504
		public const short Skull = 1274;

		// Token: 0x040038A9 RID: 14505
		public const short BallaHat = 1275;

		// Token: 0x040038AA RID: 14506
		public const short GangstaHat = 1276;

		// Token: 0x040038AB RID: 14507
		public const short SailorHat = 1277;

		// Token: 0x040038AC RID: 14508
		public const short EyePatch = 1278;

		// Token: 0x040038AD RID: 14509
		public const short SailorShirt = 1279;

		// Token: 0x040038AE RID: 14510
		public const short SailorPants = 1280;

		// Token: 0x040038AF RID: 14511
		public const short SkeletronMask = 1281;

		// Token: 0x040038B0 RID: 14512
		public const short AmethystRobe = 1282;

		// Token: 0x040038B1 RID: 14513
		public const short TopazRobe = 1283;

		// Token: 0x040038B2 RID: 14514
		public const short SapphireRobe = 1284;

		// Token: 0x040038B3 RID: 14515
		public const short EmeraldRobe = 1285;

		// Token: 0x040038B4 RID: 14516
		public const short RubyRobe = 1286;

		// Token: 0x040038B5 RID: 14517
		public const short DiamondRobe = 1287;

		// Token: 0x040038B6 RID: 14518
		public const short WhiteTuxedoShirt = 1288;

		// Token: 0x040038B7 RID: 14519
		public const short WhiteTuxedoPants = 1289;

		// Token: 0x040038B8 RID: 14520
		public const short PanicNecklace = 1290;

		// Token: 0x040038B9 RID: 14521
		public const short LifeFruit = 1291;

		// Token: 0x040038BA RID: 14522
		public const short LihzahrdAltar = 1292;

		// Token: 0x040038BB RID: 14523
		public const short LihzahrdPowerCell = 1293;

		// Token: 0x040038BC RID: 14524
		public const short Picksaw = 1294;

		// Token: 0x040038BD RID: 14525
		public const short HeatRay = 1295;

		// Token: 0x040038BE RID: 14526
		public const short StaffofEarth = 1296;

		// Token: 0x040038BF RID: 14527
		public const short GolemFist = 1297;

		// Token: 0x040038C0 RID: 14528
		public const short WaterChest = 1298;

		// Token: 0x040038C1 RID: 14529
		public const short Binoculars = 1299;

		// Token: 0x040038C2 RID: 14530
		public const short RifleScope = 1300;

		// Token: 0x040038C3 RID: 14531
		public const short DestroyerEmblem = 1301;

		// Token: 0x040038C4 RID: 14532
		public const short HighVelocityBullet = 1302;

		// Token: 0x040038C5 RID: 14533
		public const short JellyfishNecklace = 1303;

		// Token: 0x040038C6 RID: 14534
		public const short ZombieArm = 1304;

		// Token: 0x040038C7 RID: 14535
		public const short TheAxe = 1305;

		// Token: 0x040038C8 RID: 14536
		public const short IceSickle = 1306;

		// Token: 0x040038C9 RID: 14537
		public const short ClothierVoodooDoll = 1307;

		// Token: 0x040038CA RID: 14538
		public const short PoisonStaff = 1308;

		// Token: 0x040038CB RID: 14539
		public const short SlimeStaff = 1309;

		// Token: 0x040038CC RID: 14540
		public const short PoisonDart = 1310;

		// Token: 0x040038CD RID: 14541
		public const short EyeSpring = 1311;

		// Token: 0x040038CE RID: 14542
		public const short ToySled = 1312;

		// Token: 0x040038CF RID: 14543
		public const short BookofSkulls = 1313;

		// Token: 0x040038D0 RID: 14544
		public const short KOCannon = 1314;

		// Token: 0x040038D1 RID: 14545
		public const short PirateMap = 1315;

		// Token: 0x040038D2 RID: 14546
		public const short TurtleHelmet = 1316;

		// Token: 0x040038D3 RID: 14547
		public const short TurtleScaleMail = 1317;

		// Token: 0x040038D4 RID: 14548
		public const short TurtleLeggings = 1318;

		// Token: 0x040038D5 RID: 14549
		public const short SnowballCannon = 1319;

		// Token: 0x040038D6 RID: 14550
		public const short BonePickaxe = 1320;

		// Token: 0x040038D7 RID: 14551
		public const short MagicQuiver = 1321;

		// Token: 0x040038D8 RID: 14552
		public const short MagmaStone = 1322;

		// Token: 0x040038D9 RID: 14553
		public const short ObsidianRose = 1323;

		// Token: 0x040038DA RID: 14554
		public const short Bananarang = 1324;

		// Token: 0x040038DB RID: 14555
		public const short ChainKnife = 1325;

		// Token: 0x040038DC RID: 14556
		public const short RodofDiscord = 1326;

		// Token: 0x040038DD RID: 14557
		public const short DeathSickle = 1327;

		// Token: 0x040038DE RID: 14558
		public const short TurtleShell = 1328;

		// Token: 0x040038DF RID: 14559
		public const short TissueSample = 1329;

		// Token: 0x040038E0 RID: 14560
		public const short Vertebrae = 1330;

		// Token: 0x040038E1 RID: 14561
		public const short BloodySpine = 1331;

		// Token: 0x040038E2 RID: 14562
		public const short Ichor = 1332;

		// Token: 0x040038E3 RID: 14563
		public const short IchorTorch = 1333;

		// Token: 0x040038E4 RID: 14564
		public const short IchorArrow = 1334;

		// Token: 0x040038E5 RID: 14565
		public const short IchorBullet = 1335;

		// Token: 0x040038E6 RID: 14566
		public const short GoldenShower = 1336;

		// Token: 0x040038E7 RID: 14567
		public const short BunnyCannon = 1337;

		// Token: 0x040038E8 RID: 14568
		public const short ExplosiveBunny = 1338;

		// Token: 0x040038E9 RID: 14569
		public const short VialofVenom = 1339;

		// Token: 0x040038EA RID: 14570
		public const short FlaskofVenom = 1340;

		// Token: 0x040038EB RID: 14571
		public const short VenomArrow = 1341;

		// Token: 0x040038EC RID: 14572
		public const short VenomBullet = 1342;

		// Token: 0x040038ED RID: 14573
		public const short FireGauntlet = 1343;

		// Token: 0x040038EE RID: 14574
		public const short Cog = 1344;

		// Token: 0x040038EF RID: 14575
		public const short Confetti = 1345;

		// Token: 0x040038F0 RID: 14576
		public const short Nanites = 1346;

		// Token: 0x040038F1 RID: 14577
		public const short ExplosivePowder = 1347;

		// Token: 0x040038F2 RID: 14578
		public const short GoldDust = 1348;

		// Token: 0x040038F3 RID: 14579
		public const short PartyBullet = 1349;

		// Token: 0x040038F4 RID: 14580
		public const short NanoBullet = 1350;

		// Token: 0x040038F5 RID: 14581
		public const short ExplodingBullet = 1351;

		// Token: 0x040038F6 RID: 14582
		public const short GoldenBullet = 1352;

		// Token: 0x040038F7 RID: 14583
		public const short FlaskofCursedFlames = 1353;

		// Token: 0x040038F8 RID: 14584
		public const short FlaskofFire = 1354;

		// Token: 0x040038F9 RID: 14585
		public const short FlaskofGold = 1355;

		// Token: 0x040038FA RID: 14586
		public const short FlaskofIchor = 1356;

		// Token: 0x040038FB RID: 14587
		public const short FlaskofNanites = 1357;

		// Token: 0x040038FC RID: 14588
		public const short FlaskofParty = 1358;

		// Token: 0x040038FD RID: 14589
		public const short FlaskofPoison = 1359;

		// Token: 0x040038FE RID: 14590
		public const short EyeofCthulhuTrophy = 1360;

		// Token: 0x040038FF RID: 14591
		public const short EaterofWorldsTrophy = 1361;

		// Token: 0x04003900 RID: 14592
		public const short BrainofCthulhuTrophy = 1362;

		// Token: 0x04003901 RID: 14593
		public const short SkeletronTrophy = 1363;

		// Token: 0x04003902 RID: 14594
		public const short QueenBeeTrophy = 1364;

		// Token: 0x04003903 RID: 14595
		public const short WallofFleshTrophy = 1365;

		// Token: 0x04003904 RID: 14596
		public const short DestroyerTrophy = 1366;

		// Token: 0x04003905 RID: 14597
		public const short SkeletronPrimeTrophy = 1367;

		// Token: 0x04003906 RID: 14598
		public const short RetinazerTrophy = 1368;

		// Token: 0x04003907 RID: 14599
		public const short SpazmatismTrophy = 1369;

		// Token: 0x04003908 RID: 14600
		public const short PlanteraTrophy = 1370;

		// Token: 0x04003909 RID: 14601
		public const short GolemTrophy = 1371;

		// Token: 0x0400390A RID: 14602
		public const short BloodMoonRising = 1372;

		// Token: 0x0400390B RID: 14603
		public const short TheHangedMan = 1373;

		// Token: 0x0400390C RID: 14604
		public const short GloryoftheFire = 1374;

		// Token: 0x0400390D RID: 14605
		public const short BoneWarp = 1375;

		// Token: 0x0400390E RID: 14606
		public const short WallSkeleton = 1376;

		// Token: 0x0400390F RID: 14607
		public const short HangingSkeleton = 1377;

		// Token: 0x04003910 RID: 14608
		public const short BlueSlabWall = 1378;

		// Token: 0x04003911 RID: 14609
		public const short BlueTiledWall = 1379;

		// Token: 0x04003912 RID: 14610
		public const short PinkSlabWall = 1380;

		// Token: 0x04003913 RID: 14611
		public const short PinkTiledWall = 1381;

		// Token: 0x04003914 RID: 14612
		public const short GreenSlabWall = 1382;

		// Token: 0x04003915 RID: 14613
		public const short GreenTiledWall = 1383;

		// Token: 0x04003916 RID: 14614
		public const short BlueBrickPlatform = 1384;

		// Token: 0x04003917 RID: 14615
		public const short PinkBrickPlatform = 1385;

		// Token: 0x04003918 RID: 14616
		public const short GreenBrickPlatform = 1386;

		// Token: 0x04003919 RID: 14617
		public const short MetalShelf = 1387;

		// Token: 0x0400391A RID: 14618
		public const short BrassShelf = 1388;

		// Token: 0x0400391B RID: 14619
		public const short WoodShelf = 1389;

		// Token: 0x0400391C RID: 14620
		public const short BrassLantern = 1390;

		// Token: 0x0400391D RID: 14621
		public const short CagedLantern = 1391;

		// Token: 0x0400391E RID: 14622
		public const short CarriageLantern = 1392;

		// Token: 0x0400391F RID: 14623
		public const short AlchemyLantern = 1393;

		// Token: 0x04003920 RID: 14624
		public const short DiablostLamp = 1394;

		// Token: 0x04003921 RID: 14625
		public const short OilRagSconse = 1395;

		// Token: 0x04003922 RID: 14626
		public const short BlueDungeonChair = 1396;

		// Token: 0x04003923 RID: 14627
		public const short BlueDungeonTable = 1397;

		// Token: 0x04003924 RID: 14628
		public const short BlueDungeonWorkBench = 1398;

		// Token: 0x04003925 RID: 14629
		public const short GreenDungeonChair = 1399;

		// Token: 0x04003926 RID: 14630
		public const short GreenDungeonTable = 1400;

		// Token: 0x04003927 RID: 14631
		public const short GreenDungeonWorkBench = 1401;

		// Token: 0x04003928 RID: 14632
		public const short PinkDungeonChair = 1402;

		// Token: 0x04003929 RID: 14633
		public const short PinkDungeonTable = 1403;

		// Token: 0x0400392A RID: 14634
		public const short PinkDungeonWorkBench = 1404;

		// Token: 0x0400392B RID: 14635
		public const short BlueDungeonCandle = 1405;

		// Token: 0x0400392C RID: 14636
		public const short GreenDungeonCandle = 1406;

		// Token: 0x0400392D RID: 14637
		public const short PinkDungeonCandle = 1407;

		// Token: 0x0400392E RID: 14638
		public const short BlueDungeonVase = 1408;

		// Token: 0x0400392F RID: 14639
		public const short GreenDungeonVase = 1409;

		// Token: 0x04003930 RID: 14640
		public const short PinkDungeonVase = 1410;

		// Token: 0x04003931 RID: 14641
		public const short BlueDungeonDoor = 1411;

		// Token: 0x04003932 RID: 14642
		public const short GreenDungeonDoor = 1412;

		// Token: 0x04003933 RID: 14643
		public const short PinkDungeonDoor = 1413;

		// Token: 0x04003934 RID: 14644
		public const short BlueDungeonBookcase = 1414;

		// Token: 0x04003935 RID: 14645
		public const short GreenDungeonBookcase = 1415;

		// Token: 0x04003936 RID: 14646
		public const short PinkDungeonBookcase = 1416;

		// Token: 0x04003937 RID: 14647
		public const short Catacomb = 1417;

		// Token: 0x04003938 RID: 14648
		public const short DungeonShelf = 1418;

		// Token: 0x04003939 RID: 14649
		public const short SkellingtonJSkellingsworth = 1419;

		// Token: 0x0400393A RID: 14650
		public const short TheCursedMan = 1420;

		// Token: 0x0400393B RID: 14651
		public const short TheEyeSeestheEnd = 1421;

		// Token: 0x0400393C RID: 14652
		public const short SomethingEvilisWatchingYou = 1422;

		// Token: 0x0400393D RID: 14653
		public const short TheTwinsHaveAwoken = 1423;

		// Token: 0x0400393E RID: 14654
		public const short TheScreamer = 1424;

		// Token: 0x0400393F RID: 14655
		public const short GoblinsPlayingPoker = 1425;

		// Token: 0x04003940 RID: 14656
		public const short Dryadisque = 1426;

		// Token: 0x04003941 RID: 14657
		public const short Sunflowers = 1427;

		// Token: 0x04003942 RID: 14658
		public const short TerrarianGothic = 1428;

		// Token: 0x04003943 RID: 14659
		public const short Beanie = 1429;

		// Token: 0x04003944 RID: 14660
		public const short ImbuingStation = 1430;

		// Token: 0x04003945 RID: 14661
		public const short StarinaBottle = 1431;

		// Token: 0x04003946 RID: 14662
		public const short EmptyBullet = 1432;

		// Token: 0x04003947 RID: 14663
		public const short Impact = 1433;

		// Token: 0x04003948 RID: 14664
		public const short PoweredbyBirds = 1434;

		// Token: 0x04003949 RID: 14665
		public const short TheDestroyer = 1435;

		// Token: 0x0400394A RID: 14666
		public const short ThePersistencyofEyes = 1436;

		// Token: 0x0400394B RID: 14667
		public const short UnicornCrossingtheHallows = 1437;

		// Token: 0x0400394C RID: 14668
		public const short GreatWave = 1438;

		// Token: 0x0400394D RID: 14669
		public const short StarryNight = 1439;

		// Token: 0x0400394E RID: 14670
		public const short GuidePicasso = 1440;

		// Token: 0x0400394F RID: 14671
		public const short TheGuardiansGaze = 1441;

		// Token: 0x04003950 RID: 14672
		public const short FatherofSomeone = 1442;

		// Token: 0x04003951 RID: 14673
		public const short NurseLisa = 1443;

		// Token: 0x04003952 RID: 14674
		public const short ShadowbeamStaff = 1444;

		// Token: 0x04003953 RID: 14675
		public const short InfernoFork = 1445;

		// Token: 0x04003954 RID: 14676
		public const short SpectreStaff = 1446;

		// Token: 0x04003955 RID: 14677
		public const short WoodenFence = 1447;

		// Token: 0x04003956 RID: 14678
		public const short LeadFence = 1448;

		// Token: 0x04003957 RID: 14679
		public const short BubbleMachine = 1449;

		// Token: 0x04003958 RID: 14680
		public const short BubbleWand = 1450;

		// Token: 0x04003959 RID: 14681
		public const short MarchingBonesBanner = 1451;

		// Token: 0x0400395A RID: 14682
		public const short NecromanticSign = 1452;

		// Token: 0x0400395B RID: 14683
		public const short RustedCompanyStandard = 1453;

		// Token: 0x0400395C RID: 14684
		public const short RaggedBrotherhoodSigil = 1454;

		// Token: 0x0400395D RID: 14685
		public const short MoltenLegionFlag = 1455;

		// Token: 0x0400395E RID: 14686
		public const short DiabolicSigil = 1456;

		// Token: 0x0400395F RID: 14687
		public const short ObsidianPlatform = 1457;

		// Token: 0x04003960 RID: 14688
		public const short ObsidianDoor = 1458;

		// Token: 0x04003961 RID: 14689
		public const short ObsidianChair = 1459;

		// Token: 0x04003962 RID: 14690
		public const short ObsidianTable = 1460;

		// Token: 0x04003963 RID: 14691
		public const short ObsidianWorkBench = 1461;

		// Token: 0x04003964 RID: 14692
		public const short ObsidianVase = 1462;

		// Token: 0x04003965 RID: 14693
		public const short ObsidianBookcase = 1463;

		// Token: 0x04003966 RID: 14694
		public const short HellboundBanner = 1464;

		// Token: 0x04003967 RID: 14695
		public const short HellHammerBanner = 1465;

		// Token: 0x04003968 RID: 14696
		public const short HelltowerBanner = 1466;

		// Token: 0x04003969 RID: 14697
		public const short LostHopesofManBanner = 1467;

		// Token: 0x0400396A RID: 14698
		public const short ObsidianWatcherBanner = 1468;

		// Token: 0x0400396B RID: 14699
		public const short LavaEruptsBanner = 1469;

		// Token: 0x0400396C RID: 14700
		public const short BlueDungeonBed = 1470;

		// Token: 0x0400396D RID: 14701
		public const short GreenDungeonBed = 1471;

		// Token: 0x0400396E RID: 14702
		public const short PinkDungeonBed = 1472;

		// Token: 0x0400396F RID: 14703
		public const short ObsidianBed = 1473;

		// Token: 0x04003970 RID: 14704
		public const short Waldo = 1474;

		// Token: 0x04003971 RID: 14705
		public const short Darkness = 1475;

		// Token: 0x04003972 RID: 14706
		public const short DarkSoulReaper = 1476;

		// Token: 0x04003973 RID: 14707
		public const short Land = 1477;

		// Token: 0x04003974 RID: 14708
		public const short TrappedGhost = 1478;

		// Token: 0x04003975 RID: 14709
		public const short DemonsEye = 1479;

		// Token: 0x04003976 RID: 14710
		public const short FindingGold = 1480;

		// Token: 0x04003977 RID: 14711
		public const short FirstEncounter = 1481;

		// Token: 0x04003978 RID: 14712
		public const short GoodMorning = 1482;

		// Token: 0x04003979 RID: 14713
		public const short UndergroundReward = 1483;

		// Token: 0x0400397A RID: 14714
		public const short ThroughtheWindow = 1484;

		// Token: 0x0400397B RID: 14715
		public const short PlaceAbovetheClouds = 1485;

		// Token: 0x0400397C RID: 14716
		public const short DoNotStepontheGrass = 1486;

		// Token: 0x0400397D RID: 14717
		public const short ColdWatersintheWhiteLand = 1487;

		// Token: 0x0400397E RID: 14718
		public const short LightlessChasms = 1488;

		// Token: 0x0400397F RID: 14719
		public const short TheLandofDeceivingLooks = 1489;

		// Token: 0x04003980 RID: 14720
		public const short Daylight = 1490;

		// Token: 0x04003981 RID: 14721
		public const short SecretoftheSands = 1491;

		// Token: 0x04003982 RID: 14722
		public const short DeadlandComesAlive = 1492;

		// Token: 0x04003983 RID: 14723
		public const short EvilPresence = 1493;

		// Token: 0x04003984 RID: 14724
		public const short SkyGuardian = 1494;

		// Token: 0x04003985 RID: 14725
		public const short AmericanExplosive = 1495;

		// Token: 0x04003986 RID: 14726
		public const short Discover = 1496;

		// Token: 0x04003987 RID: 14727
		public const short HandEarth = 1497;

		// Token: 0x04003988 RID: 14728
		public const short OldMiner = 1498;

		// Token: 0x04003989 RID: 14729
		public const short Skelehead = 1499;

		// Token: 0x0400398A RID: 14730
		public const short FacingtheCerebralMastermind = 1500;

		// Token: 0x0400398B RID: 14731
		public const short LakeofFire = 1501;

		// Token: 0x0400398C RID: 14732
		public const short TrioSuperHeroes = 1502;

		// Token: 0x0400398D RID: 14733
		public const short SpectreHood = 1503;

		// Token: 0x0400398E RID: 14734
		public const short SpectreRobe = 1504;

		// Token: 0x0400398F RID: 14735
		public const short SpectrePants = 1505;

		// Token: 0x04003990 RID: 14736
		public const short SpectrePickaxe = 1506;

		// Token: 0x04003991 RID: 14737
		public const short SpectreHamaxe = 1507;

		// Token: 0x04003992 RID: 14738
		public const short Ectoplasm = 1508;

		// Token: 0x04003993 RID: 14739
		public const short GothicChair = 1509;

		// Token: 0x04003994 RID: 14740
		public const short GothicTable = 1510;

		// Token: 0x04003995 RID: 14741
		public const short GothicWorkBench = 1511;

		// Token: 0x04003996 RID: 14742
		public const short GothicBookcase = 1512;

		// Token: 0x04003997 RID: 14743
		public const short PaladinsHammer = 1513;

		// Token: 0x04003998 RID: 14744
		public const short SWATHelmet = 1514;

		// Token: 0x04003999 RID: 14745
		public const short BeeWings = 1515;

		// Token: 0x0400399A RID: 14746
		public const short GiantHarpyFeather = 1516;

		// Token: 0x0400399B RID: 14747
		public const short BoneFeather = 1517;

		// Token: 0x0400399C RID: 14748
		public const short FireFeather = 1518;

		// Token: 0x0400399D RID: 14749
		public const short IceFeather = 1519;

		// Token: 0x0400399E RID: 14750
		public const short BrokenBatWing = 1520;

		// Token: 0x0400399F RID: 14751
		public const short TatteredBeeWing = 1521;

		// Token: 0x040039A0 RID: 14752
		public const short LargeAmethyst = 1522;

		// Token: 0x040039A1 RID: 14753
		public const short LargeTopaz = 1523;

		// Token: 0x040039A2 RID: 14754
		public const short LargeSapphire = 1524;

		// Token: 0x040039A3 RID: 14755
		public const short LargeEmerald = 1525;

		// Token: 0x040039A4 RID: 14756
		public const short LargeRuby = 1526;

		// Token: 0x040039A5 RID: 14757
		public const short LargeDiamond = 1527;

		// Token: 0x040039A6 RID: 14758
		public const short JungleChest = 1528;

		// Token: 0x040039A7 RID: 14759
		public const short CorruptionChest = 1529;

		// Token: 0x040039A8 RID: 14760
		public const short CrimsonChest = 1530;

		// Token: 0x040039A9 RID: 14761
		public const short HallowedChest = 1531;

		// Token: 0x040039AA RID: 14762
		public const short FrozenChest = 1532;

		// Token: 0x040039AB RID: 14763
		public const short JungleKey = 1533;

		// Token: 0x040039AC RID: 14764
		public const short CorruptionKey = 1534;

		// Token: 0x040039AD RID: 14765
		public const short CrimsonKey = 1535;

		// Token: 0x040039AE RID: 14766
		public const short HallowedKey = 1536;

		// Token: 0x040039AF RID: 14767
		public const short FrozenKey = 1537;

		// Token: 0x040039B0 RID: 14768
		public const short ImpFace = 1538;

		// Token: 0x040039B1 RID: 14769
		public const short OminousPresence = 1539;

		// Token: 0x040039B2 RID: 14770
		public const short ShiningMoon = 1540;

		// Token: 0x040039B3 RID: 14771
		public const short LivingGore = 1541;

		// Token: 0x040039B4 RID: 14772
		public const short FlowingMagma = 1542;

		// Token: 0x040039B5 RID: 14773
		public const short SpectrePaintbrush = 1543;

		// Token: 0x040039B6 RID: 14774
		public const short SpectrePaintRoller = 1544;

		// Token: 0x040039B7 RID: 14775
		public const short SpectrePaintScraper = 1545;

		// Token: 0x040039B8 RID: 14776
		public const short ShroomiteHeadgear = 1546;

		// Token: 0x040039B9 RID: 14777
		public const short ShroomiteMask = 1547;

		// Token: 0x040039BA RID: 14778
		public const short ShroomiteHelmet = 1548;

		// Token: 0x040039BB RID: 14779
		public const short ShroomiteBreastplate = 1549;

		// Token: 0x040039BC RID: 14780
		public const short ShroomiteLeggings = 1550;

		// Token: 0x040039BD RID: 14781
		public const short Autohammer = 1551;

		// Token: 0x040039BE RID: 14782
		public const short ShroomiteBar = 1552;

		// Token: 0x040039BF RID: 14783
		public const short SDMG = 1553;

		// Token: 0x040039C0 RID: 14784
		public const short CenxsTiara = 1554;

		// Token: 0x040039C1 RID: 14785
		public const short CenxsBreastplate = 1555;

		// Token: 0x040039C2 RID: 14786
		public const short CenxsLeggings = 1556;

		// Token: 0x040039C3 RID: 14787
		public const short CrownosMask = 1557;

		// Token: 0x040039C4 RID: 14788
		public const short CrownosBreastplate = 1558;

		// Token: 0x040039C5 RID: 14789
		public const short CrownosLeggings = 1559;

		// Token: 0x040039C6 RID: 14790
		public const short WillsHelmet = 1560;

		// Token: 0x040039C7 RID: 14791
		public const short WillsBreastplate = 1561;

		// Token: 0x040039C8 RID: 14792
		public const short WillsLeggings = 1562;

		// Token: 0x040039C9 RID: 14793
		public const short JimsHelmet = 1563;

		// Token: 0x040039CA RID: 14794
		public const short JimsBreastplate = 1564;

		// Token: 0x040039CB RID: 14795
		public const short JimsLeggings = 1565;

		// Token: 0x040039CC RID: 14796
		public const short AaronsHelmet = 1566;

		// Token: 0x040039CD RID: 14797
		public const short AaronsBreastplate = 1567;

		// Token: 0x040039CE RID: 14798
		public const short AaronsLeggings = 1568;

		// Token: 0x040039CF RID: 14799
		public const short VampireKnives = 1569;

		// Token: 0x040039D0 RID: 14800
		public const short BrokenHeroSword = 1570;

		// Token: 0x040039D1 RID: 14801
		public const short ScourgeoftheCorruptor = 1571;

		// Token: 0x040039D2 RID: 14802
		public const short StaffoftheFrostHydra = 1572;

		// Token: 0x040039D3 RID: 14803
		public const short TheCreationoftheGuide = 1573;

		// Token: 0x040039D4 RID: 14804
		public const short TheMerchant = 1574;

		// Token: 0x040039D5 RID: 14805
		public const short CrownoDevoursHisLunch = 1575;

		// Token: 0x040039D6 RID: 14806
		public const short RareEnchantment = 1576;

		// Token: 0x040039D7 RID: 14807
		public const short GloriousNight = 1577;

		// Token: 0x040039D8 RID: 14808
		public const short SweetheartNecklace = 1578;

		// Token: 0x040039D9 RID: 14809
		public const short FlurryBoots = 1579;

		// Token: 0x040039DA RID: 14810
		public const short DTownsHelmet = 1580;

		// Token: 0x040039DB RID: 14811
		public const short DTownsBreastplate = 1581;

		// Token: 0x040039DC RID: 14812
		public const short DTownsLeggings = 1582;

		// Token: 0x040039DD RID: 14813
		public const short DTownsWings = 1583;

		// Token: 0x040039DE RID: 14814
		public const short WillsWings = 1584;

		// Token: 0x040039DF RID: 14815
		public const short CrownosWings = 1585;

		// Token: 0x040039E0 RID: 14816
		public const short CenxsWings = 1586;

		// Token: 0x040039E1 RID: 14817
		public const short CenxsDress = 1587;

		// Token: 0x040039E2 RID: 14818
		public const short CenxsDressPants = 1588;

		// Token: 0x040039E3 RID: 14819
		public const short PalladiumColumn = 1589;

		// Token: 0x040039E4 RID: 14820
		public const short PalladiumColumnWall = 1590;

		// Token: 0x040039E5 RID: 14821
		public const short BubblegumBlock = 1591;

		// Token: 0x040039E6 RID: 14822
		public const short BubblegumBlockWall = 1592;

		// Token: 0x040039E7 RID: 14823
		public const short TitanstoneBlock = 1593;

		// Token: 0x040039E8 RID: 14824
		public const short TitanstoneBlockWall = 1594;

		// Token: 0x040039E9 RID: 14825
		public const short MagicCuffs = 1595;

		// Token: 0x040039EA RID: 14826
		public const short MusicBoxSnow = 1596;

		// Token: 0x040039EB RID: 14827
		public const short MusicBoxSpace = 1597;

		// Token: 0x040039EC RID: 14828
		public const short MusicBoxCrimson = 1598;

		// Token: 0x040039ED RID: 14829
		public const short MusicBoxBoss4 = 1599;

		// Token: 0x040039EE RID: 14830
		public const short MusicBoxAltOverworldDay = 1600;

		// Token: 0x040039EF RID: 14831
		public const short MusicBoxRain = 1601;

		// Token: 0x040039F0 RID: 14832
		public const short MusicBoxIce = 1602;

		// Token: 0x040039F1 RID: 14833
		public const short MusicBoxDesert = 1603;

		// Token: 0x040039F2 RID: 14834
		public const short MusicBoxOcean = 1604;

		// Token: 0x040039F3 RID: 14835
		public const short MusicBoxDungeon = 1605;

		// Token: 0x040039F4 RID: 14836
		public const short MusicBoxPlantera = 1606;

		// Token: 0x040039F5 RID: 14837
		public const short MusicBoxBoss5 = 1607;

		// Token: 0x040039F6 RID: 14838
		public const short MusicBoxTemple = 1608;

		// Token: 0x040039F7 RID: 14839
		public const short MusicBoxEclipse = 1609;

		// Token: 0x040039F8 RID: 14840
		public const short MusicBoxMushrooms = 1610;

		// Token: 0x040039F9 RID: 14841
		public const short ButterflyDust = 1611;

		// Token: 0x040039FA RID: 14842
		public const short AnkhCharm = 1612;

		// Token: 0x040039FB RID: 14843
		public const short AnkhShield = 1613;

		// Token: 0x040039FC RID: 14844
		public const short BlueFlare = 1614;

		// Token: 0x040039FD RID: 14845
		public const short AnglerFishBanner = 1615;

		// Token: 0x040039FE RID: 14846
		public const short AngryNimbusBanner = 1616;

		// Token: 0x040039FF RID: 14847
		public const short AnomuraFungusBanner = 1617;

		// Token: 0x04003A00 RID: 14848
		public const short AntlionBanner = 1618;

		// Token: 0x04003A01 RID: 14849
		public const short ArapaimaBanner = 1619;

		// Token: 0x04003A02 RID: 14850
		public const short ArmoredSkeletonBanner = 1620;

		// Token: 0x04003A03 RID: 14851
		public const short BatBanner = 1621;

		// Token: 0x04003A04 RID: 14852
		public const short BirdBanner = 1622;

		// Token: 0x04003A05 RID: 14853
		public const short BlackRecluseBanner = 1623;

		// Token: 0x04003A06 RID: 14854
		public const short BloodFeederBanner = 1624;

		// Token: 0x04003A07 RID: 14855
		public const short BloodJellyBanner = 1625;

		// Token: 0x04003A08 RID: 14856
		public const short BloodCrawlerBanner = 1626;

		// Token: 0x04003A09 RID: 14857
		public const short BoneSerpentBanner = 1627;

		// Token: 0x04003A0A RID: 14858
		public const short BunnyBanner = 1628;

		// Token: 0x04003A0B RID: 14859
		public const short ChaosElementalBanner = 1629;

		// Token: 0x04003A0C RID: 14860
		public const short MimicBanner = 1630;

		// Token: 0x04003A0D RID: 14861
		public const short ClownBanner = 1631;

		// Token: 0x04003A0E RID: 14862
		public const short CorruptBunnyBanner = 1632;

		// Token: 0x04003A0F RID: 14863
		public const short CorruptGoldfishBanner = 1633;

		// Token: 0x04003A10 RID: 14864
		public const short CrabBanner = 1634;

		// Token: 0x04003A11 RID: 14865
		public const short CrimeraBanner = 1635;

		// Token: 0x04003A12 RID: 14866
		public const short CrimsonAxeBanner = 1636;

		// Token: 0x04003A13 RID: 14867
		public const short CursedHammerBanner = 1637;

		// Token: 0x04003A14 RID: 14868
		public const short DemonBanner = 1638;

		// Token: 0x04003A15 RID: 14869
		public const short DemonEyeBanner = 1639;

		// Token: 0x04003A16 RID: 14870
		public const short DerplingBanner = 1640;

		// Token: 0x04003A17 RID: 14871
		public const short EaterofSoulsBanner = 1641;

		// Token: 0x04003A18 RID: 14872
		public const short EnchantedSwordBanner = 1642;

		// Token: 0x04003A19 RID: 14873
		public const short ZombieEskimoBanner = 1643;

		// Token: 0x04003A1A RID: 14874
		public const short FaceMonsterBanner = 1644;

		// Token: 0x04003A1B RID: 14875
		public const short FloatyGrossBanner = 1645;

		// Token: 0x04003A1C RID: 14876
		public const short FlyingFishBanner = 1646;

		// Token: 0x04003A1D RID: 14877
		public const short FlyingSnakeBanner = 1647;

		// Token: 0x04003A1E RID: 14878
		public const short FrankensteinBanner = 1648;

		// Token: 0x04003A1F RID: 14879
		public const short FungiBulbBanner = 1649;

		// Token: 0x04003A20 RID: 14880
		public const short FungoFishBanner = 1650;

		// Token: 0x04003A21 RID: 14881
		public const short GastropodBanner = 1651;

		// Token: 0x04003A22 RID: 14882
		public const short GoblinThiefBanner = 1652;

		// Token: 0x04003A23 RID: 14883
		public const short GoblinSorcererBanner = 1653;

		// Token: 0x04003A24 RID: 14884
		public const short GoblinPeonBanner = 1654;

		// Token: 0x04003A25 RID: 14885
		public const short GoblinScoutBanner = 1655;

		// Token: 0x04003A26 RID: 14886
		public const short GoblinWarriorBanner = 1656;

		// Token: 0x04003A27 RID: 14887
		public const short GoldfishBanner = 1657;

		// Token: 0x04003A28 RID: 14888
		public const short HarpyBanner = 1658;

		// Token: 0x04003A29 RID: 14889
		public const short HellbatBanner = 1659;

		// Token: 0x04003A2A RID: 14890
		public const short HerplingBanner = 1660;

		// Token: 0x04003A2B RID: 14891
		public const short HornetBanner = 1661;

		// Token: 0x04003A2C RID: 14892
		public const short IceElementalBanner = 1662;

		// Token: 0x04003A2D RID: 14893
		public const short IcyMermanBanner = 1663;

		// Token: 0x04003A2E RID: 14894
		public const short FireImpBanner = 1664;

		// Token: 0x04003A2F RID: 14895
		public const short JellyfishBanner = 1665;

		// Token: 0x04003A30 RID: 14896
		public const short JungleCreeperBanner = 1666;

		// Token: 0x04003A31 RID: 14897
		public const short LihzahrdBanner = 1667;

		// Token: 0x04003A32 RID: 14898
		public const short ManEaterBanner = 1668;

		// Token: 0x04003A33 RID: 14899
		public const short MeteorHeadBanner = 1669;

		// Token: 0x04003A34 RID: 14900
		public const short MothBanner = 1670;

		// Token: 0x04003A35 RID: 14901
		public const short MummyBanner = 1671;

		// Token: 0x04003A36 RID: 14902
		public const short MushiLadybugBanner = 1672;

		// Token: 0x04003A37 RID: 14903
		public const short ParrotBanner = 1673;

		// Token: 0x04003A38 RID: 14904
		public const short PigronBanner = 1674;

		// Token: 0x04003A39 RID: 14905
		public const short PiranhaBanner = 1675;

		// Token: 0x04003A3A RID: 14906
		public const short PirateBanner = 1676;

		// Token: 0x04003A3B RID: 14907
		public const short PixieBanner = 1677;

		// Token: 0x04003A3C RID: 14908
		public const short RaincoatZombieBanner = 1678;

		// Token: 0x04003A3D RID: 14909
		public const short ReaperBanner = 1679;

		// Token: 0x04003A3E RID: 14910
		public const short SharkBanner = 1680;

		// Token: 0x04003A3F RID: 14911
		public const short SkeletonBanner = 1681;

		// Token: 0x04003A40 RID: 14912
		public const short SkeletonMageBanner = 1682;

		// Token: 0x04003A41 RID: 14913
		public const short SlimeBanner = 1683;

		// Token: 0x04003A42 RID: 14914
		public const short SnowFlinxBanner = 1684;

		// Token: 0x04003A43 RID: 14915
		public const short SpiderBanner = 1685;

		// Token: 0x04003A44 RID: 14916
		public const short SporeZombieBanner = 1686;

		// Token: 0x04003A45 RID: 14917
		public const short SwampThingBanner = 1687;

		// Token: 0x04003A46 RID: 14918
		public const short TortoiseBanner = 1688;

		// Token: 0x04003A47 RID: 14919
		public const short ToxicSludgeBanner = 1689;

		// Token: 0x04003A48 RID: 14920
		public const short UmbrellaSlimeBanner = 1690;

		// Token: 0x04003A49 RID: 14921
		public const short UnicornBanner = 1691;

		// Token: 0x04003A4A RID: 14922
		public const short VampireBanner = 1692;

		// Token: 0x04003A4B RID: 14923
		public const short VultureBanner = 1693;

		// Token: 0x04003A4C RID: 14924
		public const short NypmhBanner = 1694;

		// Token: 0x04003A4D RID: 14925
		public const short WerewolfBanner = 1695;

		// Token: 0x04003A4E RID: 14926
		public const short WolfBanner = 1696;

		// Token: 0x04003A4F RID: 14927
		public const short WorldFeederBanner = 1697;

		// Token: 0x04003A50 RID: 14928
		public const short WormBanner = 1698;

		// Token: 0x04003A51 RID: 14929
		public const short WraithBanner = 1699;

		// Token: 0x04003A52 RID: 14930
		public const short WyvernBanner = 1700;

		// Token: 0x04003A53 RID: 14931
		public const short ZombieBanner = 1701;

		// Token: 0x04003A54 RID: 14932
		public const short GlassPlatform = 1702;

		// Token: 0x04003A55 RID: 14933
		public const short GlassChair = 1703;

		// Token: 0x04003A56 RID: 14934
		public const short GoldenChair = 1704;

		// Token: 0x04003A57 RID: 14935
		public const short GoldenToilet = 1705;

		// Token: 0x04003A58 RID: 14936
		public const short BarStool = 1706;

		// Token: 0x04003A59 RID: 14937
		public const short HoneyChair = 1707;

		// Token: 0x04003A5A RID: 14938
		public const short SteampunkChair = 1708;

		// Token: 0x04003A5B RID: 14939
		public const short GlassDoor = 1709;

		// Token: 0x04003A5C RID: 14940
		public const short GoldenDoor = 1710;

		// Token: 0x04003A5D RID: 14941
		public const short HoneyDoor = 1711;

		// Token: 0x04003A5E RID: 14942
		public const short SteampunkDoor = 1712;

		// Token: 0x04003A5F RID: 14943
		public const short GlassTable = 1713;

		// Token: 0x04003A60 RID: 14944
		public const short BanquetTable = 1714;

		// Token: 0x04003A61 RID: 14945
		public const short Bar = 1715;

		// Token: 0x04003A62 RID: 14946
		public const short GoldenTable = 1716;

		// Token: 0x04003A63 RID: 14947
		public const short HoneyTable = 1717;

		// Token: 0x04003A64 RID: 14948
		public const short SteampunkTable = 1718;

		// Token: 0x04003A65 RID: 14949
		public const short GlassBed = 1719;

		// Token: 0x04003A66 RID: 14950
		public const short GoldenBed = 1720;

		// Token: 0x04003A67 RID: 14951
		public const short HoneyBed = 1721;

		// Token: 0x04003A68 RID: 14952
		public const short SteampunkBed = 1722;

		// Token: 0x04003A69 RID: 14953
		public const short LivingWoodWall = 1723;

		// Token: 0x04003A6A RID: 14954
		public const short FartinaJar = 1724;

		// Token: 0x04003A6B RID: 14955
		public const short Pumpkin = 1725;

		// Token: 0x04003A6C RID: 14956
		public const short PumpkinWall = 1726;

		// Token: 0x04003A6D RID: 14957
		public const short Hay = 1727;

		// Token: 0x04003A6E RID: 14958
		public const short HayWall = 1728;

		// Token: 0x04003A6F RID: 14959
		public const short SpookyWood = 1729;

		// Token: 0x04003A70 RID: 14960
		public const short SpookyWoodWall = 1730;

		// Token: 0x04003A71 RID: 14961
		public const short PumpkinHelmet = 1731;

		// Token: 0x04003A72 RID: 14962
		public const short PumpkinBreastplate = 1732;

		// Token: 0x04003A73 RID: 14963
		public const short PumpkinLeggings = 1733;

		// Token: 0x04003A74 RID: 14964
		public const short CandyApple = 1734;

		// Token: 0x04003A75 RID: 14965
		public const short SoulCake = 1735;

		// Token: 0x04003A76 RID: 14966
		public const short NurseHat = 1736;

		// Token: 0x04003A77 RID: 14967
		public const short NurseShirt = 1737;

		// Token: 0x04003A78 RID: 14968
		public const short NursePants = 1738;

		// Token: 0x04003A79 RID: 14969
		public const short WizardsHat = 1739;

		// Token: 0x04003A7A RID: 14970
		public const short GuyFawkesMask = 1740;

		// Token: 0x04003A7B RID: 14971
		public const short DyeTraderRobe = 1741;

		// Token: 0x04003A7C RID: 14972
		public const short SteampunkGoggles = 1742;

		// Token: 0x04003A7D RID: 14973
		public const short CyborgHelmet = 1743;

		// Token: 0x04003A7E RID: 14974
		public const short CyborgShirt = 1744;

		// Token: 0x04003A7F RID: 14975
		public const short CyborgPants = 1745;

		// Token: 0x04003A80 RID: 14976
		public const short CreeperMask = 1746;

		// Token: 0x04003A81 RID: 14977
		public const short CreeperShirt = 1747;

		// Token: 0x04003A82 RID: 14978
		public const short CreeperPants = 1748;

		// Token: 0x04003A83 RID: 14979
		public const short CatMask = 1749;

		// Token: 0x04003A84 RID: 14980
		public const short CatShirt = 1750;

		// Token: 0x04003A85 RID: 14981
		public const short CatPants = 1751;

		// Token: 0x04003A86 RID: 14982
		public const short GhostMask = 1752;

		// Token: 0x04003A87 RID: 14983
		public const short GhostShirt = 1753;

		// Token: 0x04003A88 RID: 14984
		public const short PumpkinMask = 1754;

		// Token: 0x04003A89 RID: 14985
		public const short PumpkinShirt = 1755;

		// Token: 0x04003A8A RID: 14986
		public const short PumpkinPants = 1756;

		// Token: 0x04003A8B RID: 14987
		public const short RobotMask = 1757;

		// Token: 0x04003A8C RID: 14988
		public const short RobotShirt = 1758;

		// Token: 0x04003A8D RID: 14989
		public const short RobotPants = 1759;

		// Token: 0x04003A8E RID: 14990
		public const short UnicornMask = 1760;

		// Token: 0x04003A8F RID: 14991
		public const short UnicornShirt = 1761;

		// Token: 0x04003A90 RID: 14992
		public const short UnicornPants = 1762;

		// Token: 0x04003A91 RID: 14993
		public const short VampireMask = 1763;

		// Token: 0x04003A92 RID: 14994
		public const short VampireShirt = 1764;

		// Token: 0x04003A93 RID: 14995
		public const short VampirePants = 1765;

		// Token: 0x04003A94 RID: 14996
		public const short WitchHat = 1766;

		// Token: 0x04003A95 RID: 14997
		public const short LeprechaunHat = 1767;

		// Token: 0x04003A96 RID: 14998
		public const short LeprechaunShirt = 1768;

		// Token: 0x04003A97 RID: 14999
		public const short LeprechaunPants = 1769;

		// Token: 0x04003A98 RID: 15000
		public const short PixieShirt = 1770;

		// Token: 0x04003A99 RID: 15001
		public const short PixiePants = 1771;

		// Token: 0x04003A9A RID: 15002
		public const short PrincessHat = 1772;

		// Token: 0x04003A9B RID: 15003
		public const short PrincessDressNew = 1773;

		// Token: 0x04003A9C RID: 15004
		public const short GoodieBag = 1774;

		// Token: 0x04003A9D RID: 15005
		public const short WitchDress = 1775;

		// Token: 0x04003A9E RID: 15006
		public const short WitchBoots = 1776;

		// Token: 0x04003A9F RID: 15007
		public const short BrideofFrankensteinMask = 1777;

		// Token: 0x04003AA0 RID: 15008
		public const short BrideofFrankensteinDress = 1778;

		// Token: 0x04003AA1 RID: 15009
		public const short KarateTortoiseMask = 1779;

		// Token: 0x04003AA2 RID: 15010
		public const short KarateTortoiseShirt = 1780;

		// Token: 0x04003AA3 RID: 15011
		public const short KarateTortoisePants = 1781;

		// Token: 0x04003AA4 RID: 15012
		public const short CandyCornRifle = 1782;

		// Token: 0x04003AA5 RID: 15013
		public const short CandyCorn = 1783;

		// Token: 0x04003AA6 RID: 15014
		public const short JackOLanternLauncher = 1784;

		// Token: 0x04003AA7 RID: 15015
		public const short ExplosiveJackOLantern = 1785;

		// Token: 0x04003AA8 RID: 15016
		public const short Sickle = 1786;

		// Token: 0x04003AA9 RID: 15017
		public const short PumpkinPie = 1787;

		// Token: 0x04003AAA RID: 15018
		public const short ScarecrowHat = 1788;

		// Token: 0x04003AAB RID: 15019
		public const short ScarecrowShirt = 1789;

		// Token: 0x04003AAC RID: 15020
		public const short ScarecrowPants = 1790;

		// Token: 0x04003AAD RID: 15021
		public const short Cauldron = 1791;

		// Token: 0x04003AAE RID: 15022
		public const short PumpkinChair = 1792;

		// Token: 0x04003AAF RID: 15023
		public const short PumpkinDoor = 1793;

		// Token: 0x04003AB0 RID: 15024
		public const short PumpkinTable = 1794;

		// Token: 0x04003AB1 RID: 15025
		public const short PumpkinWorkBench = 1795;

		// Token: 0x04003AB2 RID: 15026
		public const short PumpkinPlatform = 1796;

		// Token: 0x04003AB3 RID: 15027
		public const short TatteredFairyWings = 1797;

		// Token: 0x04003AB4 RID: 15028
		public const short SpiderEgg = 1798;

		// Token: 0x04003AB5 RID: 15029
		public const short MagicalPumpkinSeed = 1799;

		// Token: 0x04003AB6 RID: 15030
		public const short BatHook = 1800;

		// Token: 0x04003AB7 RID: 15031
		public const short BatScepter = 1801;

		// Token: 0x04003AB8 RID: 15032
		public const short RavenStaff = 1802;

		// Token: 0x04003AB9 RID: 15033
		public const short JungleKeyMold = 1803;

		// Token: 0x04003ABA RID: 15034
		public const short CorruptionKeyMold = 1804;

		// Token: 0x04003ABB RID: 15035
		public const short CrimsonKeyMold = 1805;

		// Token: 0x04003ABC RID: 15036
		public const short HallowedKeyMold = 1806;

		// Token: 0x04003ABD RID: 15037
		public const short FrozenKeyMold = 1807;

		// Token: 0x04003ABE RID: 15038
		public const short HangingJackOLantern = 1808;

		// Token: 0x04003ABF RID: 15039
		public const short RottenEgg = 1809;

		// Token: 0x04003AC0 RID: 15040
		public const short UnluckyYarn = 1810;

		// Token: 0x04003AC1 RID: 15041
		public const short BlackFairyDust = 1811;

		// Token: 0x04003AC2 RID: 15042
		public const short Jackelier = 1812;

		// Token: 0x04003AC3 RID: 15043
		public const short JackOLantern = 1813;

		// Token: 0x04003AC4 RID: 15044
		public const short SpookyChair = 1814;

		// Token: 0x04003AC5 RID: 15045
		public const short SpookyDoor = 1815;

		// Token: 0x04003AC6 RID: 15046
		public const short SpookyTable = 1816;

		// Token: 0x04003AC7 RID: 15047
		public const short SpookyWorkBench = 1817;

		// Token: 0x04003AC8 RID: 15048
		public const short SpookyPlatform = 1818;

		// Token: 0x04003AC9 RID: 15049
		public const short ReaperHood = 1819;

		// Token: 0x04003ACA RID: 15050
		public const short ReaperRobe = 1820;

		// Token: 0x04003ACB RID: 15051
		public const short FoxMask = 1821;

		// Token: 0x04003ACC RID: 15052
		public const short FoxShirt = 1822;

		// Token: 0x04003ACD RID: 15053
		public const short FoxPants = 1823;

		// Token: 0x04003ACE RID: 15054
		public const short CatEars = 1824;

		// Token: 0x04003ACF RID: 15055
		public const short BloodyMachete = 1825;

		// Token: 0x04003AD0 RID: 15056
		public const short TheHorsemansBlade = 1826;

		// Token: 0x04003AD1 RID: 15057
		public const short BladedGlove = 1827;

		// Token: 0x04003AD2 RID: 15058
		public const short PumpkinSeed = 1828;

		// Token: 0x04003AD3 RID: 15059
		public const short SpookyHook = 1829;

		// Token: 0x04003AD4 RID: 15060
		public const short SpookyWings = 1830;

		// Token: 0x04003AD5 RID: 15061
		public const short SpookyTwig = 1831;

		// Token: 0x04003AD6 RID: 15062
		public const short SpookyHelmet = 1832;

		// Token: 0x04003AD7 RID: 15063
		public const short SpookyBreastplate = 1833;

		// Token: 0x04003AD8 RID: 15064
		public const short SpookyLeggings = 1834;

		// Token: 0x04003AD9 RID: 15065
		public const short StakeLauncher = 1835;

		// Token: 0x04003ADA RID: 15066
		public const short Stake = 1836;

		// Token: 0x04003ADB RID: 15067
		public const short CursedSapling = 1837;

		// Token: 0x04003ADC RID: 15068
		public const short SpaceCreatureMask = 1838;

		// Token: 0x04003ADD RID: 15069
		public const short SpaceCreatureShirt = 1839;

		// Token: 0x04003ADE RID: 15070
		public const short SpaceCreaturePants = 1840;

		// Token: 0x04003ADF RID: 15071
		public const short WolfMask = 1841;

		// Token: 0x04003AE0 RID: 15072
		public const short WolfShirt = 1842;

		// Token: 0x04003AE1 RID: 15073
		public const short WolfPants = 1843;

		// Token: 0x04003AE2 RID: 15074
		public const short PumpkinMoonMedallion = 1844;

		// Token: 0x04003AE3 RID: 15075
		public const short NecromanticScroll = 1845;

		// Token: 0x04003AE4 RID: 15076
		public const short JackingSkeletron = 1846;

		// Token: 0x04003AE5 RID: 15077
		public const short BitterHarvest = 1847;

		// Token: 0x04003AE6 RID: 15078
		public const short BloodMoonCountess = 1848;

		// Token: 0x04003AE7 RID: 15079
		public const short HallowsEve = 1849;

		// Token: 0x04003AE8 RID: 15080
		public const short MorbidCuriosity = 1850;

		// Token: 0x04003AE9 RID: 15081
		public const short TreasureHunterShirt = 1851;

		// Token: 0x04003AEA RID: 15082
		public const short TreasureHunterPants = 1852;

		// Token: 0x04003AEB RID: 15083
		public const short DryadCoverings = 1853;

		// Token: 0x04003AEC RID: 15084
		public const short DryadLoincloth = 1854;

		// Token: 0x04003AED RID: 15085
		public const short MourningWoodTrophy = 1855;

		// Token: 0x04003AEE RID: 15086
		public const short PumpkingTrophy = 1856;

		// Token: 0x04003AEF RID: 15087
		public const short JackOLanternMask = 1857;

		// Token: 0x04003AF0 RID: 15088
		public const short SniperScope = 1858;

		// Token: 0x04003AF1 RID: 15089
		public const short HeartLantern = 1859;

		// Token: 0x04003AF2 RID: 15090
		public const short JellyfishDivingGear = 1860;

		// Token: 0x04003AF3 RID: 15091
		public const short ArcticDivingGear = 1861;

		// Token: 0x04003AF4 RID: 15092
		public const short FrostsparkBoots = 1862;

		// Token: 0x04003AF5 RID: 15093
		public const short FartInABalloon = 1863;

		// Token: 0x04003AF6 RID: 15094
		public const short PapyrusScarab = 1864;

		// Token: 0x04003AF7 RID: 15095
		public const short CelestialStone = 1865;

		// Token: 0x04003AF8 RID: 15096
		public const short Hoverboard = 1866;

		// Token: 0x04003AF9 RID: 15097
		public const short CandyCane = 1867;

		// Token: 0x04003AFA RID: 15098
		public const short SugarPlum = 1868;

		// Token: 0x04003AFB RID: 15099
		public const short Present = 1869;

		// Token: 0x04003AFC RID: 15100
		public const short RedRyder = 1870;

		// Token: 0x04003AFD RID: 15101
		public const short FestiveWings = 1871;

		// Token: 0x04003AFE RID: 15102
		public const short PineTreeBlock = 1872;

		// Token: 0x04003AFF RID: 15103
		public const short ChristmasTree = 1873;

		// Token: 0x04003B00 RID: 15104
		public const short StarTopper1 = 1874;

		// Token: 0x04003B01 RID: 15105
		public const short StarTopper2 = 1875;

		// Token: 0x04003B02 RID: 15106
		public const short StarTopper3 = 1876;

		// Token: 0x04003B03 RID: 15107
		public const short BowTopper = 1877;

		// Token: 0x04003B04 RID: 15108
		public const short WhiteGarland = 1878;

		// Token: 0x04003B05 RID: 15109
		public const short WhiteAndRedGarland = 1879;

		// Token: 0x04003B06 RID: 15110
		public const short RedGardland = 1880;

		// Token: 0x04003B07 RID: 15111
		public const short RedAndGreenGardland = 1881;

		// Token: 0x04003B08 RID: 15112
		public const short GreenGardland = 1882;

		// Token: 0x04003B09 RID: 15113
		public const short GreenAndWhiteGarland = 1883;

		// Token: 0x04003B0A RID: 15114
		public const short MulticoloredBulb = 1884;

		// Token: 0x04003B0B RID: 15115
		public const short RedBulb = 1885;

		// Token: 0x04003B0C RID: 15116
		public const short YellowBulb = 1886;

		// Token: 0x04003B0D RID: 15117
		public const short GreenBulb = 1887;

		// Token: 0x04003B0E RID: 15118
		public const short RedAndGreenBulb = 1888;

		// Token: 0x04003B0F RID: 15119
		public const short YellowAndGreenBulb = 1889;

		// Token: 0x04003B10 RID: 15120
		public const short RedAndYellowBulb = 1890;

		// Token: 0x04003B11 RID: 15121
		public const short WhiteBulb = 1891;

		// Token: 0x04003B12 RID: 15122
		public const short WhiteAndRedBulb = 1892;

		// Token: 0x04003B13 RID: 15123
		public const short WhiteAndYellowBulb = 1893;

		// Token: 0x04003B14 RID: 15124
		public const short WhiteAndGreenBulb = 1894;

		// Token: 0x04003B15 RID: 15125
		public const short MulticoloredLights = 1895;

		// Token: 0x04003B16 RID: 15126
		public const short RedLights = 1896;

		// Token: 0x04003B17 RID: 15127
		public const short GreenLights = 1897;

		// Token: 0x04003B18 RID: 15128
		public const short BlueLights = 1898;

		// Token: 0x04003B19 RID: 15129
		public const short YellowLights = 1899;

		// Token: 0x04003B1A RID: 15130
		public const short RedAndYellowLights = 1900;

		// Token: 0x04003B1B RID: 15131
		public const short RedAndGreenLights = 1901;

		// Token: 0x04003B1C RID: 15132
		public const short YellowAndGreenLights = 1902;

		// Token: 0x04003B1D RID: 15133
		public const short BlueAndGreenLights = 1903;

		// Token: 0x04003B1E RID: 15134
		public const short RedAndBlueLights = 1904;

		// Token: 0x04003B1F RID: 15135
		public const short BlueAndYellowLights = 1905;

		// Token: 0x04003B20 RID: 15136
		public const short GiantBow = 1906;

		// Token: 0x04003B21 RID: 15137
		public const short ReindeerAntlers = 1907;

		// Token: 0x04003B22 RID: 15138
		public const short Holly = 1908;

		// Token: 0x04003B23 RID: 15139
		public const short CandyCaneSword = 1909;

		// Token: 0x04003B24 RID: 15140
		public const short ElfMelter = 1910;

		// Token: 0x04003B25 RID: 15141
		public const short ChristmasPudding = 1911;

		// Token: 0x04003B26 RID: 15142
		public const short Eggnog = 1912;

		// Token: 0x04003B27 RID: 15143
		public const short StarAnise = 1913;

		// Token: 0x04003B28 RID: 15144
		public const short ReindeerBells = 1914;

		// Token: 0x04003B29 RID: 15145
		public const short CandyCaneHook = 1915;

		// Token: 0x04003B2A RID: 15146
		public const short ChristmasHook = 1916;

		// Token: 0x04003B2B RID: 15147
		public const short CnadyCanePickaxe = 1917;

		// Token: 0x04003B2C RID: 15148
		public const short FruitcakeChakram = 1918;

		// Token: 0x04003B2D RID: 15149
		public const short SugarCookie = 1919;

		// Token: 0x04003B2E RID: 15150
		public const short GingerbreadCookie = 1920;

		// Token: 0x04003B2F RID: 15151
		public const short HandWarmer = 1921;

		// Token: 0x04003B30 RID: 15152
		public const short Coal = 1922;

		// Token: 0x04003B31 RID: 15153
		public const short Toolbox = 1923;

		// Token: 0x04003B32 RID: 15154
		public const short PineDoor = 1924;

		// Token: 0x04003B33 RID: 15155
		public const short PineChair = 1925;

		// Token: 0x04003B34 RID: 15156
		public const short PineTable = 1926;

		// Token: 0x04003B35 RID: 15157
		public const short DogWhistle = 1927;

		// Token: 0x04003B36 RID: 15158
		public const short ChristmasTreeSword = 1928;

		// Token: 0x04003B37 RID: 15159
		public const short ChainGun = 1929;

		// Token: 0x04003B38 RID: 15160
		public const short Razorpine = 1930;

		// Token: 0x04003B39 RID: 15161
		public const short BlizzardStaff = 1931;

		// Token: 0x04003B3A RID: 15162
		public const short MrsClauseHat = 1932;

		// Token: 0x04003B3B RID: 15163
		public const short MrsClauseShirt = 1933;

		// Token: 0x04003B3C RID: 15164
		public const short MrsClauseHeels = 1934;

		// Token: 0x04003B3D RID: 15165
		public const short ParkaHood = 1935;

		// Token: 0x04003B3E RID: 15166
		public const short ParkaCoat = 1936;

		// Token: 0x04003B3F RID: 15167
		public const short ParkaPants = 1937;

		// Token: 0x04003B40 RID: 15168
		public const short SnowHat = 1938;

		// Token: 0x04003B41 RID: 15169
		public const short UglySweater = 1939;

		// Token: 0x04003B42 RID: 15170
		public const short TreeMask = 1940;

		// Token: 0x04003B43 RID: 15171
		public const short TreeShirt = 1941;

		// Token: 0x04003B44 RID: 15172
		public const short TreeTrunks = 1942;

		// Token: 0x04003B45 RID: 15173
		public const short ElfHat = 1943;

		// Token: 0x04003B46 RID: 15174
		public const short ElfShirt = 1944;

		// Token: 0x04003B47 RID: 15175
		public const short ElfPants = 1945;

		// Token: 0x04003B48 RID: 15176
		public const short SnowmanCannon = 1946;

		// Token: 0x04003B49 RID: 15177
		public const short NorthPole = 1947;

		// Token: 0x04003B4A RID: 15178
		public const short ChristmasTreeWallpaper = 1948;

		// Token: 0x04003B4B RID: 15179
		public const short OrnamentWallpaper = 1949;

		// Token: 0x04003B4C RID: 15180
		public const short CandyCaneWallpaper = 1950;

		// Token: 0x04003B4D RID: 15181
		public const short FestiveWallpaper = 1951;

		// Token: 0x04003B4E RID: 15182
		public const short StarsWallpaper = 1952;

		// Token: 0x04003B4F RID: 15183
		public const short SquigglesWallpaper = 1953;

		// Token: 0x04003B50 RID: 15184
		public const short SnowflakeWallpaper = 1954;

		// Token: 0x04003B51 RID: 15185
		public const short KrampusHornWallpaper = 1955;

		// Token: 0x04003B52 RID: 15186
		public const short BluegreenWallpaper = 1956;

		// Token: 0x04003B53 RID: 15187
		public const short GrinchFingerWallpaper = 1957;

		// Token: 0x04003B54 RID: 15188
		public const short NaughtyPresent = 1958;

		// Token: 0x04003B55 RID: 15189
		public const short BabyGrinchMischiefWhistle = 1959;

		// Token: 0x04003B56 RID: 15190
		public const short IceQueenTrophy = 1960;

		// Token: 0x04003B57 RID: 15191
		public const short SantaNK1Trophy = 1961;

		// Token: 0x04003B58 RID: 15192
		public const short EverscreamTrophy = 1962;

		// Token: 0x04003B59 RID: 15193
		public const short MusicBoxPumpkinMoon = 1963;

		// Token: 0x04003B5A RID: 15194
		public const short MusicBoxAltUnderground = 1964;

		// Token: 0x04003B5B RID: 15195
		public const short MusicBoxFrostMoon = 1965;

		// Token: 0x04003B5C RID: 15196
		public const short BrownPaint = 1966;

		// Token: 0x04003B5D RID: 15197
		public const short ShadowPaint = 1967;

		// Token: 0x04003B5E RID: 15198
		public const short NegativePaint = 1968;

		// Token: 0x04003B5F RID: 15199
		public const short TeamDye = 1969;

		// Token: 0x04003B60 RID: 15200
		public const short AmethystGemsparkBlock = 1970;

		// Token: 0x04003B61 RID: 15201
		public const short TopazGemsparkBlock = 1971;

		// Token: 0x04003B62 RID: 15202
		public const short SapphireGemsparkBlock = 1972;

		// Token: 0x04003B63 RID: 15203
		public const short EmeraldGemsparkBlock = 1973;

		// Token: 0x04003B64 RID: 15204
		public const short RubyGemsparkBlock = 1974;

		// Token: 0x04003B65 RID: 15205
		public const short DiamondGemsparkBlock = 1975;

		// Token: 0x04003B66 RID: 15206
		public const short AmberGemsparkBlock = 1976;

		// Token: 0x04003B67 RID: 15207
		public const short LifeHairDye = 1977;

		// Token: 0x04003B68 RID: 15208
		public const short ManaHairDye = 1978;

		// Token: 0x04003B69 RID: 15209
		public const short DepthHairDye = 1979;

		// Token: 0x04003B6A RID: 15210
		public const short MoneyHairDye = 1980;

		// Token: 0x04003B6B RID: 15211
		public const short TimeHairDye = 1981;

		// Token: 0x04003B6C RID: 15212
		public const short TeamHairDye = 1982;

		// Token: 0x04003B6D RID: 15213
		public const short BiomeHairDye = 1983;

		// Token: 0x04003B6E RID: 15214
		public const short PartyHairDye = 1984;

		// Token: 0x04003B6F RID: 15215
		public const short RainbowHairDye = 1985;

		// Token: 0x04003B70 RID: 15216
		public const short SpeedHairDye = 1986;

		// Token: 0x04003B71 RID: 15217
		public const short AngelHalo = 1987;

		// Token: 0x04003B72 RID: 15218
		public const short Fez = 1988;

		// Token: 0x04003B73 RID: 15219
		public const short Womannquin = 1989;

		// Token: 0x04003B74 RID: 15220
		public const short HairDyeRemover = 1990;

		// Token: 0x04003B75 RID: 15221
		public const short BugNet = 1991;

		// Token: 0x04003B76 RID: 15222
		public const short Firefly = 1992;

		// Token: 0x04003B77 RID: 15223
		public const short FireflyinaBottle = 1993;

		// Token: 0x04003B78 RID: 15224
		public const short MonarchButterfly = 1994;

		// Token: 0x04003B79 RID: 15225
		public const short PurpleEmperorButterfly = 1995;

		// Token: 0x04003B7A RID: 15226
		public const short RedAdmiralButterfly = 1996;

		// Token: 0x04003B7B RID: 15227
		public const short UlyssesButterfly = 1997;

		// Token: 0x04003B7C RID: 15228
		public const short SulphurButterfly = 1998;

		// Token: 0x04003B7D RID: 15229
		public const short TreeNymphButterfly = 1999;

		// Token: 0x04003B7E RID: 15230
		public const short ZebraSwallowtailButterfly = 2000;

		// Token: 0x04003B7F RID: 15231
		public const short JuliaButterfly = 2001;

		// Token: 0x04003B80 RID: 15232
		public const short Worm = 2002;

		// Token: 0x04003B81 RID: 15233
		public const short Mouse = 2003;

		// Token: 0x04003B82 RID: 15234
		public const short LightningBug = 2004;

		// Token: 0x04003B83 RID: 15235
		public const short LightningBuginaBottle = 2005;

		// Token: 0x04003B84 RID: 15236
		public const short Snail = 2006;

		// Token: 0x04003B85 RID: 15237
		public const short GlowingSnail = 2007;

		// Token: 0x04003B86 RID: 15238
		public const short FancyGreyWallpaper = 2008;

		// Token: 0x04003B87 RID: 15239
		public const short IceFloeWallpaper = 2009;

		// Token: 0x04003B88 RID: 15240
		public const short MusicWallpaper = 2010;

		// Token: 0x04003B89 RID: 15241
		public const short PurpleRainWallpaper = 2011;

		// Token: 0x04003B8A RID: 15242
		public const short RainbowWallpaper = 2012;

		// Token: 0x04003B8B RID: 15243
		public const short SparkleStoneWallpaper = 2013;

		// Token: 0x04003B8C RID: 15244
		public const short StarlitHeavenWallpaper = 2014;

		// Token: 0x04003B8D RID: 15245
		public const short Bird = 2015;

		// Token: 0x04003B8E RID: 15246
		public const short BlueJay = 2016;

		// Token: 0x04003B8F RID: 15247
		public const short Cardinal = 2017;

		// Token: 0x04003B90 RID: 15248
		public const short Squirrel = 2018;

		// Token: 0x04003B91 RID: 15249
		public const short Bunny = 2019;

		// Token: 0x04003B92 RID: 15250
		public const short CactusBookcase = 2020;

		// Token: 0x04003B93 RID: 15251
		public const short EbonwoodBookcase = 2021;

		// Token: 0x04003B94 RID: 15252
		public const short FleshBookcase = 2022;

		// Token: 0x04003B95 RID: 15253
		public const short HoneyBookcase = 2023;

		// Token: 0x04003B96 RID: 15254
		public const short SteampunkBookcase = 2024;

		// Token: 0x04003B97 RID: 15255
		public const short GlassBookcase = 2025;

		// Token: 0x04003B98 RID: 15256
		public const short RichMahoganyBookcase = 2026;

		// Token: 0x04003B99 RID: 15257
		public const short PearlwoodBookcase = 2027;

		// Token: 0x04003B9A RID: 15258
		public const short SpookyBookcase = 2028;

		// Token: 0x04003B9B RID: 15259
		public const short SkywareBookcase = 2029;

		// Token: 0x04003B9C RID: 15260
		public const short LihzahrdBookcase = 2030;

		// Token: 0x04003B9D RID: 15261
		public const short FrozenBookcase = 2031;

		// Token: 0x04003B9E RID: 15262
		public const short CactusLantern = 2032;

		// Token: 0x04003B9F RID: 15263
		public const short EbonwoodLantern = 2033;

		// Token: 0x04003BA0 RID: 15264
		public const short FleshLantern = 2034;

		// Token: 0x04003BA1 RID: 15265
		public const short HoneyLantern = 2035;

		// Token: 0x04003BA2 RID: 15266
		public const short SteampunkLantern = 2036;

		// Token: 0x04003BA3 RID: 15267
		public const short GlassLantern = 2037;

		// Token: 0x04003BA4 RID: 15268
		public const short RichMahoganyLantern = 2038;

		// Token: 0x04003BA5 RID: 15269
		public const short PearlwoodLantern = 2039;

		// Token: 0x04003BA6 RID: 15270
		public const short FrozenLantern = 2040;

		// Token: 0x04003BA7 RID: 15271
		public const short LihzahrdLantern = 2041;

		// Token: 0x04003BA8 RID: 15272
		public const short SkywareLantern = 2042;

		// Token: 0x04003BA9 RID: 15273
		public const short SpookyLantern = 2043;

		// Token: 0x04003BAA RID: 15274
		public const short FrozenDoor = 2044;

		// Token: 0x04003BAB RID: 15275
		public const short CactusCandle = 2045;

		// Token: 0x04003BAC RID: 15276
		public const short EbonwoodCandle = 2046;

		// Token: 0x04003BAD RID: 15277
		public const short FleshCandle = 2047;

		// Token: 0x04003BAE RID: 15278
		public const short GlassCandle = 2048;

		// Token: 0x04003BAF RID: 15279
		public const short FrozenCandle = 2049;

		// Token: 0x04003BB0 RID: 15280
		public const short RichMahoganyCandle = 2050;

		// Token: 0x04003BB1 RID: 15281
		public const short PearlwoodCandle = 2051;

		// Token: 0x04003BB2 RID: 15282
		public const short LihzahrdCandle = 2052;

		// Token: 0x04003BB3 RID: 15283
		public const short SkywareCandle = 2053;

		// Token: 0x04003BB4 RID: 15284
		public const short PumpkinCandle = 2054;

		// Token: 0x04003BB5 RID: 15285
		public const short CactusChandelier = 2055;

		// Token: 0x04003BB6 RID: 15286
		public const short EbonwoodChandelier = 2056;

		// Token: 0x04003BB7 RID: 15287
		public const short FleshChandelier = 2057;

		// Token: 0x04003BB8 RID: 15288
		public const short HoneyChandelier = 2058;

		// Token: 0x04003BB9 RID: 15289
		public const short FrozenChandelier = 2059;

		// Token: 0x04003BBA RID: 15290
		public const short RichMahoganyChandelier = 2060;

		// Token: 0x04003BBB RID: 15291
		public const short PearlwoodChandelier = 2061;

		// Token: 0x04003BBC RID: 15292
		public const short LihzahrdChandelier = 2062;

		// Token: 0x04003BBD RID: 15293
		public const short SkywareChandelier = 2063;

		// Token: 0x04003BBE RID: 15294
		public const short SpookyChandelier = 2064;

		// Token: 0x04003BBF RID: 15295
		public const short GlassChandelier = 2065;

		// Token: 0x04003BC0 RID: 15296
		public const short CactusBed = 2066;

		// Token: 0x04003BC1 RID: 15297
		public const short FleshBed = 2067;

		// Token: 0x04003BC2 RID: 15298
		public const short FrozenBed = 2068;

		// Token: 0x04003BC3 RID: 15299
		public const short LihzahrdBed = 2069;

		// Token: 0x04003BC4 RID: 15300
		public const short SkywareBed = 2070;

		// Token: 0x04003BC5 RID: 15301
		public const short SpookyBed = 2071;

		// Token: 0x04003BC6 RID: 15302
		public const short CactusBathtub = 2072;

		// Token: 0x04003BC7 RID: 15303
		public const short EbonwoodBathtub = 2073;

		// Token: 0x04003BC8 RID: 15304
		public const short FleshBathtub = 2074;

		// Token: 0x04003BC9 RID: 15305
		public const short GlassBathtub = 2075;

		// Token: 0x04003BCA RID: 15306
		public const short FrozenBathtub = 2076;

		// Token: 0x04003BCB RID: 15307
		public const short RichMahoganyBathtub = 2077;

		// Token: 0x04003BCC RID: 15308
		public const short PearlwoodBathtub = 2078;

		// Token: 0x04003BCD RID: 15309
		public const short LihzahrdBathtub = 2079;

		// Token: 0x04003BCE RID: 15310
		public const short SkywareBathtub = 2080;

		// Token: 0x04003BCF RID: 15311
		public const short SpookyBathtub = 2081;

		// Token: 0x04003BD0 RID: 15312
		public const short CactusLamp = 2082;

		// Token: 0x04003BD1 RID: 15313
		public const short EbonwoodLamp = 2083;

		// Token: 0x04003BD2 RID: 15314
		public const short FleshLamp = 2084;

		// Token: 0x04003BD3 RID: 15315
		public const short GlassLamp = 2085;

		// Token: 0x04003BD4 RID: 15316
		public const short FrozenLamp = 2086;

		// Token: 0x04003BD5 RID: 15317
		public const short RichMahoganyLamp = 2087;

		// Token: 0x04003BD6 RID: 15318
		public const short PearlwoodLamp = 2088;

		// Token: 0x04003BD7 RID: 15319
		public const short LihzahrdLamp = 2089;

		// Token: 0x04003BD8 RID: 15320
		public const short SkywareLamp = 2090;

		// Token: 0x04003BD9 RID: 15321
		public const short SpookyLamp = 2091;

		// Token: 0x04003BDA RID: 15322
		public const short CactusCandelabra = 2092;

		// Token: 0x04003BDB RID: 15323
		public const short EbonwoodCandelabra = 2093;

		// Token: 0x04003BDC RID: 15324
		public const short FleshCandelabra = 2094;

		// Token: 0x04003BDD RID: 15325
		public const short HoneyCandelabra = 2095;

		// Token: 0x04003BDE RID: 15326
		public const short SteampunkCandelabra = 2096;

		// Token: 0x04003BDF RID: 15327
		public const short GlassCandelabra = 2097;

		// Token: 0x04003BE0 RID: 15328
		public const short RichMahoganyCandelabra = 2098;

		// Token: 0x04003BE1 RID: 15329
		public const short PearlwoodCandelabra = 2099;

		// Token: 0x04003BE2 RID: 15330
		public const short FrozenCandelabra = 2100;

		// Token: 0x04003BE3 RID: 15331
		public const short LihzahrdCandelabra = 2101;

		// Token: 0x04003BE4 RID: 15332
		public const short SkywareCandelabra = 2102;

		// Token: 0x04003BE5 RID: 15333
		public const short SpookyCandelabra = 2103;

		// Token: 0x04003BE6 RID: 15334
		public const short BrainMask = 2104;

		// Token: 0x04003BE7 RID: 15335
		public const short FleshMask = 2105;

		// Token: 0x04003BE8 RID: 15336
		public const short TwinMask = 2106;

		// Token: 0x04003BE9 RID: 15337
		public const short SkeletronPrimeMask = 2107;

		// Token: 0x04003BEA RID: 15338
		public const short BeeMask = 2108;

		// Token: 0x04003BEB RID: 15339
		public const short PlanteraMask = 2109;

		// Token: 0x04003BEC RID: 15340
		public const short GolemMask = 2110;

		// Token: 0x04003BED RID: 15341
		public const short EaterMask = 2111;

		// Token: 0x04003BEE RID: 15342
		public const short EyeMask = 2112;

		// Token: 0x04003BEF RID: 15343
		public const short DestroyerMask = 2113;

		// Token: 0x04003BF0 RID: 15344
		public const short BlacksmithRack = 2114;

		// Token: 0x04003BF1 RID: 15345
		public const short CarpentryRack = 2115;

		// Token: 0x04003BF2 RID: 15346
		public const short HelmetRack = 2116;

		// Token: 0x04003BF3 RID: 15347
		public const short SpearRack = 2117;

		// Token: 0x04003BF4 RID: 15348
		public const short SwordRack = 2118;

		// Token: 0x04003BF5 RID: 15349
		public const short StoneSlab = 2119;

		// Token: 0x04003BF6 RID: 15350
		public const short SandstoneSlab = 2120;

		// Token: 0x04003BF7 RID: 15351
		public const short Frog = 2121;

		// Token: 0x04003BF8 RID: 15352
		public const short MallardDuck = 2122;

		// Token: 0x04003BF9 RID: 15353
		public const short Duck = 2123;

		// Token: 0x04003BFA RID: 15354
		public const short HoneyBathtub = 2124;

		// Token: 0x04003BFB RID: 15355
		public const short SteampunkBathtub = 2125;

		// Token: 0x04003BFC RID: 15356
		public const short LivingWoodBathtub = 2126;

		// Token: 0x04003BFD RID: 15357
		public const short ShadewoodBathtub = 2127;

		// Token: 0x04003BFE RID: 15358
		public const short BoneBathtub = 2128;

		// Token: 0x04003BFF RID: 15359
		public const short HoneyLamp = 2129;

		// Token: 0x04003C00 RID: 15360
		public const short SteampunkLamp = 2130;

		// Token: 0x04003C01 RID: 15361
		public const short LivingWoodLamp = 2131;

		// Token: 0x04003C02 RID: 15362
		public const short ShadewoodLamp = 2132;

		// Token: 0x04003C03 RID: 15363
		public const short GoldenLamp = 2133;

		// Token: 0x04003C04 RID: 15364
		public const short BoneLamp = 2134;

		// Token: 0x04003C05 RID: 15365
		public const short LivingWoodBookcase = 2135;

		// Token: 0x04003C06 RID: 15366
		public const short ShadewoodBookcase = 2136;

		// Token: 0x04003C07 RID: 15367
		public const short GoldenBookcase = 2137;

		// Token: 0x04003C08 RID: 15368
		public const short BoneBookcase = 2138;

		// Token: 0x04003C09 RID: 15369
		public const short LivingWoodBed = 2139;

		// Token: 0x04003C0A RID: 15370
		public const short BoneBed = 2140;

		// Token: 0x04003C0B RID: 15371
		public const short LivingWoodChandelier = 2141;

		// Token: 0x04003C0C RID: 15372
		public const short ShadewoodChandelier = 2142;

		// Token: 0x04003C0D RID: 15373
		public const short GoldenChandelier = 2143;

		// Token: 0x04003C0E RID: 15374
		public const short BoneChandelier = 2144;

		// Token: 0x04003C0F RID: 15375
		public const short LivingWoodLantern = 2145;

		// Token: 0x04003C10 RID: 15376
		public const short ShadewoodLantern = 2146;

		// Token: 0x04003C11 RID: 15377
		public const short GoldenLantern = 2147;

		// Token: 0x04003C12 RID: 15378
		public const short BoneLantern = 2148;

		// Token: 0x04003C13 RID: 15379
		public const short LivingWoodCandelabra = 2149;

		// Token: 0x04003C14 RID: 15380
		public const short ShadewoodCandelabra = 2150;

		// Token: 0x04003C15 RID: 15381
		public const short GoldenCandelabra = 2151;

		// Token: 0x04003C16 RID: 15382
		public const short BoneCandelabra = 2152;

		// Token: 0x04003C17 RID: 15383
		public const short LivingWoodCandle = 2153;

		// Token: 0x04003C18 RID: 15384
		public const short ShadewoodCandle = 2154;

		// Token: 0x04003C19 RID: 15385
		public const short GoldenCandle = 2155;

		// Token: 0x04003C1A RID: 15386
		public const short BlackScorpion = 2156;

		// Token: 0x04003C1B RID: 15387
		public const short Scorpion = 2157;

		// Token: 0x04003C1C RID: 15388
		public const short BubbleWallpaper = 2158;

		// Token: 0x04003C1D RID: 15389
		public const short CopperPipeWallpaper = 2159;

		// Token: 0x04003C1E RID: 15390
		public const short DuckyWallpaper = 2160;

		// Token: 0x04003C1F RID: 15391
		public const short FrostCore = 2161;

		// Token: 0x04003C20 RID: 15392
		public const short BunnyCage = 2162;

		// Token: 0x04003C21 RID: 15393
		public const short SquirrelCage = 2163;

		// Token: 0x04003C22 RID: 15394
		public const short MallardDuckCage = 2164;

		// Token: 0x04003C23 RID: 15395
		public const short DuckCage = 2165;

		// Token: 0x04003C24 RID: 15396
		public const short BirdCage = 2166;

		// Token: 0x04003C25 RID: 15397
		public const short BlueJayCage = 2167;

		// Token: 0x04003C26 RID: 15398
		public const short CardinalCage = 2168;

		// Token: 0x04003C27 RID: 15399
		public const short WaterfallWall = 2169;

		// Token: 0x04003C28 RID: 15400
		public const short LavafallWall = 2170;

		// Token: 0x04003C29 RID: 15401
		public const short CrimsonSeeds = 2171;

		// Token: 0x04003C2A RID: 15402
		public const short HeavyWorkBench = 2172;

		// Token: 0x04003C2B RID: 15403
		public const short CopperPlating = 2173;

		// Token: 0x04003C2C RID: 15404
		public const short SnailCage = 2174;

		// Token: 0x04003C2D RID: 15405
		public const short GlowingSnailCage = 2175;

		// Token: 0x04003C2E RID: 15406
		public const short ShroomiteDiggingClaw = 2176;

		// Token: 0x04003C2F RID: 15407
		public const short AmmoBox = 2177;

		// Token: 0x04003C30 RID: 15408
		public const short MonarchButterflyJar = 2178;

		// Token: 0x04003C31 RID: 15409
		public const short PurpleEmperorButterflyJar = 2179;

		// Token: 0x04003C32 RID: 15410
		public const short RedAdmiralButterflyJar = 2180;

		// Token: 0x04003C33 RID: 15411
		public const short UlyssesButterflyJar = 2181;

		// Token: 0x04003C34 RID: 15412
		public const short SulphurButterflyJar = 2182;

		// Token: 0x04003C35 RID: 15413
		public const short TreeNymphButterflyJar = 2183;

		// Token: 0x04003C36 RID: 15414
		public const short ZebraSwallowtailButterflyJar = 2184;

		// Token: 0x04003C37 RID: 15415
		public const short JuliaButterflyJar = 2185;

		// Token: 0x04003C38 RID: 15416
		public const short ScorpionCage = 2186;

		// Token: 0x04003C39 RID: 15417
		public const short BlackScorpionCage = 2187;

		// Token: 0x04003C3A RID: 15418
		public const short VenomStaff = 2188;

		// Token: 0x04003C3B RID: 15419
		public const short SpectreMask = 2189;

		// Token: 0x04003C3C RID: 15420
		public const short FrogCage = 2190;

		// Token: 0x04003C3D RID: 15421
		public const short MouseCage = 2191;

		// Token: 0x04003C3E RID: 15422
		public const short BoneWelder = 2192;

		// Token: 0x04003C3F RID: 15423
		public const short FleshCloningVaat = 2193;

		// Token: 0x04003C40 RID: 15424
		public const short GlassKiln = 2194;

		// Token: 0x04003C41 RID: 15425
		public const short LihzahrdFurnace = 2195;

		// Token: 0x04003C42 RID: 15426
		public const short LivingLoom = 2196;

		// Token: 0x04003C43 RID: 15427
		public const short SkyMill = 2197;

		// Token: 0x04003C44 RID: 15428
		public const short IceMachine = 2198;

		// Token: 0x04003C45 RID: 15429
		public const short BeetleHelmet = 2199;

		// Token: 0x04003C46 RID: 15430
		public const short BeetleScaleMail = 2200;

		// Token: 0x04003C47 RID: 15431
		public const short BeetleShell = 2201;

		// Token: 0x04003C48 RID: 15432
		public const short BeetleLeggings = 2202;

		// Token: 0x04003C49 RID: 15433
		public const short SteampunkBoiler = 2203;

		// Token: 0x04003C4A RID: 15434
		public const short HoneyDispenser = 2204;

		// Token: 0x04003C4B RID: 15435
		public const short Penguin = 2205;

		// Token: 0x04003C4C RID: 15436
		public const short PenguinCage = 2206;

		// Token: 0x04003C4D RID: 15437
		public const short WormCage = 2207;

		// Token: 0x04003C4E RID: 15438
		public const short Terrarium = 2208;

		// Token: 0x04003C4F RID: 15439
		public const short SuperManaPotion = 2209;

		// Token: 0x04003C50 RID: 15440
		public const short EbonwoodFence = 2210;

		// Token: 0x04003C51 RID: 15441
		public const short RichMahoganyFence = 2211;

		// Token: 0x04003C52 RID: 15442
		public const short PearlwoodFence = 2212;

		// Token: 0x04003C53 RID: 15443
		public const short ShadewoodFence = 2213;

		// Token: 0x04003C54 RID: 15444
		public const short BrickLayer = 2214;

		// Token: 0x04003C55 RID: 15445
		public const short ExtendoGrip = 2215;

		// Token: 0x04003C56 RID: 15446
		public const short PaintSprayer = 2216;

		// Token: 0x04003C57 RID: 15447
		public const short PortableCementMixer = 2217;

		// Token: 0x04003C58 RID: 15448
		public const short BeetleHusk = 2218;

		// Token: 0x04003C59 RID: 15449
		public const short CelestialMagnet = 2219;

		// Token: 0x04003C5A RID: 15450
		public const short CelestialEmblem = 2220;

		// Token: 0x04003C5B RID: 15451
		public const short CelestialCuffs = 2221;

		// Token: 0x04003C5C RID: 15452
		public const short PeddlersHat = 2222;

		// Token: 0x04003C5D RID: 15453
		public const short PulseBow = 2223;

		// Token: 0x04003C5E RID: 15454
		public const short DynastyChandelier = 2224;

		// Token: 0x04003C5F RID: 15455
		public const short DynastyLamp = 2225;

		// Token: 0x04003C60 RID: 15456
		public const short DynastyLantern = 2226;

		// Token: 0x04003C61 RID: 15457
		public const short DynastyCandelabra = 2227;

		// Token: 0x04003C62 RID: 15458
		public const short DynastyChair = 2228;

		// Token: 0x04003C63 RID: 15459
		public const short DynastyWorkBench = 2229;

		// Token: 0x04003C64 RID: 15460
		public const short DynastyChest = 2230;

		// Token: 0x04003C65 RID: 15461
		public const short DynastyBed = 2231;

		// Token: 0x04003C66 RID: 15462
		public const short DynastyBathtub = 2232;

		// Token: 0x04003C67 RID: 15463
		public const short DynastyBookcase = 2233;

		// Token: 0x04003C68 RID: 15464
		public const short DynastyCup = 2234;

		// Token: 0x04003C69 RID: 15465
		public const short DynastyBowl = 2235;

		// Token: 0x04003C6A RID: 15466
		public const short DynastyCandle = 2236;

		// Token: 0x04003C6B RID: 15467
		public const short DynastyClock = 2237;

		// Token: 0x04003C6C RID: 15468
		public const short GoldenClock = 2238;

		// Token: 0x04003C6D RID: 15469
		public const short GlassClock = 2239;

		// Token: 0x04003C6E RID: 15470
		public const short HoneyClock = 2240;

		// Token: 0x04003C6F RID: 15471
		public const short SteampunkClock = 2241;

		// Token: 0x04003C70 RID: 15472
		public const short FancyDishes = 2242;

		// Token: 0x04003C71 RID: 15473
		public const short GlassBowl = 2243;

		// Token: 0x04003C72 RID: 15474
		public const short WineGlass = 2244;

		// Token: 0x04003C73 RID: 15475
		public const short LivingWoodPiano = 2245;

		// Token: 0x04003C74 RID: 15476
		public const short FleshPiano = 2246;

		// Token: 0x04003C75 RID: 15477
		public const short FrozenPiano = 2247;

		// Token: 0x04003C76 RID: 15478
		public const short FrozenTable = 2248;

		// Token: 0x04003C77 RID: 15479
		public const short HoneyChest = 2249;

		// Token: 0x04003C78 RID: 15480
		public const short SteampunkChest = 2250;

		// Token: 0x04003C79 RID: 15481
		public const short HoneyWorkBench = 2251;

		// Token: 0x04003C7A RID: 15482
		public const short FrozenWorkBench = 2252;

		// Token: 0x04003C7B RID: 15483
		public const short SteampunkWorkBench = 2253;

		// Token: 0x04003C7C RID: 15484
		public const short GlassPiano = 2254;

		// Token: 0x04003C7D RID: 15485
		public const short HoneyPiano = 2255;

		// Token: 0x04003C7E RID: 15486
		public const short SteampunkPiano = 2256;

		// Token: 0x04003C7F RID: 15487
		public const short HoneyCup = 2257;

		// Token: 0x04003C80 RID: 15488
		public const short SteampunkCup = 2258;

		// Token: 0x04003C81 RID: 15489
		public const short DynastyTable = 2259;

		// Token: 0x04003C82 RID: 15490
		public const short DynastyWood = 2260;

		// Token: 0x04003C83 RID: 15491
		public const short RedDynastyShingles = 2261;

		// Token: 0x04003C84 RID: 15492
		public const short BlueDynastyShingles = 2262;

		// Token: 0x04003C85 RID: 15493
		public const short WhiteDynastyWall = 2263;

		// Token: 0x04003C86 RID: 15494
		public const short BlueDynastyWall = 2264;

		// Token: 0x04003C87 RID: 15495
		public const short DynastyDoor = 2265;

		// Token: 0x04003C88 RID: 15496
		public const short Sake = 2266;

		// Token: 0x04003C89 RID: 15497
		public const short PadThai = 2267;

		// Token: 0x04003C8A RID: 15498
		public const short Pho = 2268;

		// Token: 0x04003C8B RID: 15499
		public const short Revolver = 2269;

		// Token: 0x04003C8C RID: 15500
		public const short Gatligator = 2270;

		// Token: 0x04003C8D RID: 15501
		public const short ArcaneRuneWall = 2271;

		// Token: 0x04003C8E RID: 15502
		public const short WaterGun = 2272;

		// Token: 0x04003C8F RID: 15503
		public const short Katana = 2273;

		// Token: 0x04003C90 RID: 15504
		public const short UltrabrightTorch = 2274;

		// Token: 0x04003C91 RID: 15505
		public const short MagicHat = 2275;

		// Token: 0x04003C92 RID: 15506
		public const short DiamondRing = 2276;

		// Token: 0x04003C93 RID: 15507
		public const short Gi = 2277;

		// Token: 0x04003C94 RID: 15508
		public const short Kimono = 2278;

		// Token: 0x04003C95 RID: 15509
		public const short GypsyRobe = 2279;

		// Token: 0x04003C96 RID: 15510
		public const short BeetleWings = 2280;

		// Token: 0x04003C97 RID: 15511
		public const short TigerSkin = 2281;

		// Token: 0x04003C98 RID: 15512
		public const short LeopardSkin = 2282;

		// Token: 0x04003C99 RID: 15513
		public const short ZebraSkin = 2283;

		// Token: 0x04003C9A RID: 15514
		public const short CrimsonCloak = 2284;

		// Token: 0x04003C9B RID: 15515
		public const short MysteriousCape = 2285;

		// Token: 0x04003C9C RID: 15516
		public const short RedCape = 2286;

		// Token: 0x04003C9D RID: 15517
		public const short WinterCape = 2287;

		// Token: 0x04003C9E RID: 15518
		public const short FrozenChair = 2288;

		// Token: 0x04003C9F RID: 15519
		public const short WoodFishingPole = 2289;

		// Token: 0x04003CA0 RID: 15520
		public const short Bass = 2290;

		// Token: 0x04003CA1 RID: 15521
		public const short ReinforcedFishingPole = 2291;

		// Token: 0x04003CA2 RID: 15522
		public const short FiberglassFishingPole = 2292;

		// Token: 0x04003CA3 RID: 15523
		public const short FisherofSouls = 2293;

		// Token: 0x04003CA4 RID: 15524
		public const short GoldenFishingRod = 2294;

		// Token: 0x04003CA5 RID: 15525
		public const short MechanicsRod = 2295;

		// Token: 0x04003CA6 RID: 15526
		public const short SittingDucksFishingRod = 2296;

		// Token: 0x04003CA7 RID: 15527
		public const short Trout = 2297;

		// Token: 0x04003CA8 RID: 15528
		public const short Salmon = 2298;

		// Token: 0x04003CA9 RID: 15529
		public const short AtlanticCod = 2299;

		// Token: 0x04003CAA RID: 15530
		public const short Tuna = 2300;

		// Token: 0x04003CAB RID: 15531
		public const short RedSnapper = 2301;

		// Token: 0x04003CAC RID: 15532
		public const short NeonTetra = 2302;

		// Token: 0x04003CAD RID: 15533
		public const short ArmoredCavefish = 2303;

		// Token: 0x04003CAE RID: 15534
		public const short Damselfish = 2304;

		// Token: 0x04003CAF RID: 15535
		public const short CrimsonTigerfish = 2305;

		// Token: 0x04003CB0 RID: 15536
		public const short FrostMinnow = 2306;

		// Token: 0x04003CB1 RID: 15537
		public const short PrincessFish = 2307;

		// Token: 0x04003CB2 RID: 15538
		public const short GoldenCarp = 2308;

		// Token: 0x04003CB3 RID: 15539
		public const short SpecularFish = 2309;

		// Token: 0x04003CB4 RID: 15540
		public const short Prismite = 2310;

		// Token: 0x04003CB5 RID: 15541
		public const short VariegatedLardfish = 2311;

		// Token: 0x04003CB6 RID: 15542
		public const short FlarefinKoi = 2312;

		// Token: 0x04003CB7 RID: 15543
		public const short DoubleCod = 2313;

		// Token: 0x04003CB8 RID: 15544
		public const short Honeyfin = 2314;

		// Token: 0x04003CB9 RID: 15545
		public const short Obsidifish = 2315;

		// Token: 0x04003CBA RID: 15546
		public const short Shrimp = 2316;

		// Token: 0x04003CBB RID: 15547
		public const short ChaosFish = 2317;

		// Token: 0x04003CBC RID: 15548
		public const short Ebonkoi = 2318;

		// Token: 0x04003CBD RID: 15549
		public const short Hemopiranha = 2319;

		// Token: 0x04003CBE RID: 15550
		public const short Rockfish = 2320;

		// Token: 0x04003CBF RID: 15551
		public const short Stinkfish = 2321;

		// Token: 0x04003CC0 RID: 15552
		public const short MiningPotion = 2322;

		// Token: 0x04003CC1 RID: 15553
		public const short HeartreachPotion = 2323;

		// Token: 0x04003CC2 RID: 15554
		public const short CalmingPotion = 2324;

		// Token: 0x04003CC3 RID: 15555
		public const short BuilderPotion = 2325;

		// Token: 0x04003CC4 RID: 15556
		public const short TitanPotion = 2326;

		// Token: 0x04003CC5 RID: 15557
		public const short FlipperPotion = 2327;

		// Token: 0x04003CC6 RID: 15558
		public const short SummoningPotion = 2328;

		// Token: 0x04003CC7 RID: 15559
		public const short TrapsightPotion = 2329;

		// Token: 0x04003CC8 RID: 15560
		public const short PurpleClubberfish = 2330;

		// Token: 0x04003CC9 RID: 15561
		public const short ObsidianSwordfish = 2331;

		// Token: 0x04003CCA RID: 15562
		public const short Swordfish = 2332;

		// Token: 0x04003CCB RID: 15563
		public const short IronFence = 2333;

		// Token: 0x04003CCC RID: 15564
		public const short WoodenCrate = 2334;

		// Token: 0x04003CCD RID: 15565
		public const short IronCrate = 2335;

		// Token: 0x04003CCE RID: 15566
		public const short GoldenCrate = 2336;

		// Token: 0x04003CCF RID: 15567
		public const short OldShoe = 2337;

		// Token: 0x04003CD0 RID: 15568
		public const short FishingSeaweed = 2338;

		// Token: 0x04003CD1 RID: 15569
		public const short TinCan = 2339;

		// Token: 0x04003CD2 RID: 15570
		public const short MinecartTrack = 2340;

		// Token: 0x04003CD3 RID: 15571
		public const short ReaverShark = 2341;

		// Token: 0x04003CD4 RID: 15572
		public const short SawtoothShark = 2342;

		// Token: 0x04003CD5 RID: 15573
		public const short Minecart = 2343;

		// Token: 0x04003CD6 RID: 15574
		public const short AmmoReservationPotion = 2344;

		// Token: 0x04003CD7 RID: 15575
		public const short LifeforcePotion = 2345;

		// Token: 0x04003CD8 RID: 15576
		public const short EndurancePotion = 2346;

		// Token: 0x04003CD9 RID: 15577
		public const short RagePotion = 2347;

		// Token: 0x04003CDA RID: 15578
		public const short InfernoPotion = 2348;

		// Token: 0x04003CDB RID: 15579
		public const short WrathPotion = 2349;

		// Token: 0x04003CDC RID: 15580
		public const short RecallPotion = 2350;

		// Token: 0x04003CDD RID: 15581
		public const short TeleportationPotion = 2351;

		// Token: 0x04003CDE RID: 15582
		public const short LovePotion = 2352;

		// Token: 0x04003CDF RID: 15583
		public const short StinkPotion = 2353;

		// Token: 0x04003CE0 RID: 15584
		public const short FishingPotion = 2354;

		// Token: 0x04003CE1 RID: 15585
		public const short SonarPotion = 2355;

		// Token: 0x04003CE2 RID: 15586
		public const short CratePotion = 2356;

		// Token: 0x04003CE3 RID: 15587
		public const short ShiverthornSeeds = 2357;

		// Token: 0x04003CE4 RID: 15588
		public const short Shiverthorn = 2358;

		// Token: 0x04003CE5 RID: 15589
		public const short WarmthPotion = 2359;

		// Token: 0x04003CE6 RID: 15590
		public const short FishHook = 2360;

		// Token: 0x04003CE7 RID: 15591
		public const short BeeHeadgear = 2361;

		// Token: 0x04003CE8 RID: 15592
		public const short BeeBreastplate = 2362;

		// Token: 0x04003CE9 RID: 15593
		public const short BeeGreaves = 2363;

		// Token: 0x04003CEA RID: 15594
		public const short HornetStaff = 2364;

		// Token: 0x04003CEB RID: 15595
		public const short ImpStaff = 2365;

		// Token: 0x04003CEC RID: 15596
		public const short QueenSpiderStaff = 2366;

		// Token: 0x04003CED RID: 15597
		public const short AnglerHat = 2367;

		// Token: 0x04003CEE RID: 15598
		public const short AnglerVest = 2368;

		// Token: 0x04003CEF RID: 15599
		public const short AnglerPants = 2369;

		// Token: 0x04003CF0 RID: 15600
		public const short SpiderMask = 2370;

		// Token: 0x04003CF1 RID: 15601
		public const short SpiderBreastplate = 2371;

		// Token: 0x04003CF2 RID: 15602
		public const short SpiderGreaves = 2372;

		// Token: 0x04003CF3 RID: 15603
		public const short HighTestFishingLine = 2373;

		// Token: 0x04003CF4 RID: 15604
		public const short AnglerEarring = 2374;

		// Token: 0x04003CF5 RID: 15605
		public const short TackleBox = 2375;

		// Token: 0x04003CF6 RID: 15606
		public const short BlueDungeonPiano = 2376;

		// Token: 0x04003CF7 RID: 15607
		public const short GreenDungeonPiano = 2377;

		// Token: 0x04003CF8 RID: 15608
		public const short PinkDungeonPiano = 2378;

		// Token: 0x04003CF9 RID: 15609
		public const short GoldenPiano = 2379;

		// Token: 0x04003CFA RID: 15610
		public const short ObsidianPiano = 2380;

		// Token: 0x04003CFB RID: 15611
		public const short BonePiano = 2381;

		// Token: 0x04003CFC RID: 15612
		public const short CactusPiano = 2382;

		// Token: 0x04003CFD RID: 15613
		public const short SpookyPiano = 2383;

		// Token: 0x04003CFE RID: 15614
		public const short SkywarePiano = 2384;

		// Token: 0x04003CFF RID: 15615
		public const short LihzahrdPiano = 2385;

		// Token: 0x04003D00 RID: 15616
		public const short BlueDungeonDresser = 2386;

		// Token: 0x04003D01 RID: 15617
		public const short GreenDungeonDresser = 2387;

		// Token: 0x04003D02 RID: 15618
		public const short PinkDungeonDresser = 2388;

		// Token: 0x04003D03 RID: 15619
		public const short GoldenDresser = 2389;

		// Token: 0x04003D04 RID: 15620
		public const short ObsidianDresser = 2390;

		// Token: 0x04003D05 RID: 15621
		public const short BoneDresser = 2391;

		// Token: 0x04003D06 RID: 15622
		public const short CactusDresser = 2392;

		// Token: 0x04003D07 RID: 15623
		public const short SpookyDresser = 2393;

		// Token: 0x04003D08 RID: 15624
		public const short SkywareDresser = 2394;

		// Token: 0x04003D09 RID: 15625
		public const short HoneyDresser = 2395;

		// Token: 0x04003D0A RID: 15626
		public const short LihzahrdDresser = 2396;

		// Token: 0x04003D0B RID: 15627
		public const short Sofa = 2397;

		// Token: 0x04003D0C RID: 15628
		public const short EbonwoodSofa = 2398;

		// Token: 0x04003D0D RID: 15629
		public const short RichMahoganySofa = 2399;

		// Token: 0x04003D0E RID: 15630
		public const short PearlwoodSofa = 2400;

		// Token: 0x04003D0F RID: 15631
		public const short ShadewoodSofa = 2401;

		// Token: 0x04003D10 RID: 15632
		public const short BlueDungeonSofa = 2402;

		// Token: 0x04003D11 RID: 15633
		public const short GreenDungeonSofa = 2403;

		// Token: 0x04003D12 RID: 15634
		public const short PinkDungeonSofa = 2404;

		// Token: 0x04003D13 RID: 15635
		public const short GoldenSofa = 2405;

		// Token: 0x04003D14 RID: 15636
		public const short ObsidianSofa = 2406;

		// Token: 0x04003D15 RID: 15637
		public const short BoneSofa = 2407;

		// Token: 0x04003D16 RID: 15638
		public const short CactusSofa = 2408;

		// Token: 0x04003D17 RID: 15639
		public const short SpookySofa = 2409;

		// Token: 0x04003D18 RID: 15640
		public const short SkywareSofa = 2410;

		// Token: 0x04003D19 RID: 15641
		public const short HoneySofa = 2411;

		// Token: 0x04003D1A RID: 15642
		public const short SteampunkSofa = 2412;

		// Token: 0x04003D1B RID: 15643
		public const short MushroomSofa = 2413;

		// Token: 0x04003D1C RID: 15644
		public const short GlassSofa = 2414;

		// Token: 0x04003D1D RID: 15645
		public const short PumpkinSofa = 2415;

		// Token: 0x04003D1E RID: 15646
		public const short LihzahrdSofa = 2416;

		// Token: 0x04003D1F RID: 15647
		public const short SeashellHairpin = 2417;

		// Token: 0x04003D20 RID: 15648
		public const short MermaidAdornment = 2418;

		// Token: 0x04003D21 RID: 15649
		public const short MermaidTail = 2419;

		// Token: 0x04003D22 RID: 15650
		public const short ZephyrFish = 2420;

		// Token: 0x04003D23 RID: 15651
		public const short Fleshcatcher = 2421;

		// Token: 0x04003D24 RID: 15652
		public const short HotlineFishingHook = 2422;

		// Token: 0x04003D25 RID: 15653
		public const short FrogLeg = 2423;

		// Token: 0x04003D26 RID: 15654
		public const short Anchor = 2424;

		// Token: 0x04003D27 RID: 15655
		public const short CookedFish = 2425;

		// Token: 0x04003D28 RID: 15656
		public const short CookedShrimp = 2426;

		// Token: 0x04003D29 RID: 15657
		public const short Sashimi = 2427;

		// Token: 0x04003D2A RID: 15658
		public const short FuzzyCarrot = 2428;

		// Token: 0x04003D2B RID: 15659
		public const short ScalyTruffle = 2429;

		// Token: 0x04003D2C RID: 15660
		public const short SlimySaddle = 2430;

		// Token: 0x04003D2D RID: 15661
		public const short BeeWax = 2431;

		// Token: 0x04003D2E RID: 15662
		public const short CopperPlatingWall = 2432;

		// Token: 0x04003D2F RID: 15663
		public const short StoneSlabWall = 2433;

		// Token: 0x04003D30 RID: 15664
		public const short Sail = 2434;

		// Token: 0x04003D31 RID: 15665
		public const short CoralstoneBlock = 2435;

		// Token: 0x04003D32 RID: 15666
		public const short BlueJellyfish = 2436;

		// Token: 0x04003D33 RID: 15667
		public const short GreenJellyfish = 2437;

		// Token: 0x04003D34 RID: 15668
		public const short PinkJellyfish = 2438;

		// Token: 0x04003D35 RID: 15669
		public const short BlueJellyfishJar = 2439;

		// Token: 0x04003D36 RID: 15670
		public const short GreenJellyfishJar = 2440;

		// Token: 0x04003D37 RID: 15671
		public const short PinkJellyfishJar = 2441;

		// Token: 0x04003D38 RID: 15672
		public const short LifePreserver = 2442;

		// Token: 0x04003D39 RID: 15673
		public const short ShipsWheel = 2443;

		// Token: 0x04003D3A RID: 15674
		public const short CompassRose = 2444;

		// Token: 0x04003D3B RID: 15675
		public const short WallAnchor = 2445;

		// Token: 0x04003D3C RID: 15676
		public const short GoldfishTrophy = 2446;

		// Token: 0x04003D3D RID: 15677
		public const short BunnyfishTrophy = 2447;

		// Token: 0x04003D3E RID: 15678
		public const short SwordfishTrophy = 2448;

		// Token: 0x04003D3F RID: 15679
		public const short SharkteethTrophy = 2449;

		// Token: 0x04003D40 RID: 15680
		public const short Batfish = 2450;

		// Token: 0x04003D41 RID: 15681
		public const short BumblebeeTuna = 2451;

		// Token: 0x04003D42 RID: 15682
		public const short Catfish = 2452;

		// Token: 0x04003D43 RID: 15683
		public const short Cloudfish = 2453;

		// Token: 0x04003D44 RID: 15684
		public const short Cursedfish = 2454;

		// Token: 0x04003D45 RID: 15685
		public const short Dirtfish = 2455;

		// Token: 0x04003D46 RID: 15686
		public const short DynamiteFish = 2456;

		// Token: 0x04003D47 RID: 15687
		public const short EaterofPlankton = 2457;

		// Token: 0x04003D48 RID: 15688
		public const short FallenStarfish = 2458;

		// Token: 0x04003D49 RID: 15689
		public const short TheFishofCthulu = 2459;

		// Token: 0x04003D4A RID: 15690
		public const short Fishotron = 2460;

		// Token: 0x04003D4B RID: 15691
		public const short Harpyfish = 2461;

		// Token: 0x04003D4C RID: 15692
		public const short Hungerfish = 2462;

		// Token: 0x04003D4D RID: 15693
		public const short Ichorfish = 2463;

		// Token: 0x04003D4E RID: 15694
		public const short Jewelfish = 2464;

		// Token: 0x04003D4F RID: 15695
		public const short MirageFish = 2465;

		// Token: 0x04003D50 RID: 15696
		public const short MutantFlinxfin = 2466;

		// Token: 0x04003D51 RID: 15697
		public const short Pengfish = 2467;

		// Token: 0x04003D52 RID: 15698
		public const short Pixiefish = 2468;

		// Token: 0x04003D53 RID: 15699
		public const short Spiderfish = 2469;

		// Token: 0x04003D54 RID: 15700
		public const short TundraTrout = 2470;

		// Token: 0x04003D55 RID: 15701
		public const short UnicornFish = 2471;

		// Token: 0x04003D56 RID: 15702
		public const short GuideVoodooFish = 2472;

		// Token: 0x04003D57 RID: 15703
		public const short Wyverntail = 2473;

		// Token: 0x04003D58 RID: 15704
		public const short ZombieFish = 2474;

		// Token: 0x04003D59 RID: 15705
		public const short AmanitaFungifin = 2475;

		// Token: 0x04003D5A RID: 15706
		public const short Angelfish = 2476;

		// Token: 0x04003D5B RID: 15707
		public const short BloodyManowar = 2477;

		// Token: 0x04003D5C RID: 15708
		public const short Bonefish = 2478;

		// Token: 0x04003D5D RID: 15709
		public const short Bunnyfish = 2479;

		// Token: 0x04003D5E RID: 15710
		public const short CapnTunabeard = 2480;

		// Token: 0x04003D5F RID: 15711
		public const short Clownfish = 2481;

		// Token: 0x04003D60 RID: 15712
		public const short DemonicHellfish = 2482;

		// Token: 0x04003D61 RID: 15713
		public const short Derpfish = 2483;

		// Token: 0x04003D62 RID: 15714
		public const short Fishron = 2484;

		// Token: 0x04003D63 RID: 15715
		public const short InfectedScabbardfish = 2485;

		// Token: 0x04003D64 RID: 15716
		public const short Mudfish = 2486;

		// Token: 0x04003D65 RID: 15717
		public const short Slimefish = 2487;

		// Token: 0x04003D66 RID: 15718
		public const short TropicalBarracuda = 2488;

		// Token: 0x04003D67 RID: 15719
		public const short KingSlimeTrophy = 2489;

		// Token: 0x04003D68 RID: 15720
		public const short ShipInABottle = 2490;

		// Token: 0x04003D69 RID: 15721
		public const short HardySaddle = 2491;

		// Token: 0x04003D6A RID: 15722
		public const short PressureTrack = 2492;

		// Token: 0x04003D6B RID: 15723
		public const short KingSlimeMask = 2493;

		// Token: 0x04003D6C RID: 15724
		public const short FinWings = 2494;

		// Token: 0x04003D6D RID: 15725
		public const short TreasureMap = 2495;

		// Token: 0x04003D6E RID: 15726
		public const short SeaweedPlanter = 2496;

		// Token: 0x04003D6F RID: 15727
		public const short PillaginMePixels = 2497;

		// Token: 0x04003D70 RID: 15728
		public const short FishCostumeMask = 2498;

		// Token: 0x04003D71 RID: 15729
		public const short FishCostumeShirt = 2499;

		// Token: 0x04003D72 RID: 15730
		public const short FishCostumeFinskirt = 2500;

		// Token: 0x04003D73 RID: 15731
		public const short GingerBeard = 2501;

		// Token: 0x04003D74 RID: 15732
		public const short HoneyedGoggles = 2502;

		// Token: 0x04003D75 RID: 15733
		public const short BorealWood = 2503;

		// Token: 0x04003D76 RID: 15734
		public const short PalmWood = 2504;

		// Token: 0x04003D77 RID: 15735
		public const short BorealWoodWall = 2505;

		// Token: 0x04003D78 RID: 15736
		public const short PalmWoodWall = 2506;

		// Token: 0x04003D79 RID: 15737
		public const short BorealWoodFence = 2507;

		// Token: 0x04003D7A RID: 15738
		public const short PalmWoodFence = 2508;

		// Token: 0x04003D7B RID: 15739
		public const short BorealWoodHelmet = 2509;

		// Token: 0x04003D7C RID: 15740
		public const short BorealWoodBreastplate = 2510;

		// Token: 0x04003D7D RID: 15741
		public const short BorealWoodGreaves = 2511;

		// Token: 0x04003D7E RID: 15742
		public const short PalmWoodHelmet = 2512;

		// Token: 0x04003D7F RID: 15743
		public const short PalmWoodBreastplate = 2513;

		// Token: 0x04003D80 RID: 15744
		public const short PalmWoodGreaves = 2514;

		// Token: 0x04003D81 RID: 15745
		public const short PalmWoodBow = 2515;

		// Token: 0x04003D82 RID: 15746
		public const short PalmWoodHammer = 2516;

		// Token: 0x04003D83 RID: 15747
		public const short PalmWoodSword = 2517;

		// Token: 0x04003D84 RID: 15748
		public const short PalmWoodPlatform = 2518;

		// Token: 0x04003D85 RID: 15749
		public const short PalmWoodBathtub = 2519;

		// Token: 0x04003D86 RID: 15750
		public const short PalmWoodBed = 2520;

		// Token: 0x04003D87 RID: 15751
		public const short PalmWoodBench = 2521;

		// Token: 0x04003D88 RID: 15752
		public const short PalmWoodCandelabra = 2522;

		// Token: 0x04003D89 RID: 15753
		public const short PalmWoodCandle = 2523;

		// Token: 0x04003D8A RID: 15754
		public const short PalmWoodChair = 2524;

		// Token: 0x04003D8B RID: 15755
		public const short PalmWoodChandelier = 2525;

		// Token: 0x04003D8C RID: 15756
		public const short PalmWoodChest = 2526;

		// Token: 0x04003D8D RID: 15757
		public const short PalmWoodSofa = 2527;

		// Token: 0x04003D8E RID: 15758
		public const short PalmWoodDoor = 2528;

		// Token: 0x04003D8F RID: 15759
		public const short PalmWoodDresser = 2529;

		// Token: 0x04003D90 RID: 15760
		public const short PalmWoodLantern = 2530;

		// Token: 0x04003D91 RID: 15761
		public const short PalmWoodPiano = 2531;

		// Token: 0x04003D92 RID: 15762
		public const short PalmWoodTable = 2532;

		// Token: 0x04003D93 RID: 15763
		public const short PalmWoodLamp = 2533;

		// Token: 0x04003D94 RID: 15764
		public const short PalmWoodWorkBench = 2534;

		// Token: 0x04003D95 RID: 15765
		public const short OpticStaff = 2535;

		// Token: 0x04003D96 RID: 15766
		public const short PalmWoodBookcase = 2536;

		// Token: 0x04003D97 RID: 15767
		public const short MushroomBathtub = 2537;

		// Token: 0x04003D98 RID: 15768
		public const short MushroomBed = 2538;

		// Token: 0x04003D99 RID: 15769
		public const short MushroomBench = 2539;

		// Token: 0x04003D9A RID: 15770
		public const short MushroomBookcase = 2540;

		// Token: 0x04003D9B RID: 15771
		public const short MushroomCandelabra = 2541;

		// Token: 0x04003D9C RID: 15772
		public const short MushroomCandle = 2542;

		// Token: 0x04003D9D RID: 15773
		public const short MushroomChandelier = 2543;

		// Token: 0x04003D9E RID: 15774
		public const short MushroomChest = 2544;

		// Token: 0x04003D9F RID: 15775
		public const short MushroomDresser = 2545;

		// Token: 0x04003DA0 RID: 15776
		public const short MushroomLantern = 2546;

		// Token: 0x04003DA1 RID: 15777
		public const short MushroomLamp = 2547;

		// Token: 0x04003DA2 RID: 15778
		public const short MushroomPiano = 2548;

		// Token: 0x04003DA3 RID: 15779
		public const short MushroomPlatform = 2549;

		// Token: 0x04003DA4 RID: 15780
		public const short MushroomTable = 2550;

		// Token: 0x04003DA5 RID: 15781
		public const short SpiderStaff = 2551;

		// Token: 0x04003DA6 RID: 15782
		public const short BorealWoodBathtub = 2552;

		// Token: 0x04003DA7 RID: 15783
		public const short BorealWoodBed = 2553;

		// Token: 0x04003DA8 RID: 15784
		public const short BorealWoodBookcase = 2554;

		// Token: 0x04003DA9 RID: 15785
		public const short BorealWoodCandelabra = 2555;

		// Token: 0x04003DAA RID: 15786
		public const short BorealWoodCandle = 2556;

		// Token: 0x04003DAB RID: 15787
		public const short BorealWoodChair = 2557;

		// Token: 0x04003DAC RID: 15788
		public const short BorealWoodChandelier = 2558;

		// Token: 0x04003DAD RID: 15789
		public const short BorealWoodChest = 2559;

		// Token: 0x04003DAE RID: 15790
		public const short BorealWoodClock = 2560;

		// Token: 0x04003DAF RID: 15791
		public const short BorealWoodDoor = 2561;

		// Token: 0x04003DB0 RID: 15792
		public const short BorealWoodDresser = 2562;

		// Token: 0x04003DB1 RID: 15793
		public const short BorealWoodLamp = 2563;

		// Token: 0x04003DB2 RID: 15794
		public const short BorealWoodLantern = 2564;

		// Token: 0x04003DB3 RID: 15795
		public const short BorealWoodPiano = 2565;

		// Token: 0x04003DB4 RID: 15796
		public const short BorealWoodPlatform = 2566;

		// Token: 0x04003DB5 RID: 15797
		public const short SlimeBathtub = 2567;

		// Token: 0x04003DB6 RID: 15798
		public const short SlimeBed = 2568;

		// Token: 0x04003DB7 RID: 15799
		public const short SlimeBookcase = 2569;

		// Token: 0x04003DB8 RID: 15800
		public const short SlimeCandelabra = 2570;

		// Token: 0x04003DB9 RID: 15801
		public const short SlimeCandle = 2571;

		// Token: 0x04003DBA RID: 15802
		public const short SlimeChair = 2572;

		// Token: 0x04003DBB RID: 15803
		public const short SlimeChandelier = 2573;

		// Token: 0x04003DBC RID: 15804
		public const short SlimeChest = 2574;

		// Token: 0x04003DBD RID: 15805
		public const short SlimeClock = 2575;

		// Token: 0x04003DBE RID: 15806
		public const short SlimeDoor = 2576;

		// Token: 0x04003DBF RID: 15807
		public const short SlimeDresser = 2577;

		// Token: 0x04003DC0 RID: 15808
		public const short SlimeLamp = 2578;

		// Token: 0x04003DC1 RID: 15809
		public const short SlimeLantern = 2579;

		// Token: 0x04003DC2 RID: 15810
		public const short SlimePiano = 2580;

		// Token: 0x04003DC3 RID: 15811
		public const short SlimePlatform = 2581;

		// Token: 0x04003DC4 RID: 15812
		public const short SlimeSofa = 2582;

		// Token: 0x04003DC5 RID: 15813
		public const short SlimeTable = 2583;

		// Token: 0x04003DC6 RID: 15814
		public const short PirateStaff = 2584;

		// Token: 0x04003DC7 RID: 15815
		public const short SlimeHook = 2585;

		// Token: 0x04003DC8 RID: 15816
		public const short StickyGrenade = 2586;

		// Token: 0x04003DC9 RID: 15817
		public const short TartarSauce = 2587;

		// Token: 0x04003DCA RID: 15818
		public const short DukeFishronMask = 2588;

		// Token: 0x04003DCB RID: 15819
		public const short DukeFishronTrophy = 2589;

		// Token: 0x04003DCC RID: 15820
		public const short MolotovCocktail = 2590;

		// Token: 0x04003DCD RID: 15821
		public const short BoneClock = 2591;

		// Token: 0x04003DCE RID: 15822
		public const short CactusClock = 2592;

		// Token: 0x04003DCF RID: 15823
		public const short EbonwoodClock = 2593;

		// Token: 0x04003DD0 RID: 15824
		public const short FrozenClock = 2594;

		// Token: 0x04003DD1 RID: 15825
		public const short LihzahrdClock = 2595;

		// Token: 0x04003DD2 RID: 15826
		public const short LivingWoodClock = 2596;

		// Token: 0x04003DD3 RID: 15827
		public const short RichMahoganyClock = 2597;

		// Token: 0x04003DD4 RID: 15828
		public const short FleshClock = 2598;

		// Token: 0x04003DD5 RID: 15829
		public const short MushroomClock = 2599;

		// Token: 0x04003DD6 RID: 15830
		public const short ObsidianClock = 2600;

		// Token: 0x04003DD7 RID: 15831
		public const short PalmWoodClock = 2601;

		// Token: 0x04003DD8 RID: 15832
		public const short PearlwoodClock = 2602;

		// Token: 0x04003DD9 RID: 15833
		public const short PumpkinClock = 2603;

		// Token: 0x04003DDA RID: 15834
		public const short ShadewoodClock = 2604;

		// Token: 0x04003DDB RID: 15835
		public const short SpookyClock = 2605;

		// Token: 0x04003DDC RID: 15836
		public const short SkywareClock = 2606;

		// Token: 0x04003DDD RID: 15837
		public const short SpiderFang = 2607;

		// Token: 0x04003DDE RID: 15838
		public const short FalconBlade = 2608;

		// Token: 0x04003DDF RID: 15839
		public const short FishronWings = 2609;

		// Token: 0x04003DE0 RID: 15840
		public const short SlimeGun = 2610;

		// Token: 0x04003DE1 RID: 15841
		public const short Flairon = 2611;

		// Token: 0x04003DE2 RID: 15842
		public const short GreenDungeonChest = 2612;

		// Token: 0x04003DE3 RID: 15843
		public const short PinkDungeonChest = 2613;

		// Token: 0x04003DE4 RID: 15844
		public const short BlueDungeonChest = 2614;

		// Token: 0x04003DE5 RID: 15845
		public const short BoneChest = 2615;

		// Token: 0x04003DE6 RID: 15846
		public const short CactusChest = 2616;

		// Token: 0x04003DE7 RID: 15847
		public const short FleshChest = 2617;

		// Token: 0x04003DE8 RID: 15848
		public const short ObsidianChest = 2618;

		// Token: 0x04003DE9 RID: 15849
		public const short PumpkinChest = 2619;

		// Token: 0x04003DEA RID: 15850
		public const short SpookyChest = 2620;

		// Token: 0x04003DEB RID: 15851
		public const short TempestStaff = 2621;

		// Token: 0x04003DEC RID: 15852
		public const short RazorbladeTyphoon = 2622;

		// Token: 0x04003DED RID: 15853
		public const short BubbleGun = 2623;

		// Token: 0x04003DEE RID: 15854
		public const short Tsunami = 2624;

		// Token: 0x04003DEF RID: 15855
		public const short Seashell = 2625;

		// Token: 0x04003DF0 RID: 15856
		public const short Starfish = 2626;

		// Token: 0x04003DF1 RID: 15857
		public const short SteampunkPlatform = 2627;

		// Token: 0x04003DF2 RID: 15858
		public const short SkywarePlatform = 2628;

		// Token: 0x04003DF3 RID: 15859
		public const short LivingWoodPlatform = 2629;

		// Token: 0x04003DF4 RID: 15860
		public const short HoneyPlatform = 2630;

		// Token: 0x04003DF5 RID: 15861
		public const short SkywareWorkbench = 2631;

		// Token: 0x04003DF6 RID: 15862
		public const short GlassWorkBench = 2632;

		// Token: 0x04003DF7 RID: 15863
		public const short LivingWoodWorkBench = 2633;

		// Token: 0x04003DF8 RID: 15864
		public const short FleshSofa = 2634;

		// Token: 0x04003DF9 RID: 15865
		public const short FrozenSofa = 2635;

		// Token: 0x04003DFA RID: 15866
		public const short LivingWoodSofa = 2636;

		// Token: 0x04003DFB RID: 15867
		public const short PumpkinDresser = 2637;

		// Token: 0x04003DFC RID: 15868
		public const short SteampunkDresser = 2638;

		// Token: 0x04003DFD RID: 15869
		public const short GlassDresser = 2639;

		// Token: 0x04003DFE RID: 15870
		public const short FleshDresser = 2640;

		// Token: 0x04003DFF RID: 15871
		public const short PumpkinLantern = 2641;

		// Token: 0x04003E00 RID: 15872
		public const short ObsidianLantern = 2642;

		// Token: 0x04003E01 RID: 15873
		public const short PumpkinLamp = 2643;

		// Token: 0x04003E02 RID: 15874
		public const short ObsidianLamp = 2644;

		// Token: 0x04003E03 RID: 15875
		public const short BlueDungeonLamp = 2645;

		// Token: 0x04003E04 RID: 15876
		public const short GreenDungeonLamp = 2646;

		// Token: 0x04003E05 RID: 15877
		public const short PinkDungeonLamp = 2647;

		// Token: 0x04003E06 RID: 15878
		public const short HoneyCandle = 2648;

		// Token: 0x04003E07 RID: 15879
		public const short SteampunkCandle = 2649;

		// Token: 0x04003E08 RID: 15880
		public const short SpookyCandle = 2650;

		// Token: 0x04003E09 RID: 15881
		public const short ObsidianCandle = 2651;

		// Token: 0x04003E0A RID: 15882
		public const short BlueDungeonChandelier = 2652;

		// Token: 0x04003E0B RID: 15883
		public const short GreenDungeonChandelier = 2653;

		// Token: 0x04003E0C RID: 15884
		public const short PinkDungeonChandelier = 2654;

		// Token: 0x04003E0D RID: 15885
		public const short SteampunkChandelier = 2655;

		// Token: 0x04003E0E RID: 15886
		public const short PumpkinChandelier = 2656;

		// Token: 0x04003E0F RID: 15887
		public const short ObsidianChandelier = 2657;

		// Token: 0x04003E10 RID: 15888
		public const short BlueDungeonBathtub = 2658;

		// Token: 0x04003E11 RID: 15889
		public const short GreenDungeonBathtub = 2659;

		// Token: 0x04003E12 RID: 15890
		public const short PinkDungeonBathtub = 2660;

		// Token: 0x04003E13 RID: 15891
		public const short PumpkinBathtub = 2661;

		// Token: 0x04003E14 RID: 15892
		public const short ObsidianBathtub = 2662;

		// Token: 0x04003E15 RID: 15893
		public const short GoldenBathtub = 2663;

		// Token: 0x04003E16 RID: 15894
		public const short BlueDungeonCandelabra = 2664;

		// Token: 0x04003E17 RID: 15895
		public const short GreenDungeonCandelabra = 2665;

		// Token: 0x04003E18 RID: 15896
		public const short PinkDungeonCandelabra = 2666;

		// Token: 0x04003E19 RID: 15897
		public const short ObsidianCandelabra = 2667;

		// Token: 0x04003E1A RID: 15898
		public const short PumpkinCandelabra = 2668;

		// Token: 0x04003E1B RID: 15899
		public const short PumpkinBed = 2669;

		// Token: 0x04003E1C RID: 15900
		public const short PumpkinBookcase = 2670;

		// Token: 0x04003E1D RID: 15901
		public const short PumpkinPiano = 2671;

		// Token: 0x04003E1E RID: 15902
		public const short SharkStatue = 2672;

		// Token: 0x04003E1F RID: 15903
		public const short TruffleWorm = 2673;

		// Token: 0x04003E20 RID: 15904
		public const short ApprenticeBait = 2674;

		// Token: 0x04003E21 RID: 15905
		public const short JourneymanBait = 2675;

		// Token: 0x04003E22 RID: 15906
		public const short MasterBait = 2676;

		// Token: 0x04003E23 RID: 15907
		public const short AmberGemsparkWall = 2677;

		// Token: 0x04003E24 RID: 15908
		public const short AmberGemsparkWallOff = 2678;

		// Token: 0x04003E25 RID: 15909
		public const short AmethystGemsparkWall = 2679;

		// Token: 0x04003E26 RID: 15910
		public const short AmethystGemsparkWallOff = 2680;

		// Token: 0x04003E27 RID: 15911
		public const short DiamondGemsparkWall = 2681;

		// Token: 0x04003E28 RID: 15912
		public const short DiamondGemsparkWallOff = 2682;

		// Token: 0x04003E29 RID: 15913
		public const short EmeraldGemsparkWall = 2683;

		// Token: 0x04003E2A RID: 15914
		public const short EmeraldGemsparkWallOff = 2684;

		// Token: 0x04003E2B RID: 15915
		public const short RubyGemsparkWall = 2685;

		// Token: 0x04003E2C RID: 15916
		public const short RubyGemsparkWallOff = 2686;

		// Token: 0x04003E2D RID: 15917
		public const short SapphireGemsparkWall = 2687;

		// Token: 0x04003E2E RID: 15918
		public const short SapphireGemsparkWallOff = 2688;

		// Token: 0x04003E2F RID: 15919
		public const short TopazGemsparkWall = 2689;

		// Token: 0x04003E30 RID: 15920
		public const short TopazGemsparkWallOff = 2690;

		// Token: 0x04003E31 RID: 15921
		public const short TinPlatingWall = 2691;

		// Token: 0x04003E32 RID: 15922
		public const short TinPlating = 2692;

		// Token: 0x04003E33 RID: 15923
		public const short WaterfallBlock = 2693;

		// Token: 0x04003E34 RID: 15924
		public const short LavafallBlock = 2694;

		// Token: 0x04003E35 RID: 15925
		public const short ConfettiBlock = 2695;

		// Token: 0x04003E36 RID: 15926
		public const short ConfettiWall = 2696;

		// Token: 0x04003E37 RID: 15927
		public const short ConfettiBlockBlack = 2697;

		// Token: 0x04003E38 RID: 15928
		public const short ConfettiWallBlack = 2698;

		// Token: 0x04003E39 RID: 15929
		public const short WeaponRack = 2699;

		// Token: 0x04003E3A RID: 15930
		public const short FireworksBox = 2700;

		// Token: 0x04003E3B RID: 15931
		public const short LivingFireBlock = 2701;

		// Token: 0x04003E3C RID: 15932
		public const short AlphabetStatue0 = 2702;

		// Token: 0x04003E3D RID: 15933
		public const short AlphabetStatue1 = 2703;

		// Token: 0x04003E3E RID: 15934
		public const short AlphabetStatue2 = 2704;

		// Token: 0x04003E3F RID: 15935
		public const short AlphabetStatue3 = 2705;

		// Token: 0x04003E40 RID: 15936
		public const short AlphabetStatue4 = 2706;

		// Token: 0x04003E41 RID: 15937
		public const short AlphabetStatue5 = 2707;

		// Token: 0x04003E42 RID: 15938
		public const short AlphabetStatue6 = 2708;

		// Token: 0x04003E43 RID: 15939
		public const short AlphabetStatue7 = 2709;

		// Token: 0x04003E44 RID: 15940
		public const short AlphabetStatue8 = 2710;

		// Token: 0x04003E45 RID: 15941
		public const short AlphabetStatue9 = 2711;

		// Token: 0x04003E46 RID: 15942
		public const short AlphabetStatueA = 2712;

		// Token: 0x04003E47 RID: 15943
		public const short AlphabetStatueB = 2713;

		// Token: 0x04003E48 RID: 15944
		public const short AlphabetStatueC = 2714;

		// Token: 0x04003E49 RID: 15945
		public const short AlphabetStatueD = 2715;

		// Token: 0x04003E4A RID: 15946
		public const short AlphabetStatueE = 2716;

		// Token: 0x04003E4B RID: 15947
		public const short AlphabetStatueF = 2717;

		// Token: 0x04003E4C RID: 15948
		public const short AlphabetStatueG = 2718;

		// Token: 0x04003E4D RID: 15949
		public const short AlphabetStatueH = 2719;

		// Token: 0x04003E4E RID: 15950
		public const short AlphabetStatueI = 2720;

		// Token: 0x04003E4F RID: 15951
		public const short AlphabetStatueJ = 2721;

		// Token: 0x04003E50 RID: 15952
		public const short AlphabetStatueK = 2722;

		// Token: 0x04003E51 RID: 15953
		public const short AlphabetStatueL = 2723;

		// Token: 0x04003E52 RID: 15954
		public const short AlphabetStatueM = 2724;

		// Token: 0x04003E53 RID: 15955
		public const short AlphabetStatueN = 2725;

		// Token: 0x04003E54 RID: 15956
		public const short AlphabetStatueO = 2726;

		// Token: 0x04003E55 RID: 15957
		public const short AlphabetStatueP = 2727;

		// Token: 0x04003E56 RID: 15958
		public const short AlphabetStatueQ = 2728;

		// Token: 0x04003E57 RID: 15959
		public const short AlphabetStatueR = 2729;

		// Token: 0x04003E58 RID: 15960
		public const short AlphabetStatueS = 2730;

		// Token: 0x04003E59 RID: 15961
		public const short AlphabetStatueT = 2731;

		// Token: 0x04003E5A RID: 15962
		public const short AlphabetStatueU = 2732;

		// Token: 0x04003E5B RID: 15963
		public const short AlphabetStatueV = 2733;

		// Token: 0x04003E5C RID: 15964
		public const short AlphabetStatueW = 2734;

		// Token: 0x04003E5D RID: 15965
		public const short AlphabetStatueX = 2735;

		// Token: 0x04003E5E RID: 15966
		public const short AlphabetStatueY = 2736;

		// Token: 0x04003E5F RID: 15967
		public const short AlphabetStatueZ = 2737;

		// Token: 0x04003E60 RID: 15968
		public const short FireworkFountain = 2738;

		// Token: 0x04003E61 RID: 15969
		public const short BoosterTrack = 2739;

		// Token: 0x04003E62 RID: 15970
		public const short Grasshopper = 2740;

		// Token: 0x04003E63 RID: 15971
		public const short GrasshopperCage = 2741;

		// Token: 0x04003E64 RID: 15972
		public const short MusicBoxUndergroundCrimson = 2742;

		// Token: 0x04003E65 RID: 15973
		public const short CactusTable = 2743;

		// Token: 0x04003E66 RID: 15974
		public const short CactusPlatform = 2744;

		// Token: 0x04003E67 RID: 15975
		public const short BorealWoodSword = 2745;

		// Token: 0x04003E68 RID: 15976
		public const short BorealWoodHammer = 2746;

		// Token: 0x04003E69 RID: 15977
		public const short BorealWoodBow = 2747;

		// Token: 0x04003E6A RID: 15978
		public const short GlassChest = 2748;

		// Token: 0x04003E6B RID: 15979
		public const short XenoStaff = 2749;

		// Token: 0x04003E6C RID: 15980
		public const short MeteorStaff = 2750;

		// Token: 0x04003E6D RID: 15981
		public const short LivingCursedFireBlock = 2751;

		// Token: 0x04003E6E RID: 15982
		public const short LivingDemonFireBlock = 2752;

		// Token: 0x04003E6F RID: 15983
		public const short LivingFrostFireBlock = 2753;

		// Token: 0x04003E70 RID: 15984
		public const short LivingIchorBlock = 2754;

		// Token: 0x04003E71 RID: 15985
		public const short LivingUltrabrightFireBlock = 2755;

		// Token: 0x04003E72 RID: 15986
		public const short GenderChangePotion = 2756;

		// Token: 0x04003E73 RID: 15987
		public const short VortexHelmet = 2757;

		// Token: 0x04003E74 RID: 15988
		public const short VortexBreastplate = 2758;

		// Token: 0x04003E75 RID: 15989
		public const short VortexLeggings = 2759;

		// Token: 0x04003E76 RID: 15990
		public const short NebulaHelmet = 2760;

		// Token: 0x04003E77 RID: 15991
		public const short NebulaBreastplate = 2761;

		// Token: 0x04003E78 RID: 15992
		public const short NebulaLeggings = 2762;

		// Token: 0x04003E79 RID: 15993
		public const short SolarFlareHelmet = 2763;

		// Token: 0x04003E7A RID: 15994
		public const short SolarFlareBreastplate = 2764;

		// Token: 0x04003E7B RID: 15995
		public const short SolarFlareLeggings = 2765;

		// Token: 0x04003E7C RID: 15996
		public const short LunarTabletFragment = 2766;

		// Token: 0x04003E7D RID: 15997
		public const short SolarTablet = 2767;

		// Token: 0x04003E7E RID: 15998
		public const short DrillContainmentUnit = 2768;

		// Token: 0x04003E7F RID: 15999
		public const short CosmicCarKey = 2769;

		// Token: 0x04003E80 RID: 16000
		public const short MothronWings = 2770;

		// Token: 0x04003E81 RID: 16001
		public const short BrainScrambler = 2771;

		// Token: 0x04003E82 RID: 16002
		public const short VortexAxe = 2772;

		// Token: 0x04003E83 RID: 16003
		public const short VortexChainsaw = 2773;

		// Token: 0x04003E84 RID: 16004
		public const short VortexDrill = 2774;

		// Token: 0x04003E85 RID: 16005
		public const short VortexHammer = 2775;

		// Token: 0x04003E86 RID: 16006
		public const short VortexPickaxe = 2776;

		// Token: 0x04003E87 RID: 16007
		public const short NebulaAxe = 2777;

		// Token: 0x04003E88 RID: 16008
		public const short NebulaChainsaw = 2778;

		// Token: 0x04003E89 RID: 16009
		public const short NebulaDrill = 2779;

		// Token: 0x04003E8A RID: 16010
		public const short NebulaHammer = 2780;

		// Token: 0x04003E8B RID: 16011
		public const short NebulaPickaxe = 2781;

		// Token: 0x04003E8C RID: 16012
		public const short SolarFlareAxe = 2782;

		// Token: 0x04003E8D RID: 16013
		public const short SolarFlareChainsaw = 2783;

		// Token: 0x04003E8E RID: 16014
		public const short SolarFlareDrill = 2784;

		// Token: 0x04003E8F RID: 16015
		public const short SolarFlareHammer = 2785;

		// Token: 0x04003E90 RID: 16016
		public const short SolarFlarePickaxe = 2786;

		// Token: 0x04003E91 RID: 16017
		public const short HoneyfallBlock = 2787;

		// Token: 0x04003E92 RID: 16018
		public const short HoneyfallWall = 2788;

		// Token: 0x04003E93 RID: 16019
		public const short ChlorophyteBrickWall = 2789;

		// Token: 0x04003E94 RID: 16020
		public const short CrimtaneBrickWall = 2790;

		// Token: 0x04003E95 RID: 16021
		public const short ShroomitePlatingWall = 2791;

		// Token: 0x04003E96 RID: 16022
		public const short ChlorophyteBrick = 2792;

		// Token: 0x04003E97 RID: 16023
		public const short CrimtaneBrick = 2793;

		// Token: 0x04003E98 RID: 16024
		public const short ShroomitePlating = 2794;

		// Token: 0x04003E99 RID: 16025
		public const short LaserMachinegun = 2795;

		// Token: 0x04003E9A RID: 16026
		public const short ElectrosphereLauncher = 2796;

		// Token: 0x04003E9B RID: 16027
		public const short Xenopopper = 2797;

		// Token: 0x04003E9C RID: 16028
		public const short LaserDrill = 2798;

		// Token: 0x04003E9D RID: 16029
		public const short LaserRuler = 2799;

		// Token: 0x04003E9E RID: 16030
		public const short AntiGravityHook = 2800;

		// Token: 0x04003E9F RID: 16031
		public const short MoonMask = 2801;

		// Token: 0x04003EA0 RID: 16032
		public const short SunMask = 2802;

		// Token: 0x04003EA1 RID: 16033
		public const short MartianCostumeMask = 2803;

		// Token: 0x04003EA2 RID: 16034
		public const short MartianCostumeShirt = 2804;

		// Token: 0x04003EA3 RID: 16035
		public const short MartianCostumePants = 2805;

		// Token: 0x04003EA4 RID: 16036
		public const short MartianUniformHelmet = 2806;

		// Token: 0x04003EA5 RID: 16037
		public const short MartianUniformTorso = 2807;

		// Token: 0x04003EA6 RID: 16038
		public const short MartianUniformPants = 2808;

		// Token: 0x04003EA7 RID: 16039
		public const short MartianAstroClock = 2809;

		// Token: 0x04003EA8 RID: 16040
		public const short MartianBathtub = 2810;

		// Token: 0x04003EA9 RID: 16041
		public const short MartianBed = 2811;

		// Token: 0x04003EAA RID: 16042
		public const short MartianHoverChair = 2812;

		// Token: 0x04003EAB RID: 16043
		public const short MartianChandelier = 2813;

		// Token: 0x04003EAC RID: 16044
		public const short MartianChest = 2814;

		// Token: 0x04003EAD RID: 16045
		public const short MartianDoor = 2815;

		// Token: 0x04003EAE RID: 16046
		public const short MartianDresser = 2816;

		// Token: 0x04003EAF RID: 16047
		public const short MartianHolobookcase = 2817;

		// Token: 0x04003EB0 RID: 16048
		public const short MartianHoverCandle = 2818;

		// Token: 0x04003EB1 RID: 16049
		public const short MartianLamppost = 2819;

		// Token: 0x04003EB2 RID: 16050
		public const short MartianLantern = 2820;

		// Token: 0x04003EB3 RID: 16051
		public const short MartianPiano = 2821;

		// Token: 0x04003EB4 RID: 16052
		public const short MartianPlatform = 2822;

		// Token: 0x04003EB5 RID: 16053
		public const short MartianSofa = 2823;

		// Token: 0x04003EB6 RID: 16054
		public const short MartianTable = 2824;

		// Token: 0x04003EB7 RID: 16055
		public const short MartianTableLamp = 2825;

		// Token: 0x04003EB8 RID: 16056
		public const short MartianWorkBench = 2826;

		// Token: 0x04003EB9 RID: 16057
		public const short WoodenSink = 2827;

		// Token: 0x04003EBA RID: 16058
		public const short EbonwoodSink = 2828;

		// Token: 0x04003EBB RID: 16059
		public const short RichMahoganySink = 2829;

		// Token: 0x04003EBC RID: 16060
		public const short PearlwoodSink = 2830;

		// Token: 0x04003EBD RID: 16061
		public const short BoneSink = 2831;

		// Token: 0x04003EBE RID: 16062
		public const short FleshSink = 2832;

		// Token: 0x04003EBF RID: 16063
		public const short LivingWoodSink = 2833;

		// Token: 0x04003EC0 RID: 16064
		public const short SkywareSink = 2834;

		// Token: 0x04003EC1 RID: 16065
		public const short ShadewoodSink = 2835;

		// Token: 0x04003EC2 RID: 16066
		public const short LihzahrdSink = 2836;

		// Token: 0x04003EC3 RID: 16067
		public const short BlueDungeonSink = 2837;

		// Token: 0x04003EC4 RID: 16068
		public const short GreenDungeonSink = 2838;

		// Token: 0x04003EC5 RID: 16069
		public const short PinkDungeonSink = 2839;

		// Token: 0x04003EC6 RID: 16070
		public const short ObsidianSink = 2840;

		// Token: 0x04003EC7 RID: 16071
		public const short MetalSink = 2841;

		// Token: 0x04003EC8 RID: 16072
		public const short GlassSink = 2842;

		// Token: 0x04003EC9 RID: 16073
		public const short GoldenSink = 2843;

		// Token: 0x04003ECA RID: 16074
		public const short HoneySink = 2844;

		// Token: 0x04003ECB RID: 16075
		public const short SteampunkSink = 2845;

		// Token: 0x04003ECC RID: 16076
		public const short PumpkinSink = 2846;

		// Token: 0x04003ECD RID: 16077
		public const short SpookySink = 2847;

		// Token: 0x04003ECE RID: 16078
		public const short FrozenSink = 2848;

		// Token: 0x04003ECF RID: 16079
		public const short DynastySink = 2849;

		// Token: 0x04003ED0 RID: 16080
		public const short PalmWoodSink = 2850;

		// Token: 0x04003ED1 RID: 16081
		public const short MushroomSink = 2851;

		// Token: 0x04003ED2 RID: 16082
		public const short BorealWoodSink = 2852;

		// Token: 0x04003ED3 RID: 16083
		public const short SlimeSink = 2853;

		// Token: 0x04003ED4 RID: 16084
		public const short CactusSink = 2854;

		// Token: 0x04003ED5 RID: 16085
		public const short MartianSink = 2855;

		// Token: 0x04003ED6 RID: 16086
		public const short WhiteLunaticHood = 2856;

		// Token: 0x04003ED7 RID: 16087
		public const short BlueLunaticHood = 2857;

		// Token: 0x04003ED8 RID: 16088
		public const short WhiteLunaticRobe = 2858;

		// Token: 0x04003ED9 RID: 16089
		public const short BlueLunaticRobe = 2859;

		// Token: 0x04003EDA RID: 16090
		public const short MartianConduitPlating = 2860;

		// Token: 0x04003EDB RID: 16091
		public const short MartianConduitWall = 2861;

		// Token: 0x04003EDC RID: 16092
		public const short HiTekSunglasses = 2862;

		// Token: 0x04003EDD RID: 16093
		public const short MartianHairDye = 2863;

		// Token: 0x04003EDE RID: 16094
		public const short MartianArmorDye = 2864;

		// Token: 0x04003EDF RID: 16095
		public const short PaintingCastleMarsberg = 2865;

		// Token: 0x04003EE0 RID: 16096
		public const short PaintingMartiaLisa = 2866;

		// Token: 0x04003EE1 RID: 16097
		public const short PaintingTheTruthIsUpThere = 2867;

		// Token: 0x04003EE2 RID: 16098
		public const short SmokeBlock = 2868;

		// Token: 0x04003EE3 RID: 16099
		public const short LivingFlameDye = 2869;

		// Token: 0x04003EE4 RID: 16100
		public const short LivingRainbowDye = 2870;

		// Token: 0x04003EE5 RID: 16101
		public const short ShadowDye = 2871;

		// Token: 0x04003EE6 RID: 16102
		public const short NegativeDye = 2872;

		// Token: 0x04003EE7 RID: 16103
		public const short LivingOceanDye = 2873;

		// Token: 0x04003EE8 RID: 16104
		public const short BrownDye = 2874;

		// Token: 0x04003EE9 RID: 16105
		public const short BrownAndBlackDye = 2875;

		// Token: 0x04003EEA RID: 16106
		public const short BrightBrownDye = 2876;

		// Token: 0x04003EEB RID: 16107
		public const short BrownAndSilverDye = 2877;

		// Token: 0x04003EEC RID: 16108
		public const short WispDye = 2878;

		// Token: 0x04003EED RID: 16109
		public const short PixieDye = 2879;

		// Token: 0x04003EEE RID: 16110
		public const short InfluxWaver = 2880;

		// Token: 0x04003EEF RID: 16111
		public const short PhasicWarpEjector = 2881;

		// Token: 0x04003EF0 RID: 16112
		public const short ChargedBlasterCannon = 2882;

		// Token: 0x04003EF1 RID: 16113
		public const short ChlorophyteDye = 2883;

		// Token: 0x04003EF2 RID: 16114
		public const short UnicornWispDye = 2884;

		// Token: 0x04003EF3 RID: 16115
		public const short InfernalWispDye = 2885;

		// Token: 0x04003EF4 RID: 16116
		public const short ViciousPowder = 2886;

		// Token: 0x04003EF5 RID: 16117
		public const short ViciousMushroom = 2887;

		// Token: 0x04003EF6 RID: 16118
		public const short BeesKnees = 2888;

		// Token: 0x04003EF7 RID: 16119
		public const short GoldBird = 2889;

		// Token: 0x04003EF8 RID: 16120
		public const short GoldBunny = 2890;

		// Token: 0x04003EF9 RID: 16121
		public const short GoldButterfly = 2891;

		// Token: 0x04003EFA RID: 16122
		public const short GoldFrog = 2892;

		// Token: 0x04003EFB RID: 16123
		public const short GoldGrasshopper = 2893;

		// Token: 0x04003EFC RID: 16124
		public const short GoldMouse = 2894;

		// Token: 0x04003EFD RID: 16125
		public const short GoldWorm = 2895;

		// Token: 0x04003EFE RID: 16126
		public const short StickyDynamite = 2896;

		// Token: 0x04003EFF RID: 16127
		public const short AngryTrapperBanner = 2897;

		// Token: 0x04003F00 RID: 16128
		public const short ArmoredVikingBanner = 2898;

		// Token: 0x04003F01 RID: 16129
		public const short BlackSlimeBanner = 2899;

		// Token: 0x04003F02 RID: 16130
		public const short BlueArmoredBonesBanner = 2900;

		// Token: 0x04003F03 RID: 16131
		public const short BlueCultistArcherBanner = 2901;

		// Token: 0x04003F04 RID: 16132
		public const short BlueCultistCasterBanner = 2902;

		// Token: 0x04003F05 RID: 16133
		public const short BlueCultistFighterBanner = 2903;

		// Token: 0x04003F06 RID: 16134
		public const short BoneLeeBanner = 2904;

		// Token: 0x04003F07 RID: 16135
		public const short ClingerBanner = 2905;

		// Token: 0x04003F08 RID: 16136
		public const short CochinealBeetleBanner = 2906;

		// Token: 0x04003F09 RID: 16137
		public const short CorruptPenguinBanner = 2907;

		// Token: 0x04003F0A RID: 16138
		public const short CorruptSlimeBanner = 2908;

		// Token: 0x04003F0B RID: 16139
		public const short CorruptorBanner = 2909;

		// Token: 0x04003F0C RID: 16140
		public const short CrimslimeBanner = 2910;

		// Token: 0x04003F0D RID: 16141
		public const short CursedSkullBanner = 2911;

		// Token: 0x04003F0E RID: 16142
		public const short CyanBeetleBanner = 2912;

		// Token: 0x04003F0F RID: 16143
		public const short DevourerBanner = 2913;

		// Token: 0x04003F10 RID: 16144
		public const short DiablolistBanner = 2914;

		// Token: 0x04003F11 RID: 16145
		public const short DoctorBonesBanner = 2915;

		// Token: 0x04003F12 RID: 16146
		public const short DungeonSlimeBanner = 2916;

		// Token: 0x04003F13 RID: 16147
		public const short DungeonSpiritBanner = 2917;

		// Token: 0x04003F14 RID: 16148
		public const short ElfArcherBanner = 2918;

		// Token: 0x04003F15 RID: 16149
		public const short ElfCopterBanner = 2919;

		// Token: 0x04003F16 RID: 16150
		public const short EyezorBanner = 2920;

		// Token: 0x04003F17 RID: 16151
		public const short FlockoBanner = 2921;

		// Token: 0x04003F18 RID: 16152
		public const short GhostBanner = 2922;

		// Token: 0x04003F19 RID: 16153
		public const short GiantBatBanner = 2923;

		// Token: 0x04003F1A RID: 16154
		public const short GiantCursedSkullBanner = 2924;

		// Token: 0x04003F1B RID: 16155
		public const short GiantFlyingFoxBanner = 2925;

		// Token: 0x04003F1C RID: 16156
		public const short GingerbreadManBanner = 2926;

		// Token: 0x04003F1D RID: 16157
		public const short GoblinArcherBanner = 2927;

		// Token: 0x04003F1E RID: 16158
		public const short GreenSlimeBanner = 2928;

		// Token: 0x04003F1F RID: 16159
		public const short HeadlessHorsemanBanner = 2929;

		// Token: 0x04003F20 RID: 16160
		public const short HellArmoredBonesBanner = 2930;

		// Token: 0x04003F21 RID: 16161
		public const short HellhoundBanner = 2931;

		// Token: 0x04003F22 RID: 16162
		public const short HoppinJackBanner = 2932;

		// Token: 0x04003F23 RID: 16163
		public const short IceBatBanner = 2933;

		// Token: 0x04003F24 RID: 16164
		public const short IceGolemBanner = 2934;

		// Token: 0x04003F25 RID: 16165
		public const short IceSlimeBanner = 2935;

		// Token: 0x04003F26 RID: 16166
		public const short IchorStickerBanner = 2936;

		// Token: 0x04003F27 RID: 16167
		public const short IlluminantBatBanner = 2937;

		// Token: 0x04003F28 RID: 16168
		public const short IlluminantSlimeBanner = 2938;

		// Token: 0x04003F29 RID: 16169
		public const short JungleBatBanner = 2939;

		// Token: 0x04003F2A RID: 16170
		public const short JungleSlimeBanner = 2940;

		// Token: 0x04003F2B RID: 16171
		public const short KrampusBanner = 2941;

		// Token: 0x04003F2C RID: 16172
		public const short LacBeetleBanner = 2942;

		// Token: 0x04003F2D RID: 16173
		public const short LavaBatBanner = 2943;

		// Token: 0x04003F2E RID: 16174
		public const short LavaSlimeBanner = 2944;

		// Token: 0x04003F2F RID: 16175
		public const short MartianBrainscramblerBanner = 2945;

		// Token: 0x04003F30 RID: 16176
		public const short MartianDroneBanner = 2946;

		// Token: 0x04003F31 RID: 16177
		public const short MartianEngineerBanner = 2947;

		// Token: 0x04003F32 RID: 16178
		public const short MartianGigazapperBanner = 2948;

		// Token: 0x04003F33 RID: 16179
		public const short MartianGreyGruntBanner = 2949;

		// Token: 0x04003F34 RID: 16180
		public const short MartianOfficerBanner = 2950;

		// Token: 0x04003F35 RID: 16181
		public const short MartianRaygunnerBanner = 2951;

		// Token: 0x04003F36 RID: 16182
		public const short MartianScutlixGunnerBanner = 2952;

		// Token: 0x04003F37 RID: 16183
		public const short MartianTeslaTurretBanner = 2953;

		// Token: 0x04003F38 RID: 16184
		public const short MisterStabbyBanner = 2954;

		// Token: 0x04003F39 RID: 16185
		public const short MotherSlimeBanner = 2955;

		// Token: 0x04003F3A RID: 16186
		public const short NecromancerBanner = 2956;

		// Token: 0x04003F3B RID: 16187
		public const short NutcrackerBanner = 2957;

		// Token: 0x04003F3C RID: 16188
		public const short PaladinBanner = 2958;

		// Token: 0x04003F3D RID: 16189
		public const short PenguinBanner = 2959;

		// Token: 0x04003F3E RID: 16190
		public const short PinkyBanner = 2960;

		// Token: 0x04003F3F RID: 16191
		public const short PoltergeistBanner = 2961;

		// Token: 0x04003F40 RID: 16192
		public const short PossessedArmorBanner = 2962;

		// Token: 0x04003F41 RID: 16193
		public const short PresentMimicBanner = 2963;

		// Token: 0x04003F42 RID: 16194
		public const short PurpleSlimeBanner = 2964;

		// Token: 0x04003F43 RID: 16195
		public const short RaggedCasterBanner = 2965;

		// Token: 0x04003F44 RID: 16196
		public const short RainbowSlimeBanner = 2966;

		// Token: 0x04003F45 RID: 16197
		public const short RavenBanner = 2967;

		// Token: 0x04003F46 RID: 16198
		public const short RedSlimeBanner = 2968;

		// Token: 0x04003F47 RID: 16199
		public const short RuneWizardBanner = 2969;

		// Token: 0x04003F48 RID: 16200
		public const short RustyArmoredBonesBanner = 2970;

		// Token: 0x04003F49 RID: 16201
		public const short ScarecrowBanner = 2971;

		// Token: 0x04003F4A RID: 16202
		public const short ScutlixBanner = 2972;

		// Token: 0x04003F4B RID: 16203
		public const short SkeletonArcherBanner = 2973;

		// Token: 0x04003F4C RID: 16204
		public const short SkeletonCommandoBanner = 2974;

		// Token: 0x04003F4D RID: 16205
		public const short SkeletonSniperBanner = 2975;

		// Token: 0x04003F4E RID: 16206
		public const short SlimerBanner = 2976;

		// Token: 0x04003F4F RID: 16207
		public const short SnatcherBanner = 2977;

		// Token: 0x04003F50 RID: 16208
		public const short SnowBallaBanner = 2978;

		// Token: 0x04003F51 RID: 16209
		public const short SnowmanGangstaBanner = 2979;

		// Token: 0x04003F52 RID: 16210
		public const short SpikedIceSlimeBanner = 2980;

		// Token: 0x04003F53 RID: 16211
		public const short SpikedJungleSlimeBanner = 2981;

		// Token: 0x04003F54 RID: 16212
		public const short SplinterlingBanner = 2982;

		// Token: 0x04003F55 RID: 16213
		public const short SquidBanner = 2983;

		// Token: 0x04003F56 RID: 16214
		public const short TacticalSkeletonBanner = 2984;

		// Token: 0x04003F57 RID: 16215
		public const short TheGroomBanner = 2985;

		// Token: 0x04003F58 RID: 16216
		public const short TimBanner = 2986;

		// Token: 0x04003F59 RID: 16217
		public const short UndeadMinerBanner = 2987;

		// Token: 0x04003F5A RID: 16218
		public const short UndeadVikingBanner = 2988;

		// Token: 0x04003F5B RID: 16219
		public const short WhiteCultistArcherBanner = 2989;

		// Token: 0x04003F5C RID: 16220
		public const short WhiteCultistCasterBanner = 2990;

		// Token: 0x04003F5D RID: 16221
		public const short WhiteCultistFighterBanner = 2991;

		// Token: 0x04003F5E RID: 16222
		public const short YellowSlimeBanner = 2992;

		// Token: 0x04003F5F RID: 16223
		public const short YetiBanner = 2993;

		// Token: 0x04003F60 RID: 16224
		public const short ZombieElfBanner = 2994;

		// Token: 0x04003F61 RID: 16225
		public const short SparkyPainting = 2995;

		// Token: 0x04003F62 RID: 16226
		public const short VineRope = 2996;

		// Token: 0x04003F63 RID: 16227
		public const short WormholePotion = 2997;

		// Token: 0x04003F64 RID: 16228
		public const short SummonerEmblem = 2998;

		// Token: 0x04003F65 RID: 16229
		public const short BewitchingTable = 2999;

		// Token: 0x04003F66 RID: 16230
		public const short AlchemyTable = 3000;

		// Token: 0x04003F67 RID: 16231
		public const short StrangeBrew = 3001;

		// Token: 0x04003F68 RID: 16232
		public const short SpelunkerGlowstick = 3002;

		// Token: 0x04003F69 RID: 16233
		public const short BoneArrow = 3003;

		// Token: 0x04003F6A RID: 16234
		public const short BoneTorch = 3004;

		// Token: 0x04003F6B RID: 16235
		public const short VineRopeCoil = 3005;

		// Token: 0x04003F6C RID: 16236
		public const short SoulDrain = 3006;

		// Token: 0x04003F6D RID: 16237
		public const short DartPistol = 3007;

		// Token: 0x04003F6E RID: 16238
		public const short DartRifle = 3008;

		// Token: 0x04003F6F RID: 16239
		public const short CrystalDart = 3009;

		// Token: 0x04003F70 RID: 16240
		public const short CursedDart = 3010;

		// Token: 0x04003F71 RID: 16241
		public const short IchorDart = 3011;

		// Token: 0x04003F72 RID: 16242
		public const short ChainGuillotines = 3012;

		// Token: 0x04003F73 RID: 16243
		public const short FetidBaghnakhs = 3013;

		// Token: 0x04003F74 RID: 16244
		public const short ClingerStaff = 3014;

		// Token: 0x04003F75 RID: 16245
		public const short PutridScent = 3015;

		// Token: 0x04003F76 RID: 16246
		public const short FleshKnuckles = 3016;

		// Token: 0x04003F77 RID: 16247
		public const short FlowerBoots = 3017;

		// Token: 0x04003F78 RID: 16248
		public const short Seedler = 3018;

		// Token: 0x04003F79 RID: 16249
		public const short HellwingBow = 3019;

		// Token: 0x04003F7A RID: 16250
		public const short TendonHook = 3020;

		// Token: 0x04003F7B RID: 16251
		public const short ThornHook = 3021;

		// Token: 0x04003F7C RID: 16252
		public const short IlluminantHook = 3022;

		// Token: 0x04003F7D RID: 16253
		public const short WormHook = 3023;

		// Token: 0x04003F7E RID: 16254
		public const short DevDye = 3024;

		// Token: 0x04003F7F RID: 16255
		public const short PurpleOozeDye = 3025;

		// Token: 0x04003F80 RID: 16256
		public const short ReflectiveSilverDye = 3026;

		// Token: 0x04003F81 RID: 16257
		public const short ReflectiveGoldDye = 3027;

		// Token: 0x04003F82 RID: 16258
		public const short BlueAcidDye = 3028;

		// Token: 0x04003F83 RID: 16259
		public const short DaedalusStormbow = 3029;

		// Token: 0x04003F84 RID: 16260
		public const short FlyingKnife = 3030;

		// Token: 0x04003F85 RID: 16261
		public const short BottomlessBucket = 3031;

		// Token: 0x04003F86 RID: 16262
		public const short SuperAbsorbantSponge = 3032;

		// Token: 0x04003F87 RID: 16263
		public const short GoldRing = 3033;

		// Token: 0x04003F88 RID: 16264
		public const short CoinRing = 3034;

		// Token: 0x04003F89 RID: 16265
		public const short GreedyRing = 3035;

		// Token: 0x04003F8A RID: 16266
		public const short FishFinder = 3036;

		// Token: 0x04003F8B RID: 16267
		public const short WeatherRadio = 3037;

		// Token: 0x04003F8C RID: 16268
		public const short HadesDye = 3038;

		// Token: 0x04003F8D RID: 16269
		public const short TwilightDye = 3039;

		// Token: 0x04003F8E RID: 16270
		public const short AcidDye = 3040;

		// Token: 0x04003F8F RID: 16271
		public const short MushroomDye = 3041;

		// Token: 0x04003F90 RID: 16272
		public const short PhaseDye = 3042;

		// Token: 0x04003F91 RID: 16273
		public const short MagicLantern = 3043;

		// Token: 0x04003F92 RID: 16274
		public const short MusicBoxLunarBoss = 3044;

		// Token: 0x04003F93 RID: 16275
		public const short RainbowTorch = 3045;

		// Token: 0x04003F94 RID: 16276
		public const short CursedCampfire = 3046;

		// Token: 0x04003F95 RID: 16277
		public const short DemonCampfire = 3047;

		// Token: 0x04003F96 RID: 16278
		public const short FrozenCampfire = 3048;

		// Token: 0x04003F97 RID: 16279
		public const short IchorCampfire = 3049;

		// Token: 0x04003F98 RID: 16280
		public const short RainbowCampfire = 3050;

		// Token: 0x04003F99 RID: 16281
		public const short CrystalVileShard = 3051;

		// Token: 0x04003F9A RID: 16282
		public const short ShadowFlameBow = 3052;

		// Token: 0x04003F9B RID: 16283
		public const short ShadowFlameHexDoll = 3053;

		// Token: 0x04003F9C RID: 16284
		public const short ShadowFlameKnife = 3054;

		// Token: 0x04003F9D RID: 16285
		public const short PaintingAcorns = 3055;

		// Token: 0x04003F9E RID: 16286
		public const short PaintingColdSnap = 3056;

		// Token: 0x04003F9F RID: 16287
		public const short PaintingCursedSaint = 3057;

		// Token: 0x04003FA0 RID: 16288
		public const short PaintingSnowfellas = 3058;

		// Token: 0x04003FA1 RID: 16289
		public const short PaintingTheSeason = 3059;

		// Token: 0x04003FA2 RID: 16290
		public const short BoneRattle = 3060;

		// Token: 0x04003FA3 RID: 16291
		public const short ArchitectGizmoPack = 3061;

		// Token: 0x04003FA4 RID: 16292
		public const short CrimsonHeart = 3062;

		// Token: 0x04003FA5 RID: 16293
		public const short Meowmere = 3063;

		// Token: 0x04003FA6 RID: 16294
		public const short Sundial = 3064;

		// Token: 0x04003FA7 RID: 16295
		public const short StarWrath = 3065;

		// Token: 0x04003FA8 RID: 16296
		public const short MarbleBlock = 3066;

		// Token: 0x04003FA9 RID: 16297
		public const short HellstoneBrickWall = 3067;

		// Token: 0x04003FAA RID: 16298
		public const short CordageGuide = 3068;

		// Token: 0x04003FAB RID: 16299
		public const short WandofSparking = 3069;

		// Token: 0x04003FAC RID: 16300
		public const short GoldBirdCage = 3070;

		// Token: 0x04003FAD RID: 16301
		public const short GoldBunnyCage = 3071;

		// Token: 0x04003FAE RID: 16302
		public const short GoldButterflyCage = 3072;

		// Token: 0x04003FAF RID: 16303
		public const short GoldFrogCage = 3073;

		// Token: 0x04003FB0 RID: 16304
		public const short GoldGrasshopperCage = 3074;

		// Token: 0x04003FB1 RID: 16305
		public const short GoldMouseCage = 3075;

		// Token: 0x04003FB2 RID: 16306
		public const short GoldWormCage = 3076;

		// Token: 0x04003FB3 RID: 16307
		public const short SilkRope = 3077;

		// Token: 0x04003FB4 RID: 16308
		public const short WebRope = 3078;

		// Token: 0x04003FB5 RID: 16309
		public const short SilkRopeCoil = 3079;

		// Token: 0x04003FB6 RID: 16310
		public const short WebRopeCoil = 3080;

		// Token: 0x04003FB7 RID: 16311
		public const short Marble = 3081;

		// Token: 0x04003FB8 RID: 16312
		public const short MarbleWall = 3082;

		// Token: 0x04003FB9 RID: 16313
		public const short MarbleBlockWall = 3083;

		// Token: 0x04003FBA RID: 16314
		public const short Radar = 3084;

		// Token: 0x04003FBB RID: 16315
		public const short LockBox = 3085;

		// Token: 0x04003FBC RID: 16316
		public const short Granite = 3086;

		// Token: 0x04003FBD RID: 16317
		public const short GraniteBlock = 3087;

		// Token: 0x04003FBE RID: 16318
		public const short GraniteWall = 3088;

		// Token: 0x04003FBF RID: 16319
		public const short GraniteBlockWall = 3089;

		// Token: 0x04003FC0 RID: 16320
		public const short RoyalGel = 3090;

		// Token: 0x04003FC1 RID: 16321
		public const short NightKey = 3091;

		// Token: 0x04003FC2 RID: 16322
		public const short LightKey = 3092;

		// Token: 0x04003FC3 RID: 16323
		public const short HerbBag = 3093;

		// Token: 0x04003FC4 RID: 16324
		public const short Javelin = 3094;

		// Token: 0x04003FC5 RID: 16325
		public const short TallyCounter = 3095;

		// Token: 0x04003FC6 RID: 16326
		public const short Sextant = 3096;

		// Token: 0x04003FC7 RID: 16327
		public const short EoCShield = 3097;

		// Token: 0x04003FC8 RID: 16328
		public const short ButchersChainsaw = 3098;

		// Token: 0x04003FC9 RID: 16329
		public const short Stopwatch = 3099;

		// Token: 0x04003FCA RID: 16330
		public const short MeteoriteBrick = 3100;

		// Token: 0x04003FCB RID: 16331
		public const short MeteoriteBrickWall = 3101;

		// Token: 0x04003FCC RID: 16332
		public const short MetalDetector = 3102;

		// Token: 0x04003FCD RID: 16333
		public const short EndlessQuiver = 3103;

		// Token: 0x04003FCE RID: 16334
		public const short EndlessMusketPouch = 3104;

		// Token: 0x04003FCF RID: 16335
		public const short ToxicFlask = 3105;

		// Token: 0x04003FD0 RID: 16336
		public const short PsychoKnife = 3106;

		// Token: 0x04003FD1 RID: 16337
		public const short NailGun = 3107;

		// Token: 0x04003FD2 RID: 16338
		public const short Nail = 3108;

		// Token: 0x04003FD3 RID: 16339
		public const short NightVisionHelmet = 3109;

		// Token: 0x04003FD4 RID: 16340
		public const short CelestialShell = 3110;

		// Token: 0x04003FD5 RID: 16341
		public const short PinkGel = 3111;

		// Token: 0x04003FD6 RID: 16342
		public const short BouncyGlowstick = 3112;

		// Token: 0x04003FD7 RID: 16343
		public const short PinkSlimeBlock = 3113;

		// Token: 0x04003FD8 RID: 16344
		public const short PinkTorch = 3114;

		// Token: 0x04003FD9 RID: 16345
		public const short BouncyBomb = 3115;

		// Token: 0x04003FDA RID: 16346
		public const short BouncyGrenade = 3116;

		// Token: 0x04003FDB RID: 16347
		public const short PeaceCandle = 3117;

		// Token: 0x04003FDC RID: 16348
		public const short LifeformAnalyzer = 3118;

		// Token: 0x04003FDD RID: 16349
		public const short DPSMeter = 3119;

		// Token: 0x04003FDE RID: 16350
		public const short FishermansGuide = 3120;

		// Token: 0x04003FDF RID: 16351
		public const short GoblinTech = 3121;

		// Token: 0x04003FE0 RID: 16352
		public const short REK = 3122;

		// Token: 0x04003FE1 RID: 16353
		public const short PDA = 3123;

		// Token: 0x04003FE2 RID: 16354
		public const short CellPhone = 3124;

		// Token: 0x04003FE3 RID: 16355
		public const short GraniteChest = 3125;

		// Token: 0x04003FE4 RID: 16356
		public const short MeteoriteClock = 3126;

		// Token: 0x04003FE5 RID: 16357
		public const short MarbleClock = 3127;

		// Token: 0x04003FE6 RID: 16358
		public const short GraniteClock = 3128;

		// Token: 0x04003FE7 RID: 16359
		public const short MeteoriteDoor = 3129;

		// Token: 0x04003FE8 RID: 16360
		public const short MarbleDoor = 3130;

		// Token: 0x04003FE9 RID: 16361
		public const short GraniteDoor = 3131;

		// Token: 0x04003FEA RID: 16362
		public const short MeteoriteDresser = 3132;

		// Token: 0x04003FEB RID: 16363
		public const short MarbleDresser = 3133;

		// Token: 0x04003FEC RID: 16364
		public const short GraniteDresser = 3134;

		// Token: 0x04003FED RID: 16365
		public const short MeteoriteLamp = 3135;

		// Token: 0x04003FEE RID: 16366
		public const short MarbleLamp = 3136;

		// Token: 0x04003FEF RID: 16367
		public const short GraniteLamp = 3137;

		// Token: 0x04003FF0 RID: 16368
		public const short MeteoriteLantern = 3138;

		// Token: 0x04003FF1 RID: 16369
		public const short MarbleLantern = 3139;

		// Token: 0x04003FF2 RID: 16370
		public const short GraniteLantern = 3140;

		// Token: 0x04003FF3 RID: 16371
		public const short MeteoritePiano = 3141;

		// Token: 0x04003FF4 RID: 16372
		public const short MarblePiano = 3142;

		// Token: 0x04003FF5 RID: 16373
		public const short GranitePiano = 3143;

		// Token: 0x04003FF6 RID: 16374
		public const short MeteoritePlatform = 3144;

		// Token: 0x04003FF7 RID: 16375
		public const short MarblePlatform = 3145;

		// Token: 0x04003FF8 RID: 16376
		public const short GranitePlatform = 3146;

		// Token: 0x04003FF9 RID: 16377
		public const short MeteoriteSink = 3147;

		// Token: 0x04003FFA RID: 16378
		public const short MarbleSink = 3148;

		// Token: 0x04003FFB RID: 16379
		public const short GraniteSink = 3149;

		// Token: 0x04003FFC RID: 16380
		public const short MeteoriteSofa = 3150;

		// Token: 0x04003FFD RID: 16381
		public const short MarbleSofa = 3151;

		// Token: 0x04003FFE RID: 16382
		public const short GraniteSofa = 3152;

		// Token: 0x04003FFF RID: 16383
		public const short MeteoriteTable = 3153;

		// Token: 0x04004000 RID: 16384
		public const short MarbleTable = 3154;

		// Token: 0x04004001 RID: 16385
		public const short GraniteTable = 3155;

		// Token: 0x04004002 RID: 16386
		public const short MeteoriteWorkBench = 3156;

		// Token: 0x04004003 RID: 16387
		public const short MarbleWorkBench = 3157;

		// Token: 0x04004004 RID: 16388
		public const short GraniteWorkBench = 3158;

		// Token: 0x04004005 RID: 16389
		public const short MeteoriteBathtub = 3159;

		// Token: 0x04004006 RID: 16390
		public const short MarbleBathtub = 3160;

		// Token: 0x04004007 RID: 16391
		public const short GraniteBathtub = 3161;

		// Token: 0x04004008 RID: 16392
		public const short MeteoriteBed = 3162;

		// Token: 0x04004009 RID: 16393
		public const short MarbleBed = 3163;

		// Token: 0x0400400A RID: 16394
		public const short GraniteBed = 3164;

		// Token: 0x0400400B RID: 16395
		public const short MeteoriteBookcase = 3165;

		// Token: 0x0400400C RID: 16396
		public const short MarbleBookcase = 3166;

		// Token: 0x0400400D RID: 16397
		public const short GraniteBookcase = 3167;

		// Token: 0x0400400E RID: 16398
		public const short MeteoriteCandelabra = 3168;

		// Token: 0x0400400F RID: 16399
		public const short MarbleCandelabra = 3169;

		// Token: 0x04004010 RID: 16400
		public const short GraniteCandelabra = 3170;

		// Token: 0x04004011 RID: 16401
		public const short MeteoriteCandle = 3171;

		// Token: 0x04004012 RID: 16402
		public const short MarbleCandle = 3172;

		// Token: 0x04004013 RID: 16403
		public const short GraniteCandle = 3173;

		// Token: 0x04004014 RID: 16404
		public const short MeteoriteChair = 3174;

		// Token: 0x04004015 RID: 16405
		public const short MarbleChair = 3175;

		// Token: 0x04004016 RID: 16406
		public const short GraniteChair = 3176;

		// Token: 0x04004017 RID: 16407
		public const short MeteoriteChandelier = 3177;

		// Token: 0x04004018 RID: 16408
		public const short MarbleChandelier = 3178;

		// Token: 0x04004019 RID: 16409
		public const short GraniteChandelier = 3179;

		// Token: 0x0400401A RID: 16410
		public const short MeteoriteChest = 3180;

		// Token: 0x0400401B RID: 16411
		public const short MarbleChest = 3181;

		// Token: 0x0400401C RID: 16412
		public const short MagicWaterDropper = 3182;

		// Token: 0x0400401D RID: 16413
		public const short GoldenBugNet = 3183;

		// Token: 0x0400401E RID: 16414
		public const short MagicLavaDropper = 3184;

		// Token: 0x0400401F RID: 16415
		public const short MagicHoneyDropper = 3185;

		// Token: 0x04004020 RID: 16416
		public const short EmptyDropper = 3186;

		// Token: 0x04004021 RID: 16417
		public const short GladiatorHelmet = 3187;

		// Token: 0x04004022 RID: 16418
		public const short GladiatorBreastplate = 3188;

		// Token: 0x04004023 RID: 16419
		public const short GladiatorLeggings = 3189;

		// Token: 0x04004024 RID: 16420
		public const short ReflectiveDye = 3190;

		// Token: 0x04004025 RID: 16421
		public const short EnchantedNightcrawler = 3191;

		// Token: 0x04004026 RID: 16422
		public const short Grubby = 3192;

		// Token: 0x04004027 RID: 16423
		public const short Sluggy = 3193;

		// Token: 0x04004028 RID: 16424
		public const short Buggy = 3194;

		// Token: 0x04004029 RID: 16425
		public const short GrubSoup = 3195;

		// Token: 0x0400402A RID: 16426
		public const short BombFish = 3196;

		// Token: 0x0400402B RID: 16427
		public const short FrostDaggerfish = 3197;

		// Token: 0x0400402C RID: 16428
		public const short SharpeningStation = 3198;

		// Token: 0x0400402D RID: 16429
		public const short IceMirror = 3199;

		// Token: 0x0400402E RID: 16430
		public const short SailfishBoots = 3200;

		// Token: 0x0400402F RID: 16431
		public const short TsunamiInABottle = 3201;

		// Token: 0x04004030 RID: 16432
		public const short TargetDummy = 3202;

		// Token: 0x04004031 RID: 16433
		public const short CorruptFishingCrate = 3203;

		// Token: 0x04004032 RID: 16434
		public const short CrimsonFishingCrate = 3204;

		// Token: 0x04004033 RID: 16435
		public const short DungeonFishingCrate = 3205;

		// Token: 0x04004034 RID: 16436
		public const short FloatingIslandFishingCrate = 3206;

		// Token: 0x04004035 RID: 16437
		public const short HallowedFishingCrate = 3207;

		// Token: 0x04004036 RID: 16438
		public const short JungleFishingCrate = 3208;

		// Token: 0x04004037 RID: 16439
		public const short CrystalSerpent = 3209;

		// Token: 0x04004038 RID: 16440
		public const short Toxikarp = 3210;

		// Token: 0x04004039 RID: 16441
		public const short Bladetongue = 3211;

		// Token: 0x0400403A RID: 16442
		public const short SharkToothNecklace = 3212;

		// Token: 0x0400403B RID: 16443
		public const short MoneyTrough = 3213;

		// Token: 0x0400403C RID: 16444
		public const short Bubble = 3214;

		// Token: 0x0400403D RID: 16445
		public const short DayBloomPlanterBox = 3215;

		// Token: 0x0400403E RID: 16446
		public const short MoonglowPlanterBox = 3216;

		// Token: 0x0400403F RID: 16447
		public const short CorruptPlanterBox = 3217;

		// Token: 0x04004040 RID: 16448
		public const short CrimsonPlanterBox = 3218;

		// Token: 0x04004041 RID: 16449
		public const short BlinkrootPlanterBox = 3219;

		// Token: 0x04004042 RID: 16450
		public const short WaterleafPlanterBox = 3220;

		// Token: 0x04004043 RID: 16451
		public const short ShiverthornPlanterBox = 3221;

		// Token: 0x04004044 RID: 16452
		public const short FireBlossomPlanterBox = 3222;

		// Token: 0x04004045 RID: 16453
		public const short BrainOfConfusion = 3223;

		// Token: 0x04004046 RID: 16454
		public const short WormScarf = 3224;

		// Token: 0x04004047 RID: 16455
		public const short BalloonPufferfish = 3225;

		// Token: 0x04004048 RID: 16456
		public const short BejeweledValkyrieHead = 3226;

		// Token: 0x04004049 RID: 16457
		public const short BejeweledValkyrieBody = 3227;

		// Token: 0x0400404A RID: 16458
		public const short BejeweledValkyrieWing = 3228;

		// Token: 0x0400404B RID: 16459
		public const short RichGravestone1 = 3229;

		// Token: 0x0400404C RID: 16460
		public const short RichGravestone2 = 3230;

		// Token: 0x0400404D RID: 16461
		public const short RichGravestone3 = 3231;

		// Token: 0x0400404E RID: 16462
		public const short RichGravestone4 = 3232;

		// Token: 0x0400404F RID: 16463
		public const short RichGravestone5 = 3233;

		// Token: 0x04004050 RID: 16464
		public const short CrystalBlock = 3234;

		// Token: 0x04004051 RID: 16465
		public const short MusicBoxMartians = 3235;

		// Token: 0x04004052 RID: 16466
		public const short MusicBoxPirates = 3236;

		// Token: 0x04004053 RID: 16467
		public const short MusicBoxHell = 3237;

		// Token: 0x04004054 RID: 16468
		public const short CrystalBlockWall = 3238;

		// Token: 0x04004055 RID: 16469
		public const short Trapdoor = 3239;

		// Token: 0x04004056 RID: 16470
		public const short TallGate = 3240;

		// Token: 0x04004057 RID: 16471
		public const short SharkronBalloon = 3241;

		// Token: 0x04004058 RID: 16472
		public const short TaxCollectorHat = 3242;

		// Token: 0x04004059 RID: 16473
		public const short TaxCollectorSuit = 3243;

		// Token: 0x0400405A RID: 16474
		public const short TaxCollectorPants = 3244;

		// Token: 0x0400405B RID: 16475
		public const short BoneGlove = 3245;

		// Token: 0x0400405C RID: 16476
		public const short ClothierJacket = 3246;

		// Token: 0x0400405D RID: 16477
		public const short ClothierPants = 3247;

		// Token: 0x0400405E RID: 16478
		public const short DyeTraderTurban = 3248;

		// Token: 0x0400405F RID: 16479
		public const short DeadlySphereStaff = 3249;

		// Token: 0x04004060 RID: 16480
		public const short BalloonHorseshoeFart = 3250;

		// Token: 0x04004061 RID: 16481
		public const short BalloonHorseshoeHoney = 3251;

		// Token: 0x04004062 RID: 16482
		public const short BalloonHorseshoeSharkron = 3252;

		// Token: 0x04004063 RID: 16483
		public const short LavaLamp = 3253;

		// Token: 0x04004064 RID: 16484
		public const short CageEnchantedNightcrawler = 3254;

		// Token: 0x04004065 RID: 16485
		public const short CageBuggy = 3255;

		// Token: 0x04004066 RID: 16486
		public const short CageGrubby = 3256;

		// Token: 0x04004067 RID: 16487
		public const short CageSluggy = 3257;

		// Token: 0x04004068 RID: 16488
		public const short SlapHand = 3258;

		// Token: 0x04004069 RID: 16489
		public const short TwilightHairDye = 3259;

		// Token: 0x0400406A RID: 16490
		public const short BlessedApple = 3260;

		// Token: 0x0400406B RID: 16491
		public const short SpectreBar = 3261;

		// Token: 0x0400406C RID: 16492
		public const short Code1 = 3262;

		// Token: 0x0400406D RID: 16493
		public const short BuccaneerBandana = 3263;

		// Token: 0x0400406E RID: 16494
		public const short BuccaneerShirt = 3264;

		// Token: 0x0400406F RID: 16495
		public const short BuccaneerPants = 3265;

		// Token: 0x04004070 RID: 16496
		public const short ObsidianHelm = 3266;

		// Token: 0x04004071 RID: 16497
		public const short ObsidianShirt = 3267;

		// Token: 0x04004072 RID: 16498
		public const short ObsidianPants = 3268;

		// Token: 0x04004073 RID: 16499
		public const short MedusaHead = 3269;

		// Token: 0x04004074 RID: 16500
		public const short ItemFrame = 3270;

		// Token: 0x04004075 RID: 16501
		public const short Sandstone = 3271;

		// Token: 0x04004076 RID: 16502
		public const short HardenedSand = 3272;

		// Token: 0x04004077 RID: 16503
		public const short SandstoneWall = 3273;

		// Token: 0x04004078 RID: 16504
		public const short CorruptHardenedSand = 3274;

		// Token: 0x04004079 RID: 16505
		public const short CrimsonHardenedSand = 3275;

		// Token: 0x0400407A RID: 16506
		public const short CorruptSandstone = 3276;

		// Token: 0x0400407B RID: 16507
		public const short CrimsonSandstone = 3277;

		// Token: 0x0400407C RID: 16508
		public const short WoodYoyo = 3278;

		// Token: 0x0400407D RID: 16509
		public const short CorruptYoyo = 3279;

		// Token: 0x0400407E RID: 16510
		public const short CrimsonYoyo = 3280;

		// Token: 0x0400407F RID: 16511
		public const short JungleYoyo = 3281;

		// Token: 0x04004080 RID: 16512
		public const short Cascade = 3282;

		// Token: 0x04004081 RID: 16513
		public const short Chik = 3283;

		// Token: 0x04004082 RID: 16514
		public const short Code2 = 3284;

		// Token: 0x04004083 RID: 16515
		public const short Rally = 3285;

		// Token: 0x04004084 RID: 16516
		public const short Yelets = 3286;

		// Token: 0x04004085 RID: 16517
		public const short RedsYoyo = 3287;

		// Token: 0x04004086 RID: 16518
		public const short ValkyrieYoyo = 3288;

		// Token: 0x04004087 RID: 16519
		public const short Amarok = 3289;

		// Token: 0x04004088 RID: 16520
		public const short HelFire = 3290;

		// Token: 0x04004089 RID: 16521
		public const short Kraken = 3291;

		// Token: 0x0400408A RID: 16522
		public const short TheEyeOfCthulhu = 3292;

		// Token: 0x0400408B RID: 16523
		public const short RedString = 3293;

		// Token: 0x0400408C RID: 16524
		public const short OrangeString = 3294;

		// Token: 0x0400408D RID: 16525
		public const short YellowString = 3295;

		// Token: 0x0400408E RID: 16526
		public const short LimeString = 3296;

		// Token: 0x0400408F RID: 16527
		public const short GreenString = 3297;

		// Token: 0x04004090 RID: 16528
		public const short TealString = 3298;

		// Token: 0x04004091 RID: 16529
		public const short CyanString = 3299;

		// Token: 0x04004092 RID: 16530
		public const short SkyBlueString = 3300;

		// Token: 0x04004093 RID: 16531
		public const short BlueString = 3301;

		// Token: 0x04004094 RID: 16532
		public const short PurpleString = 3302;

		// Token: 0x04004095 RID: 16533
		public const short VioletString = 3303;

		// Token: 0x04004096 RID: 16534
		public const short PinkString = 3304;

		// Token: 0x04004097 RID: 16535
		public const short BrownString = 3305;

		// Token: 0x04004098 RID: 16536
		public const short WhiteString = 3306;

		// Token: 0x04004099 RID: 16537
		public const short RainbowString = 3307;

		// Token: 0x0400409A RID: 16538
		public const short BlackString = 3308;

		// Token: 0x0400409B RID: 16539
		public const short BlackCounterweight = 3309;

		// Token: 0x0400409C RID: 16540
		public const short BlueCounterweight = 3310;

		// Token: 0x0400409D RID: 16541
		public const short GreenCounterweight = 3311;

		// Token: 0x0400409E RID: 16542
		public const short PurpleCounterweight = 3312;

		// Token: 0x0400409F RID: 16543
		public const short RedCounterweight = 3313;

		// Token: 0x040040A0 RID: 16544
		public const short YellowCounterweight = 3314;

		// Token: 0x040040A1 RID: 16545
		public const short FormatC = 3315;

		// Token: 0x040040A2 RID: 16546
		public const short Gradient = 3316;

		// Token: 0x040040A3 RID: 16547
		public const short Valor = 3317;

		// Token: 0x040040A4 RID: 16548
		public const short KingSlimeBossBag = 3318;

		// Token: 0x040040A5 RID: 16549
		public const short EyeOfCthulhuBossBag = 3319;

		// Token: 0x040040A6 RID: 16550
		public const short EaterOfWorldsBossBag = 3320;

		// Token: 0x040040A7 RID: 16551
		public const short BrainOfCthulhuBossBag = 3321;

		// Token: 0x040040A8 RID: 16552
		public const short QueenBeeBossBag = 3322;

		// Token: 0x040040A9 RID: 16553
		public const short SkeletronBossBag = 3323;

		// Token: 0x040040AA RID: 16554
		public const short WallOfFleshBossBag = 3324;

		// Token: 0x040040AB RID: 16555
		public const short DestroyerBossBag = 3325;

		// Token: 0x040040AC RID: 16556
		public const short TwinsBossBag = 3326;

		// Token: 0x040040AD RID: 16557
		public const short SkeletronPrimeBossBag = 3327;

		// Token: 0x040040AE RID: 16558
		public const short PlanteraBossBag = 3328;

		// Token: 0x040040AF RID: 16559
		public const short GolemBossBag = 3329;

		// Token: 0x040040B0 RID: 16560
		public const short FishronBossBag = 3330;

		// Token: 0x040040B1 RID: 16561
		public const short CultistBossBag = 3331;

		// Token: 0x040040B2 RID: 16562
		public const short MoonLordBossBag = 3332;

		// Token: 0x040040B3 RID: 16563
		public const short HiveBackpack = 3333;

		// Token: 0x040040B4 RID: 16564
		public const short YoYoGlove = 3334;

		// Token: 0x040040B5 RID: 16565
		public const short DemonHeart = 3335;

		// Token: 0x040040B6 RID: 16566
		public const short SporeSac = 3336;

		// Token: 0x040040B7 RID: 16567
		public const short ShinyStone = 3337;

		// Token: 0x040040B8 RID: 16568
		public const short HallowHardenedSand = 3338;

		// Token: 0x040040B9 RID: 16569
		public const short HallowSandstone = 3339;

		// Token: 0x040040BA RID: 16570
		public const short HardenedSandWall = 3340;

		// Token: 0x040040BB RID: 16571
		public const short CorruptHardenedSandWall = 3341;

		// Token: 0x040040BC RID: 16572
		public const short CrimsonHardenedSandWall = 3342;

		// Token: 0x040040BD RID: 16573
		public const short HallowHardenedSandWall = 3343;

		// Token: 0x040040BE RID: 16574
		public const short CorruptSandstoneWall = 3344;

		// Token: 0x040040BF RID: 16575
		public const short CrimsonSandstoneWall = 3345;

		// Token: 0x040040C0 RID: 16576
		public const short HallowSandstoneWall = 3346;

		// Token: 0x040040C1 RID: 16577
		public const short DesertFossil = 3347;

		// Token: 0x040040C2 RID: 16578
		public const short DesertFossilWall = 3348;

		// Token: 0x040040C3 RID: 16579
		public const short DyeTradersScimitar = 3349;

		// Token: 0x040040C4 RID: 16580
		public const short PainterPaintballGun = 3350;

		// Token: 0x040040C5 RID: 16581
		public const short TaxCollectorsStickOfDoom = 3351;

		// Token: 0x040040C6 RID: 16582
		public const short StylistKilLaKillScissorsIWish = 3352;

		// Token: 0x040040C7 RID: 16583
		public const short MinecartMech = 3353;

		// Token: 0x040040C8 RID: 16584
		public const short MechanicalWheelPiece = 3354;

		// Token: 0x040040C9 RID: 16585
		public const short MechanicalWagonPiece = 3355;

		// Token: 0x040040CA RID: 16586
		public const short MechanicalBatteryPiece = 3356;

		// Token: 0x040040CB RID: 16587
		public const short AncientCultistTrophy = 3357;

		// Token: 0x040040CC RID: 16588
		public const short MartianSaucerTrophy = 3358;

		// Token: 0x040040CD RID: 16589
		public const short FlyingDutchmanTrophy = 3359;

		// Token: 0x040040CE RID: 16590
		public const short LivingMahoganyWand = 3360;

		// Token: 0x040040CF RID: 16591
		public const short LivingMahoganyLeafWand = 3361;

		// Token: 0x040040D0 RID: 16592
		public const short FallenTuxedoShirt = 3362;

		// Token: 0x040040D1 RID: 16593
		public const short FallenTuxedoPants = 3363;

		// Token: 0x040040D2 RID: 16594
		public const short Fireplace = 3364;

		// Token: 0x040040D3 RID: 16595
		public const short Chimney = 3365;

		// Token: 0x040040D4 RID: 16596
		public const short YoyoBag = 3366;

		// Token: 0x040040D5 RID: 16597
		public const short ShrimpyTruffle = 3367;

		// Token: 0x040040D6 RID: 16598
		public const short Arkhalis = 3368;

		// Token: 0x040040D7 RID: 16599
		public const short ConfettiCannon = 3369;

		// Token: 0x040040D8 RID: 16600
		public const short MusicBoxTowers = 3370;

		// Token: 0x040040D9 RID: 16601
		public const short MusicBoxGoblins = 3371;

		// Token: 0x040040DA RID: 16602
		public const short BossMaskCultist = 3372;

		// Token: 0x040040DB RID: 16603
		public const short BossMaskMoonlord = 3373;

		// Token: 0x040040DC RID: 16604
		public const short FossilHelm = 3374;

		// Token: 0x040040DD RID: 16605
		public const short FossilShirt = 3375;

		// Token: 0x040040DE RID: 16606
		public const short FossilPants = 3376;

		// Token: 0x040040DF RID: 16607
		public const short AmberStaff = 3377;

		// Token: 0x040040E0 RID: 16608
		public const short BoneJavelin = 3378;

		// Token: 0x040040E1 RID: 16609
		public const short BoneDagger = 3379;

		// Token: 0x040040E2 RID: 16610
		public const short FossilOre = 3380;

		// Token: 0x040040E3 RID: 16611
		public const short StardustHelmet = 3381;

		// Token: 0x040040E4 RID: 16612
		public const short StardustBreastplate = 3382;

		// Token: 0x040040E5 RID: 16613
		public const short StardustLeggings = 3383;

		// Token: 0x040040E6 RID: 16614
		public const short PortalGun = 3384;

		// Token: 0x040040E7 RID: 16615
		public const short StrangePlant1 = 3385;

		// Token: 0x040040E8 RID: 16616
		public const short StrangePlant2 = 3386;

		// Token: 0x040040E9 RID: 16617
		public const short StrangePlant3 = 3387;

		// Token: 0x040040EA RID: 16618
		public const short StrangePlant4 = 3388;

		// Token: 0x040040EB RID: 16619
		public const short Terrarian = 3389;

		// Token: 0x040040EC RID: 16620
		public const short GoblinSummonerBanner = 3390;

		// Token: 0x040040ED RID: 16621
		public const short SalamanderBanner = 3391;

		// Token: 0x040040EE RID: 16622
		public const short GiantShellyBanner = 3392;

		// Token: 0x040040EF RID: 16623
		public const short CrawdadBanner = 3393;

		// Token: 0x040040F0 RID: 16624
		public const short FritzBanner = 3394;

		// Token: 0x040040F1 RID: 16625
		public const short CreatureFromTheDeepBanner = 3395;

		// Token: 0x040040F2 RID: 16626
		public const short DrManFlyBanner = 3396;

		// Token: 0x040040F3 RID: 16627
		public const short MothronBanner = 3397;

		// Token: 0x040040F4 RID: 16628
		public const short SeveredHandBanner = 3398;

		// Token: 0x040040F5 RID: 16629
		public const short ThePossessedBanner = 3399;

		// Token: 0x040040F6 RID: 16630
		public const short ButcherBanner = 3400;

		// Token: 0x040040F7 RID: 16631
		public const short PsychoBanner = 3401;

		// Token: 0x040040F8 RID: 16632
		public const short DeadlySphereBanner = 3402;

		// Token: 0x040040F9 RID: 16633
		public const short NailheadBanner = 3403;

		// Token: 0x040040FA RID: 16634
		public const short PoisonousSporeBanner = 3404;

		// Token: 0x040040FB RID: 16635
		public const short MedusaBanner = 3405;

		// Token: 0x040040FC RID: 16636
		public const short GreekSkeletonBanner = 3406;

		// Token: 0x040040FD RID: 16637
		public const short GraniteFlyerBanner = 3407;

		// Token: 0x040040FE RID: 16638
		public const short GraniteGolemBanner = 3408;

		// Token: 0x040040FF RID: 16639
		public const short BloodZombieBanner = 3409;

		// Token: 0x04004100 RID: 16640
		public const short DripplerBanner = 3410;

		// Token: 0x04004101 RID: 16641
		public const short TombCrawlerBanner = 3411;

		// Token: 0x04004102 RID: 16642
		public const short DuneSplicerBanner = 3412;

		// Token: 0x04004103 RID: 16643
		public const short FlyingAntlionBanner = 3413;

		// Token: 0x04004104 RID: 16644
		public const short WalkingAntlionBanner = 3414;

		// Token: 0x04004105 RID: 16645
		public const short DesertGhoulBanner = 3415;

		// Token: 0x04004106 RID: 16646
		public const short DesertLamiaBanner = 3416;

		// Token: 0x04004107 RID: 16647
		public const short DesertDjinnBanner = 3417;

		// Token: 0x04004108 RID: 16648
		public const short DesertBasiliskBanner = 3418;

		// Token: 0x04004109 RID: 16649
		public const short RavagerScorpionBanner = 3419;

		// Token: 0x0400410A RID: 16650
		public const short StardustSoldierBanner = 3420;

		// Token: 0x0400410B RID: 16651
		public const short StardustWormBanner = 3421;

		// Token: 0x0400410C RID: 16652
		public const short StardustJellyfishBanner = 3422;

		// Token: 0x0400410D RID: 16653
		public const short StardustSpiderBanner = 3423;

		// Token: 0x0400410E RID: 16654
		public const short StardustSmallCellBanner = 3424;

		// Token: 0x0400410F RID: 16655
		public const short StardustLargeCellBanner = 3425;

		// Token: 0x04004110 RID: 16656
		public const short SolarCoriteBanner = 3426;

		// Token: 0x04004111 RID: 16657
		public const short SolarSrollerBanner = 3427;

		// Token: 0x04004112 RID: 16658
		public const short SolarCrawltipedeBanner = 3428;

		// Token: 0x04004113 RID: 16659
		public const short SolarDrakomireRiderBanner = 3429;

		// Token: 0x04004114 RID: 16660
		public const short SolarDrakomireBanner = 3430;

		// Token: 0x04004115 RID: 16661
		public const short SolarSolenianBanner = 3431;

		// Token: 0x04004116 RID: 16662
		public const short NebulaSoldierBanner = 3432;

		// Token: 0x04004117 RID: 16663
		public const short NebulaHeadcrabBanner = 3433;

		// Token: 0x04004118 RID: 16664
		public const short NebulaBrainBanner = 3434;

		// Token: 0x04004119 RID: 16665
		public const short NebulaBeastBanner = 3435;

		// Token: 0x0400411A RID: 16666
		public const short VortexLarvaBanner = 3436;

		// Token: 0x0400411B RID: 16667
		public const short VortexHornetQueenBanner = 3437;

		// Token: 0x0400411C RID: 16668
		public const short VortexHornetBanner = 3438;

		// Token: 0x0400411D RID: 16669
		public const short VortexSoldierBanner = 3439;

		// Token: 0x0400411E RID: 16670
		public const short VortexRiflemanBanner = 3440;

		// Token: 0x0400411F RID: 16671
		public const short PirateCaptainBanner = 3441;

		// Token: 0x04004120 RID: 16672
		public const short PirateDeadeyeBanner = 3442;

		// Token: 0x04004121 RID: 16673
		public const short PirateCorsairBanner = 3443;

		// Token: 0x04004122 RID: 16674
		public const short PirateCrossbowerBanner = 3444;

		// Token: 0x04004123 RID: 16675
		public const short MartianWalkerBanner = 3445;

		// Token: 0x04004124 RID: 16676
		public const short RedDevilBanner = 3446;

		// Token: 0x04004125 RID: 16677
		public const short PinkJellyfishBanner = 3447;

		// Token: 0x04004126 RID: 16678
		public const short GreenJellyfishBanner = 3448;

		// Token: 0x04004127 RID: 16679
		public const short DarkMummyBanner = 3449;

		// Token: 0x04004128 RID: 16680
		public const short LightMummyBanner = 3450;

		// Token: 0x04004129 RID: 16681
		public const short AngryBonesBanner = 3451;

		// Token: 0x0400412A RID: 16682
		public const short IceTortoiseBanner = 3452;

		// Token: 0x0400412B RID: 16683
		public const short NebulaPickup1 = 3453;

		// Token: 0x0400412C RID: 16684
		public const short NebulaPickup2 = 3454;

		// Token: 0x0400412D RID: 16685
		public const short NebulaPickup3 = 3455;

		// Token: 0x0400412E RID: 16686
		public const short FragmentVortex = 3456;

		// Token: 0x0400412F RID: 16687
		public const short FragmentNebula = 3457;

		// Token: 0x04004130 RID: 16688
		public const short FragmentSolar = 3458;

		// Token: 0x04004131 RID: 16689
		public const short FragmentStardust = 3459;

		// Token: 0x04004132 RID: 16690
		public const short LunarOre = 3460;

		// Token: 0x04004133 RID: 16691
		public const short LunarBrick = 3461;

		// Token: 0x04004134 RID: 16692
		public const short StardustAxe = 3462;

		// Token: 0x04004135 RID: 16693
		public const short StardustChainsaw = 3463;

		// Token: 0x04004136 RID: 16694
		public const short StardustDrill = 3464;

		// Token: 0x04004137 RID: 16695
		public const short StardustHammer = 3465;

		// Token: 0x04004138 RID: 16696
		public const short StardustPickaxe = 3466;

		// Token: 0x04004139 RID: 16697
		public const short LunarBar = 3467;

		// Token: 0x0400413A RID: 16698
		public const short WingsSolar = 3468;

		// Token: 0x0400413B RID: 16699
		public const short WingsVortex = 3469;

		// Token: 0x0400413C RID: 16700
		public const short WingsNebula = 3470;

		// Token: 0x0400413D RID: 16701
		public const short WingsStardust = 3471;

		// Token: 0x0400413E RID: 16702
		public const short LunarBrickWall = 3472;

		// Token: 0x0400413F RID: 16703
		public const short SolarEruption = 3473;

		// Token: 0x04004140 RID: 16704
		public const short StardustCellStaff = 3474;

		// Token: 0x04004141 RID: 16705
		public const short VortexBeater = 3475;

		// Token: 0x04004142 RID: 16706
		public const short NebulaArcanum = 3476;

		// Token: 0x04004143 RID: 16707
		public const short BloodWater = 3477;

		// Token: 0x04004144 RID: 16708
		public const short TheBrideHat = 3478;

		// Token: 0x04004145 RID: 16709
		public const short TheBrideDress = 3479;

		// Token: 0x04004146 RID: 16710
		public const short PlatinumBow = 3480;

		// Token: 0x04004147 RID: 16711
		public const short PlatinumHammer = 3481;

		// Token: 0x04004148 RID: 16712
		public const short PlatinumAxe = 3482;

		// Token: 0x04004149 RID: 16713
		public const short PlatinumShortsword = 3483;

		// Token: 0x0400414A RID: 16714
		public const short PlatinumBroadsword = 3484;

		// Token: 0x0400414B RID: 16715
		public const short PlatinumPickaxe = 3485;

		// Token: 0x0400414C RID: 16716
		public const short TungstenBow = 3486;

		// Token: 0x0400414D RID: 16717
		public const short TungstenHammer = 3487;

		// Token: 0x0400414E RID: 16718
		public const short TungstenAxe = 3488;

		// Token: 0x0400414F RID: 16719
		public const short TungstenShortsword = 3489;

		// Token: 0x04004150 RID: 16720
		public const short TungstenBroadsword = 3490;

		// Token: 0x04004151 RID: 16721
		public const short TungstenPickaxe = 3491;

		// Token: 0x04004152 RID: 16722
		public const short LeadBow = 3492;

		// Token: 0x04004153 RID: 16723
		public const short LeadHammer = 3493;

		// Token: 0x04004154 RID: 16724
		public const short LeadAxe = 3494;

		// Token: 0x04004155 RID: 16725
		public const short LeadShortsword = 3495;

		// Token: 0x04004156 RID: 16726
		public const short LeadBroadsword = 3496;

		// Token: 0x04004157 RID: 16727
		public const short LeadPickaxe = 3497;

		// Token: 0x04004158 RID: 16728
		public const short TinBow = 3498;

		// Token: 0x04004159 RID: 16729
		public const short TinHammer = 3499;

		// Token: 0x0400415A RID: 16730
		public const short TinAxe = 3500;

		// Token: 0x0400415B RID: 16731
		public const short TinShortsword = 3501;

		// Token: 0x0400415C RID: 16732
		public const short TinBroadsword = 3502;

		// Token: 0x0400415D RID: 16733
		public const short TinPickaxe = 3503;

		// Token: 0x0400415E RID: 16734
		public const short CopperBow = 3504;

		// Token: 0x0400415F RID: 16735
		public const short CopperHammer = 3505;

		// Token: 0x04004160 RID: 16736
		public const short CopperAxe = 3506;

		// Token: 0x04004161 RID: 16737
		public const short CopperShortsword = 3507;

		// Token: 0x04004162 RID: 16738
		public const short CopperBroadsword = 3508;

		// Token: 0x04004163 RID: 16739
		public const short CopperPickaxe = 3509;

		// Token: 0x04004164 RID: 16740
		public const short SilverBow = 3510;

		// Token: 0x04004165 RID: 16741
		public const short SilverHammer = 3511;

		// Token: 0x04004166 RID: 16742
		public const short SilverAxe = 3512;

		// Token: 0x04004167 RID: 16743
		public const short SilverShortsword = 3513;

		// Token: 0x04004168 RID: 16744
		public const short SilverBroadsword = 3514;

		// Token: 0x04004169 RID: 16745
		public const short SilverPickaxe = 3515;

		// Token: 0x0400416A RID: 16746
		public const short GoldBow = 3516;

		// Token: 0x0400416B RID: 16747
		public const short GoldHammer = 3517;

		// Token: 0x0400416C RID: 16748
		public const short GoldAxe = 3518;

		// Token: 0x0400416D RID: 16749
		public const short GoldShortsword = 3519;

		// Token: 0x0400416E RID: 16750
		public const short GoldBroadsword = 3520;

		// Token: 0x0400416F RID: 16751
		public const short GoldPickaxe = 3521;

		// Token: 0x04004170 RID: 16752
		public const short LunarHamaxeSolar = 3522;

		// Token: 0x04004171 RID: 16753
		public const short LunarHamaxeVortex = 3523;

		// Token: 0x04004172 RID: 16754
		public const short LunarHamaxeNebula = 3524;

		// Token: 0x04004173 RID: 16755
		public const short LunarHamaxeStardust = 3525;

		// Token: 0x04004174 RID: 16756
		public const short SolarDye = 3526;

		// Token: 0x04004175 RID: 16757
		public const short NebulaDye = 3527;

		// Token: 0x04004176 RID: 16758
		public const short VortexDye = 3528;

		// Token: 0x04004177 RID: 16759
		public const short StardustDye = 3529;

		// Token: 0x04004178 RID: 16760
		public const short VoidDye = 3530;

		// Token: 0x04004179 RID: 16761
		public const short StardustDragonStaff = 3531;

		// Token: 0x0400417A RID: 16762
		public const short Bacon = 3532;

		// Token: 0x0400417B RID: 16763
		public const short ShiftingSandsDye = 3533;

		// Token: 0x0400417C RID: 16764
		public const short MirageDye = 3534;

		// Token: 0x0400417D RID: 16765
		public const short ShiftingPearlSandsDye = 3535;

		// Token: 0x0400417E RID: 16766
		public const short VortexMonolith = 3536;

		// Token: 0x0400417F RID: 16767
		public const short NebulaMonolith = 3537;

		// Token: 0x04004180 RID: 16768
		public const short StardustMonolith = 3538;

		// Token: 0x04004181 RID: 16769
		public const short SolarMonolith = 3539;

		// Token: 0x04004182 RID: 16770
		public const short Phantasm = 3540;

		// Token: 0x04004183 RID: 16771
		public const short LastPrism = 3541;

		// Token: 0x04004184 RID: 16772
		public const short NebulaBlaze = 3542;

		// Token: 0x04004185 RID: 16773
		public const short DayBreak = 3543;

		// Token: 0x04004186 RID: 16774
		public const short SuperHealingPotion = 3544;

		// Token: 0x04004187 RID: 16775
		public const short Detonator = 3545;

		// Token: 0x04004188 RID: 16776
		public const short FireworksLauncher = 3546;

		// Token: 0x04004189 RID: 16777
		public const short BouncyDynamite = 3547;

		// Token: 0x0400418A RID: 16778
		public const short PartyGirlGrenade = 3548;

		// Token: 0x0400418B RID: 16779
		public const short LunarCraftingStation = 3549;

		// Token: 0x0400418C RID: 16780
		public const short FlameAndSilverDye = 3550;

		// Token: 0x0400418D RID: 16781
		public const short GreenFlameAndSilverDye = 3551;

		// Token: 0x0400418E RID: 16782
		public const short BlueFlameAndSilverDye = 3552;

		// Token: 0x0400418F RID: 16783
		public const short ReflectiveCopperDye = 3553;

		// Token: 0x04004190 RID: 16784
		public const short ReflectiveObsidianDye = 3554;

		// Token: 0x04004191 RID: 16785
		public const short ReflectiveMetalDye = 3555;

		// Token: 0x04004192 RID: 16786
		public const short MidnightRainbowDye = 3556;

		// Token: 0x04004193 RID: 16787
		public const short BlackAndWhiteDye = 3557;

		// Token: 0x04004194 RID: 16788
		public const short BrightSilverDye = 3558;

		// Token: 0x04004195 RID: 16789
		public const short SilverAndBlackDye = 3559;

		// Token: 0x04004196 RID: 16790
		public const short RedAcidDye = 3560;

		// Token: 0x04004197 RID: 16791
		public const short GelDye = 3561;

		// Token: 0x04004198 RID: 16792
		public const short PinkGelDye = 3562;

		// Token: 0x04004199 RID: 16793
		public const short SquirrelRed = 3563;

		// Token: 0x0400419A RID: 16794
		public const short SquirrelGold = 3564;

		// Token: 0x0400419B RID: 16795
		public const short SquirrelOrangeCage = 3565;

		// Token: 0x0400419C RID: 16796
		public const short SquirrelGoldCage = 3566;

		// Token: 0x0400419D RID: 16797
		public const short MoonlordBullet = 3567;

		// Token: 0x0400419E RID: 16798
		public const short MoonlordArrow = 3568;

		// Token: 0x0400419F RID: 16799
		public const short MoonlordTurretStaff = 3569;

		// Token: 0x040041A0 RID: 16800
		public const short LunarFlareBook = 3570;

		// Token: 0x040041A1 RID: 16801
		public const short RainbowCrystalStaff = 3571;

		// Token: 0x040041A2 RID: 16802
		public const short LunarHook = 3572;

		// Token: 0x040041A3 RID: 16803
		public const short LunarBlockSolar = 3573;

		// Token: 0x040041A4 RID: 16804
		public const short LunarBlockVortex = 3574;

		// Token: 0x040041A5 RID: 16805
		public const short LunarBlockNebula = 3575;

		// Token: 0x040041A6 RID: 16806
		public const short LunarBlockStardust = 3576;

		// Token: 0x040041A7 RID: 16807
		public const short SuspiciousLookingTentacle = 3577;

		// Token: 0x040041A8 RID: 16808
		public const short Yoraiz0rShirt = 3578;

		// Token: 0x040041A9 RID: 16809
		public const short Yoraiz0rPants = 3579;

		// Token: 0x040041AA RID: 16810
		public const short Yoraiz0rWings = 3580;

		// Token: 0x040041AB RID: 16811
		public const short Yoraiz0rDarkness = 3581;

		// Token: 0x040041AC RID: 16812
		public const short JimsWings = 3582;

		// Token: 0x040041AD RID: 16813
		public const short Yoraiz0rHead = 3583;

		// Token: 0x040041AE RID: 16814
		public const short LivingLeafWall = 3584;

		// Token: 0x040041AF RID: 16815
		public const short SkiphsHelm = 3585;

		// Token: 0x040041B0 RID: 16816
		public const short SkiphsShirt = 3586;

		// Token: 0x040041B1 RID: 16817
		public const short SkiphsPants = 3587;

		// Token: 0x040041B2 RID: 16818
		public const short SkiphsWings = 3588;

		// Token: 0x040041B3 RID: 16819
		public const short LokisHelm = 3589;

		// Token: 0x040041B4 RID: 16820
		public const short LokisShirt = 3590;

		// Token: 0x040041B5 RID: 16821
		public const short LokisPants = 3591;

		// Token: 0x040041B6 RID: 16822
		public const short LokisWings = 3592;

		// Token: 0x040041B7 RID: 16823
		public const short SandSlimeBanner = 3593;

		// Token: 0x040041B8 RID: 16824
		public const short SeaSnailBanner = 3594;

		// Token: 0x040041B9 RID: 16825
		public const short MoonLordTrophy = 3595;

		// Token: 0x040041BA RID: 16826
		public const short MoonLordPainting = 3596;

		// Token: 0x040041BB RID: 16827
		public const short BurningHadesDye = 3597;

		// Token: 0x040041BC RID: 16828
		public const short GrimDye = 3598;

		// Token: 0x040041BD RID: 16829
		public const short LokisDye = 3599;

		// Token: 0x040041BE RID: 16830
		public const short ShadowflameHadesDye = 3600;

		// Token: 0x040041BF RID: 16831
		public const short CelestialSigil = 3601;

		// Token: 0x040041C0 RID: 16832
		public const short LogicGateLamp_Off = 3602;

		// Token: 0x040041C1 RID: 16833
		public const short LogicGate_AND = 3603;

		// Token: 0x040041C2 RID: 16834
		public const short LogicGate_OR = 3604;

		// Token: 0x040041C3 RID: 16835
		public const short LogicGate_NAND = 3605;

		// Token: 0x040041C4 RID: 16836
		public const short LogicGate_NOR = 3606;

		// Token: 0x040041C5 RID: 16837
		public const short LogicGate_XOR = 3607;

		// Token: 0x040041C6 RID: 16838
		public const short LogicGate_NXOR = 3608;

		// Token: 0x040041C7 RID: 16839
		public const short ConveyorBeltLeft = 3609;

		// Token: 0x040041C8 RID: 16840
		public const short ConveyorBeltRight = 3610;

		// Token: 0x040041C9 RID: 16841
		public const short WireKite = 3611;

		// Token: 0x040041CA RID: 16842
		public const short YellowWrench = 3612;

		// Token: 0x040041CB RID: 16843
		public const short LogicSensor_Sun = 3613;

		// Token: 0x040041CC RID: 16844
		public const short LogicSensor_Moon = 3614;

		// Token: 0x040041CD RID: 16845
		public const short LogicSensor_Above = 3615;

		// Token: 0x040041CE RID: 16846
		public const short WirePipe = 3616;

		// Token: 0x040041CF RID: 16847
		public const short AnnouncementBox = 3617;

		// Token: 0x040041D0 RID: 16848
		public const short LogicGateLamp_On = 3618;

		// Token: 0x040041D1 RID: 16849
		public const short MechanicalLens = 3619;

		// Token: 0x040041D2 RID: 16850
		public const short ActuationRod = 3620;

		// Token: 0x040041D3 RID: 16851
		public const short TeamBlockRed = 3621;

		// Token: 0x040041D4 RID: 16852
		public const short TeamBlockRedPlatform = 3622;

		// Token: 0x040041D5 RID: 16853
		public const short StaticHook = 3623;

		// Token: 0x040041D6 RID: 16854
		public const short ActuationAccessory = 3624;

		// Token: 0x040041D7 RID: 16855
		public const short MulticolorWrench = 3625;

		// Token: 0x040041D8 RID: 16856
		public const short WeightedPressurePlatePink = 3626;

		// Token: 0x040041D9 RID: 16857
		public const short EngineeringHelmet = 3627;

		// Token: 0x040041DA RID: 16858
		public const short CompanionCube = 3628;

		// Token: 0x040041DB RID: 16859
		public const short WireBulb = 3629;

		// Token: 0x040041DC RID: 16860
		public const short WeightedPressurePlateOrange = 3630;

		// Token: 0x040041DD RID: 16861
		public const short WeightedPressurePlatePurple = 3631;

		// Token: 0x040041DE RID: 16862
		public const short WeightedPressurePlateCyan = 3632;

		// Token: 0x040041DF RID: 16863
		public const short TeamBlockGreen = 3633;

		// Token: 0x040041E0 RID: 16864
		public const short TeamBlockBlue = 3634;

		// Token: 0x040041E1 RID: 16865
		public const short TeamBlockYellow = 3635;

		// Token: 0x040041E2 RID: 16866
		public const short TeamBlockPink = 3636;

		// Token: 0x040041E3 RID: 16867
		public const short TeamBlockWhite = 3637;

		// Token: 0x040041E4 RID: 16868
		public const short TeamBlockGreenPlatform = 3638;

		// Token: 0x040041E5 RID: 16869
		public const short TeamBlockBluePlatform = 3639;

		// Token: 0x040041E6 RID: 16870
		public const short TeamBlockYellowPlatform = 3640;

		// Token: 0x040041E7 RID: 16871
		public const short TeamBlockPinkPlatform = 3641;

		// Token: 0x040041E8 RID: 16872
		public const short TeamBlockWhitePlatform = 3642;

		// Token: 0x040041E9 RID: 16873
		public const short LargeAmber = 3643;

		// Token: 0x040041EA RID: 16874
		public const short GemLockRuby = 3644;

		// Token: 0x040041EB RID: 16875
		public const short GemLockSapphire = 3645;

		// Token: 0x040041EC RID: 16876
		public const short GemLockEmerald = 3646;

		// Token: 0x040041ED RID: 16877
		public const short GemLockTopaz = 3647;

		// Token: 0x040041EE RID: 16878
		public const short GemLockAmethyst = 3648;

		// Token: 0x040041EF RID: 16879
		public const short GemLockDiamond = 3649;

		// Token: 0x040041F0 RID: 16880
		public const short GemLockAmber = 3650;

		// Token: 0x040041F1 RID: 16881
		public const short SquirrelStatue = 3651;

		// Token: 0x040041F2 RID: 16882
		public const short ButterflyStatue = 3652;

		// Token: 0x040041F3 RID: 16883
		public const short WormStatue = 3653;

		// Token: 0x040041F4 RID: 16884
		public const short FireflyStatue = 3654;

		// Token: 0x040041F5 RID: 16885
		public const short ScorpionStatue = 3655;

		// Token: 0x040041F6 RID: 16886
		public const short SnailStatue = 3656;

		// Token: 0x040041F7 RID: 16887
		public const short GrasshopperStatue = 3657;

		// Token: 0x040041F8 RID: 16888
		public const short MouseStatue = 3658;

		// Token: 0x040041F9 RID: 16889
		public const short DuckStatue = 3659;

		// Token: 0x040041FA RID: 16890
		public const short PenguinStatue = 3660;

		// Token: 0x040041FB RID: 16891
		public const short FrogStatue = 3661;

		// Token: 0x040041FC RID: 16892
		public const short BuggyStatue = 3662;

		// Token: 0x040041FD RID: 16893
		public const short LogicGateLamp_Faulty = 3663;

		// Token: 0x040041FE RID: 16894
		public const short PortalGunStation = 3664;

		// Token: 0x040041FF RID: 16895
		public const short Fake_Chest = 3665;

		// Token: 0x04004200 RID: 16896
		public const short Fake_GoldChest = 3666;

		// Token: 0x04004201 RID: 16897
		public const short Fake_ShadowChest = 3667;

		// Token: 0x04004202 RID: 16898
		public const short Fake_EbonwoodChest = 3668;

		// Token: 0x04004203 RID: 16899
		public const short Fake_RichMahoganyChest = 3669;

		// Token: 0x04004204 RID: 16900
		public const short Fake_PearlwoodChest = 3670;

		// Token: 0x04004205 RID: 16901
		public const short Fake_IvyChest = 3671;

		// Token: 0x04004206 RID: 16902
		public const short Fake_IceChest = 3672;

		// Token: 0x04004207 RID: 16903
		public const short Fake_LivingWoodChest = 3673;

		// Token: 0x04004208 RID: 16904
		public const short Fake_SkywareChest = 3674;

		// Token: 0x04004209 RID: 16905
		public const short Fake_ShadewoodChest = 3675;

		// Token: 0x0400420A RID: 16906
		public const short Fake_WebCoveredChest = 3676;

		// Token: 0x0400420B RID: 16907
		public const short Fake_LihzahrdChest = 3677;

		// Token: 0x0400420C RID: 16908
		public const short Fake_WaterChest = 3678;

		// Token: 0x0400420D RID: 16909
		public const short Fake_JungleChest = 3679;

		// Token: 0x0400420E RID: 16910
		public const short Fake_CorruptionChest = 3680;

		// Token: 0x0400420F RID: 16911
		public const short Fake_CrimsonChest = 3681;

		// Token: 0x04004210 RID: 16912
		public const short Fake_HallowedChest = 3682;

		// Token: 0x04004211 RID: 16913
		public const short Fake_FrozenChest = 3683;

		// Token: 0x04004212 RID: 16914
		public const short Fake_DynastyChest = 3684;

		// Token: 0x04004213 RID: 16915
		public const short Fake_HoneyChest = 3685;

		// Token: 0x04004214 RID: 16916
		public const short Fake_SteampunkChest = 3686;

		// Token: 0x04004215 RID: 16917
		public const short Fake_PalmWoodChest = 3687;

		// Token: 0x04004216 RID: 16918
		public const short Fake_MushroomChest = 3688;

		// Token: 0x04004217 RID: 16919
		public const short Fake_BorealWoodChest = 3689;

		// Token: 0x04004218 RID: 16920
		public const short Fake_SlimeChest = 3690;

		// Token: 0x04004219 RID: 16921
		public const short Fake_GreenDungeonChest = 3691;

		// Token: 0x0400421A RID: 16922
		public const short Fake_PinkDungeonChest = 3692;

		// Token: 0x0400421B RID: 16923
		public const short Fake_BlueDungeonChest = 3693;

		// Token: 0x0400421C RID: 16924
		public const short Fake_BoneChest = 3694;

		// Token: 0x0400421D RID: 16925
		public const short Fake_CactusChest = 3695;

		// Token: 0x0400421E RID: 16926
		public const short Fake_FleshChest = 3696;

		// Token: 0x0400421F RID: 16927
		public const short Fake_ObsidianChest = 3697;

		// Token: 0x04004220 RID: 16928
		public const short Fake_PumpkinChest = 3698;

		// Token: 0x04004221 RID: 16929
		public const short Fake_SpookyChest = 3699;

		// Token: 0x04004222 RID: 16930
		public const short Fake_GlassChest = 3700;

		// Token: 0x04004223 RID: 16931
		public const short Fake_MartianChest = 3701;

		// Token: 0x04004224 RID: 16932
		public const short Fake_MeteoriteChest = 3702;

		// Token: 0x04004225 RID: 16933
		public const short Fake_GraniteChest = 3703;

		// Token: 0x04004226 RID: 16934
		public const short Fake_MarbleChest = 3704;

		// Token: 0x04004227 RID: 16935
		public const short Fake_newchest1 = 3705;

		// Token: 0x04004228 RID: 16936
		public const short Fake_newchest2 = 3706;

		// Token: 0x04004229 RID: 16937
		public const short ProjectilePressurePad = 3707;

		// Token: 0x0400422A RID: 16938
		public const short WallCreeperStatue = 3708;

		// Token: 0x0400422B RID: 16939
		public const short UnicornStatue = 3709;

		// Token: 0x0400422C RID: 16940
		public const short DripplerStatue = 3710;

		// Token: 0x0400422D RID: 16941
		public const short WraithStatue = 3711;

		// Token: 0x0400422E RID: 16942
		public const short BoneSkeletonStatue = 3712;

		// Token: 0x0400422F RID: 16943
		public const short UndeadVikingStatue = 3713;

		// Token: 0x04004230 RID: 16944
		public const short MedusaStatue = 3714;

		// Token: 0x04004231 RID: 16945
		public const short HarpyStatue = 3715;

		// Token: 0x04004232 RID: 16946
		public const short PigronStatue = 3716;

		// Token: 0x04004233 RID: 16947
		public const short HopliteStatue = 3717;

		// Token: 0x04004234 RID: 16948
		public const short GraniteGolemStatue = 3718;

		// Token: 0x04004235 RID: 16949
		public const short ZombieArmStatue = 3719;

		// Token: 0x04004236 RID: 16950
		public const short BloodZombieStatue = 3720;

		// Token: 0x04004237 RID: 16951
		public const short AnglerTackleBag = 3721;

		// Token: 0x04004238 RID: 16952
		public const short GeyserTrap = 3722;

		// Token: 0x04004239 RID: 16953
		public const short UltraBrightCampfire = 3723;

		// Token: 0x0400423A RID: 16954
		public const short BoneCampfire = 3724;

		// Token: 0x0400423B RID: 16955
		public const short PixelBox = 3725;

		// Token: 0x0400423C RID: 16956
		public const short LogicSensor_Water = 3726;

		// Token: 0x0400423D RID: 16957
		public const short LogicSensor_Lava = 3727;

		// Token: 0x0400423E RID: 16958
		public const short LogicSensor_Honey = 3728;

		// Token: 0x0400423F RID: 16959
		public const short LogicSensor_Liquid = 3729;

		// Token: 0x04004240 RID: 16960
		public const short PartyBundleOfBalloonsAccessory = 3730;

		// Token: 0x04004241 RID: 16961
		public const short PartyBalloonAnimal = 3731;

		// Token: 0x04004242 RID: 16962
		public const short PartyHat = 3732;

		// Token: 0x04004243 RID: 16963
		public const short FlowerBoyHat = 3733;

		// Token: 0x04004244 RID: 16964
		public const short FlowerBoyShirt = 3734;

		// Token: 0x04004245 RID: 16965
		public const short FlowerBoyPants = 3735;

		// Token: 0x04004246 RID: 16966
		public const short SillyBalloonPink = 3736;

		// Token: 0x04004247 RID: 16967
		public const short SillyBalloonPurple = 3737;

		// Token: 0x04004248 RID: 16968
		public const short SillyBalloonGreen = 3738;

		// Token: 0x04004249 RID: 16969
		public const short SillyStreamerBlue = 3739;

		// Token: 0x0400424A RID: 16970
		public const short SillyStreamerGreen = 3740;

		// Token: 0x0400424B RID: 16971
		public const short SillyStreamerPink = 3741;

		// Token: 0x0400424C RID: 16972
		public const short SillyBalloonMachine = 3742;

		// Token: 0x0400424D RID: 16973
		public const short SillyBalloonTiedPink = 3743;

		// Token: 0x0400424E RID: 16974
		public const short SillyBalloonTiedPurple = 3744;

		// Token: 0x0400424F RID: 16975
		public const short SillyBalloonTiedGreen = 3745;

		// Token: 0x04004250 RID: 16976
		public const short Pigronata = 3746;

		// Token: 0x04004251 RID: 16977
		public const short PartyMonolith = 3747;

		// Token: 0x04004252 RID: 16978
		public const short PartyBundleOfBalloonTile = 3748;

		// Token: 0x04004253 RID: 16979
		public const short PartyPresent = 3749;

		// Token: 0x04004254 RID: 16980
		public const short SliceOfCake = 3750;

		// Token: 0x04004255 RID: 16981
		public const short CogWall = 3751;

		// Token: 0x04004256 RID: 16982
		public const short SandFallWall = 3752;

		// Token: 0x04004257 RID: 16983
		public const short SnowFallWall = 3753;

		// Token: 0x04004258 RID: 16984
		public const short SandFallBlock = 3754;

		// Token: 0x04004259 RID: 16985
		public const short SnowFallBlock = 3755;

		// Token: 0x0400425A RID: 16986
		public const short SnowCloudBlock = 3756;

		// Token: 0x0400425B RID: 16987
		public const short PedguinHat = 3757;

		// Token: 0x0400425C RID: 16988
		public const short PedguinShirt = 3758;

		// Token: 0x0400425D RID: 16989
		public const short PedguinPants = 3759;

		// Token: 0x0400425E RID: 16990
		public const short SillyBalloonPinkWall = 3760;

		// Token: 0x0400425F RID: 16991
		public const short SillyBalloonPurpleWall = 3761;

		// Token: 0x04004260 RID: 16992
		public const short SillyBalloonGreenWall = 3762;

		// Token: 0x04004261 RID: 16993
		public const short AviatorSunglasses = 3763;

		// Token: 0x04004262 RID: 16994
		public const short BluePhasesaber = 3764;

		// Token: 0x04004263 RID: 16995
		public const short RedPhasesaber = 3765;

		// Token: 0x04004264 RID: 16996
		public const short GreenPhasesaber = 3766;

		// Token: 0x04004265 RID: 16997
		public const short PurplePhasesaber = 3767;

		// Token: 0x04004266 RID: 16998
		public const short WhitePhasesaber = 3768;

		// Token: 0x04004267 RID: 16999
		public const short YellowPhasesaber = 3769;

		// Token: 0x04004268 RID: 17000
		public const short DjinnsCurse = 3770;

		// Token: 0x04004269 RID: 17001
		public const short AncientHorn = 3771;

		// Token: 0x0400426A RID: 17002
		public const short AntlionClaw = 3772;

		// Token: 0x0400426B RID: 17003
		public const short AncientArmorHat = 3773;

		// Token: 0x0400426C RID: 17004
		public const short AncientArmorShirt = 3774;

		// Token: 0x0400426D RID: 17005
		public const short AncientArmorPants = 3775;

		// Token: 0x0400426E RID: 17006
		public const short AncientBattleArmorHat = 3776;

		// Token: 0x0400426F RID: 17007
		public const short AncientBattleArmorShirt = 3777;

		// Token: 0x04004270 RID: 17008
		public const short AncientBattleArmorPants = 3778;

		// Token: 0x04004271 RID: 17009
		public const short SpiritFlame = 3779;

		// Token: 0x04004272 RID: 17010
		public const short SandElementalBanner = 3780;

		// Token: 0x04004273 RID: 17011
		public const short PocketMirror = 3781;

		// Token: 0x04004274 RID: 17012
		public const short MagicSandDropper = 3782;

		// Token: 0x04004275 RID: 17013
		public const short AncientBattleArmorMaterial = 3783;

		// Token: 0x04004276 RID: 17014
		public const short LamiaPants = 3784;

		// Token: 0x04004277 RID: 17015
		public const short LamiaShirt = 3785;

		// Token: 0x04004278 RID: 17016
		public const short LamiaHat = 3786;

		// Token: 0x04004279 RID: 17017
		public const short SkyFracture = 3787;

		// Token: 0x0400427A RID: 17018
		public const short OnyxBlaster = 3788;

		// Token: 0x0400427B RID: 17019
		public const short SandsharkBanner = 3789;

		// Token: 0x0400427C RID: 17020
		public const short SandsharkCorruptBanner = 3790;

		// Token: 0x0400427D RID: 17021
		public const short SandsharkCrimsonBanner = 3791;

		// Token: 0x0400427E RID: 17022
		public const short SandsharkHallowedBanner = 3792;

		// Token: 0x0400427F RID: 17023
		public const short TumbleweedBanner = 3793;

		// Token: 0x04004280 RID: 17024
		public const short AncientCloth = 3794;

		// Token: 0x04004281 RID: 17025
		public const short DjinnLamp = 3795;

		// Token: 0x04004282 RID: 17026
		public const short MusicBoxSandstorm = 3796;

		// Token: 0x04004283 RID: 17027
		public const short ApprenticeHat = 3797;

		// Token: 0x04004284 RID: 17028
		public const short ApprenticeRobe = 3798;

		// Token: 0x04004285 RID: 17029
		public const short ApprenticeTrousers = 3799;

		// Token: 0x04004286 RID: 17030
		public const short SquireGreatHelm = 3800;

		// Token: 0x04004287 RID: 17031
		public const short SquirePlating = 3801;

		// Token: 0x04004288 RID: 17032
		public const short SquireGreaves = 3802;

		// Token: 0x04004289 RID: 17033
		public const short HuntressWig = 3803;

		// Token: 0x0400428A RID: 17034
		public const short HuntressJerkin = 3804;

		// Token: 0x0400428B RID: 17035
		public const short HuntressPants = 3805;

		// Token: 0x0400428C RID: 17036
		public const short MonkBrows = 3806;

		// Token: 0x0400428D RID: 17037
		public const short MonkShirt = 3807;

		// Token: 0x0400428E RID: 17038
		public const short MonkPants = 3808;

		// Token: 0x0400428F RID: 17039
		public const short ApprenticeScarf = 3809;

		// Token: 0x04004290 RID: 17040
		public const short SquireShield = 3810;

		// Token: 0x04004291 RID: 17041
		public const short HuntressBuckler = 3811;

		// Token: 0x04004292 RID: 17042
		public const short MonkBelt = 3812;

		// Token: 0x04004293 RID: 17043
		public const short DefendersForge = 3813;

		// Token: 0x04004294 RID: 17044
		public const short WarTable = 3814;

		// Token: 0x04004295 RID: 17045
		public const short WarTableBanner = 3815;

		// Token: 0x04004296 RID: 17046
		public const short DD2ElderCrystalStand = 3816;

		// Token: 0x04004297 RID: 17047
		public const short DefenderMedal = 3817;

		// Token: 0x04004298 RID: 17048
		public const short DD2FlameburstTowerT1Popper = 3818;

		// Token: 0x04004299 RID: 17049
		public const short DD2FlameburstTowerT2Popper = 3819;

		// Token: 0x0400429A RID: 17050
		public const short DD2FlameburstTowerT3Popper = 3820;

		// Token: 0x0400429B RID: 17051
		public const short AleThrowingGlove = 3821;

		// Token: 0x0400429C RID: 17052
		public const short DD2EnergyCrystal = 3822;

		// Token: 0x0400429D RID: 17053
		public const short DD2SquireDemonSword = 3823;

		// Token: 0x0400429E RID: 17054
		public const short DD2BallistraTowerT1Popper = 3824;

		// Token: 0x0400429F RID: 17055
		public const short DD2BallistraTowerT2Popper = 3825;

		// Token: 0x040042A0 RID: 17056
		public const short DD2BallistraTowerT3Popper = 3826;

		// Token: 0x040042A1 RID: 17057
		public const short DD2SquireBetsySword = 3827;

		// Token: 0x040042A2 RID: 17058
		public const short DD2ElderCrystal = 3828;

		// Token: 0x040042A3 RID: 17059
		public const short DD2LightningAuraT1Popper = 3829;

		// Token: 0x040042A4 RID: 17060
		public const short DD2LightningAuraT2Popper = 3830;

		// Token: 0x040042A5 RID: 17061
		public const short DD2LightningAuraT3Popper = 3831;

		// Token: 0x040042A6 RID: 17062
		public const short DD2ExplosiveTrapT1Popper = 3832;

		// Token: 0x040042A7 RID: 17063
		public const short DD2ExplosiveTrapT2Popper = 3833;

		// Token: 0x040042A8 RID: 17064
		public const short DD2ExplosiveTrapT3Popper = 3834;

		// Token: 0x040042A9 RID: 17065
		public const short MonkStaffT1 = 3835;

		// Token: 0x040042AA RID: 17066
		public const short MonkStaffT2 = 3836;

		// Token: 0x040042AB RID: 17067
		public const short DD2GoblinBomberBanner = 3837;

		// Token: 0x040042AC RID: 17068
		public const short DD2GoblinBanner = 3838;

		// Token: 0x040042AD RID: 17069
		public const short DD2SkeletonBanner = 3839;

		// Token: 0x040042AE RID: 17070
		public const short DD2DrakinBanner = 3840;

		// Token: 0x040042AF RID: 17071
		public const short DD2KoboldFlyerBanner = 3841;

		// Token: 0x040042B0 RID: 17072
		public const short DD2KoboldBanner = 3842;

		// Token: 0x040042B1 RID: 17073
		public const short DD2WitherBeastBanner = 3843;

		// Token: 0x040042B2 RID: 17074
		public const short DD2WyvernBanner = 3844;

		// Token: 0x040042B3 RID: 17075
		public const short DD2JavelinThrowerBanner = 3845;

		// Token: 0x040042B4 RID: 17076
		public const short DD2LightningBugBanner = 3846;

		// Token: 0x040042B5 RID: 17077
		public const short OgreMask = 3847;

		// Token: 0x040042B6 RID: 17078
		public const short GoblinMask = 3848;

		// Token: 0x040042B7 RID: 17079
		public const short GoblinBomberCap = 3849;

		// Token: 0x040042B8 RID: 17080
		public const short EtherianJavelin = 3850;

		// Token: 0x040042B9 RID: 17081
		public const short KoboldDynamiteBackpack = 3851;

		// Token: 0x040042BA RID: 17082
		public const short BookStaff = 3852;

		// Token: 0x040042BB RID: 17083
		public const short BoringBow = 3853;

		// Token: 0x040042BC RID: 17084
		public const short DD2PhoenixBow = 3854;

		// Token: 0x040042BD RID: 17085
		public const short DD2PetGato = 3855;

		// Token: 0x040042BE RID: 17086
		public const short DD2PetGhost = 3856;

		// Token: 0x040042BF RID: 17087
		public const short DD2PetDragon = 3857;

		// Token: 0x040042C0 RID: 17088
		public const short MonkStaffT3 = 3858;

		// Token: 0x040042C1 RID: 17089
		public const short DD2BetsyBow = 3859;

		// Token: 0x040042C2 RID: 17090
		public const short BossBagBetsy = 3860;

		// Token: 0x040042C3 RID: 17091
		public const short BossBagOgre = 3861;

		// Token: 0x040042C4 RID: 17092
		public const short BossBagDarkMage = 3862;

		// Token: 0x040042C5 RID: 17093
		public const short BossMaskBetsy = 3863;

		// Token: 0x040042C6 RID: 17094
		public const short BossMaskDarkMage = 3864;

		// Token: 0x040042C7 RID: 17095
		public const short BossMaskOgre = 3865;

		// Token: 0x040042C8 RID: 17096
		public const short BossTrophyBetsy = 3866;

		// Token: 0x040042C9 RID: 17097
		public const short BossTrophyDarkmage = 3867;

		// Token: 0x040042CA RID: 17098
		public const short BossTrophyOgre = 3868;

		// Token: 0x040042CB RID: 17099
		public const short MusicBoxDD2 = 3869;

		// Token: 0x040042CC RID: 17100
		public const short ApprenticeStaffT3 = 3870;

		// Token: 0x040042CD RID: 17101
		public const short SquireAltHead = 3871;

		// Token: 0x040042CE RID: 17102
		public const short SquireAltShirt = 3872;

		// Token: 0x040042CF RID: 17103
		public const short SquireAltPants = 3873;

		// Token: 0x040042D0 RID: 17104
		public const short ApprenticeAltHead = 3874;

		// Token: 0x040042D1 RID: 17105
		public const short ApprenticeAltShirt = 3875;

		// Token: 0x040042D2 RID: 17106
		public const short ApprenticeAltPants = 3876;

		// Token: 0x040042D3 RID: 17107
		public const short HuntressAltHead = 3877;

		// Token: 0x040042D4 RID: 17108
		public const short HuntressAltShirt = 3878;

		// Token: 0x040042D5 RID: 17109
		public const short HuntressAltPants = 3879;

		// Token: 0x040042D6 RID: 17110
		public const short MonkAltHead = 3880;

		// Token: 0x040042D7 RID: 17111
		public const short MonkAltShirt = 3881;

		// Token: 0x040042D8 RID: 17112
		public const short MonkAltPants = 3882;

		// Token: 0x040042D9 RID: 17113
		public const short BetsyWings = 3883;

		// Token: 0x040042DA RID: 17114
		public const short CrystalChest = 3884;

		// Token: 0x040042DB RID: 17115
		public const short GoldenChest = 3885;

		// Token: 0x040042DC RID: 17116
		public const short Fake_CrystalChest = 3886;

		// Token: 0x040042DD RID: 17117
		public const short Fake_GoldenChest = 3887;

		// Token: 0x040042DE RID: 17118
		public const short CrystalDoor = 3888;

		// Token: 0x040042DF RID: 17119
		public const short CrystalChair = 3889;

		// Token: 0x040042E0 RID: 17120
		public const short CrystalCandle = 3890;

		// Token: 0x040042E1 RID: 17121
		public const short CrystalLantern = 3891;

		// Token: 0x040042E2 RID: 17122
		public const short CrystalLamp = 3892;

		// Token: 0x040042E3 RID: 17123
		public const short CrystalCandelabra = 3893;

		// Token: 0x040042E4 RID: 17124
		public const short CrystalChandelier = 3894;

		// Token: 0x040042E5 RID: 17125
		public const short CrystalBathtub = 3895;

		// Token: 0x040042E6 RID: 17126
		public const short CrystalSink = 3896;

		// Token: 0x040042E7 RID: 17127
		public const short CrystalBed = 3897;

		// Token: 0x040042E8 RID: 17128
		public const short CrystalClock = 3898;

		// Token: 0x040042E9 RID: 17129
		public const short SkywareClock2 = 3899;

		// Token: 0x040042EA RID: 17130
		public const short DungeonClockBlue = 3900;

		// Token: 0x040042EB RID: 17131
		public const short DungeonClockGreen = 3901;

		// Token: 0x040042EC RID: 17132
		public const short DungeonClockPink = 3902;

		// Token: 0x040042ED RID: 17133
		public const short CrystalPlatform = 3903;

		// Token: 0x040042EE RID: 17134
		public const short GoldenPlatform = 3904;

		// Token: 0x040042EF RID: 17135
		public const short DynastyPlatform = 3905;

		// Token: 0x040042F0 RID: 17136
		public const short LihzahrdPlatform = 3906;

		// Token: 0x040042F1 RID: 17137
		public const short FleshPlatform = 3907;

		// Token: 0x040042F2 RID: 17138
		public const short FrozenPlatform = 3908;

		// Token: 0x040042F3 RID: 17139
		public const short CrystalWorkbench = 3909;

		// Token: 0x040042F4 RID: 17140
		public const short GoldenWorkbench = 3910;

		// Token: 0x040042F5 RID: 17141
		public const short CrystalDresser = 3911;

		// Token: 0x040042F6 RID: 17142
		public const short DynastyDresser = 3912;

		// Token: 0x040042F7 RID: 17143
		public const short FrozenDresser = 3913;

		// Token: 0x040042F8 RID: 17144
		public const short LivingWoodDresser = 3914;

		// Token: 0x040042F9 RID: 17145
		public const short CrystalPiano = 3915;

		// Token: 0x040042FA RID: 17146
		public const short DynastyPiano = 3916;

		// Token: 0x040042FB RID: 17147
		public const short CrystalBookCase = 3917;

		// Token: 0x040042FC RID: 17148
		public const short CrystalSofaHowDoesThatEvenWork = 3918;

		// Token: 0x040042FD RID: 17149
		public const short DynastySofa = 3919;

		// Token: 0x040042FE RID: 17150
		public const short CrystalTable = 3920;

		// Token: 0x040042FF RID: 17151
		public const short ArkhalisHat = 3921;

		// Token: 0x04004300 RID: 17152
		public const short ArkhalisShirt = 3922;

		// Token: 0x04004301 RID: 17153
		public const short ArkhalisPants = 3923;

		// Token: 0x04004302 RID: 17154
		public const short ArkhalisWings = 3924;

		// Token: 0x04004303 RID: 17155
		public const short LeinforsHat = 3925;

		// Token: 0x04004304 RID: 17156
		public const short LeinforsShirt = 3926;

		// Token: 0x04004305 RID: 17157
		public const short LeinforsPants = 3927;

		// Token: 0x04004306 RID: 17158
		public const short LeinforsWings = 3928;

		// Token: 0x04004307 RID: 17159
		public const short LeinforsAccessory = 3929;

		// Token: 0x04004308 RID: 17160
		public const short Celeb2 = 3930;

		// Token: 0x04004309 RID: 17161
		public const short SpiderBathtub = 3931;

		// Token: 0x0400430A RID: 17162
		public const short SpiderBed = 3932;

		// Token: 0x0400430B RID: 17163
		public const short SpiderBookcase = 3933;

		// Token: 0x0400430C RID: 17164
		public const short SpiderDresser = 3934;

		// Token: 0x0400430D RID: 17165
		public const short SpiderCandelabra = 3935;

		// Token: 0x0400430E RID: 17166
		public const short SpiderCandle = 3936;

		// Token: 0x0400430F RID: 17167
		public const short SpiderChair = 3937;

		// Token: 0x04004310 RID: 17168
		public const short SpiderChandelier = 3938;

		// Token: 0x04004311 RID: 17169
		public const short SpiderChest = 3939;

		// Token: 0x04004312 RID: 17170
		public const short SpiderClock = 3940;

		// Token: 0x04004313 RID: 17171
		public const short SpiderDoor = 3941;

		// Token: 0x04004314 RID: 17172
		public const short SpiderLamp = 3942;

		// Token: 0x04004315 RID: 17173
		public const short SpiderLantern = 3943;

		// Token: 0x04004316 RID: 17174
		public const short SpiderPiano = 3944;

		// Token: 0x04004317 RID: 17175
		public const short SpiderPlatform = 3945;

		// Token: 0x04004318 RID: 17176
		public const short SpiderSinkSpiderSinkDoesWhateverASpiderSinkDoes = 3946;

		// Token: 0x04004319 RID: 17177
		public const short SpiderSofa = 3947;

		// Token: 0x0400431A RID: 17178
		public const short SpiderTable = 3948;

		// Token: 0x0400431B RID: 17179
		public const short SpiderWorkbench = 3949;

		// Token: 0x0400431C RID: 17180
		public const short Fake_SpiderChest = 3950;

		// Token: 0x0400431D RID: 17181
		public const short IronBrick = 3951;

		// Token: 0x0400431E RID: 17182
		public const short IronBrickWall = 3952;

		// Token: 0x0400431F RID: 17183
		public const short LeadBrick = 3953;

		// Token: 0x04004320 RID: 17184
		public const short LeadBrickWall = 3954;

		// Token: 0x04004321 RID: 17185
		public const short LesionBlock = 3955;

		// Token: 0x04004322 RID: 17186
		public const short LesionBlockWall = 3956;

		// Token: 0x04004323 RID: 17187
		public const short LesionPlatform = 3957;

		// Token: 0x04004324 RID: 17188
		public const short LesionBathtub = 3958;

		// Token: 0x04004325 RID: 17189
		public const short LesionBed = 3959;

		// Token: 0x04004326 RID: 17190
		public const short LesionBookcase = 3960;

		// Token: 0x04004327 RID: 17191
		public const short LesionCandelabra = 3961;

		// Token: 0x04004328 RID: 17192
		public const short LesionCandle = 3962;

		// Token: 0x04004329 RID: 17193
		public const short LesionChair = 3963;

		// Token: 0x0400432A RID: 17194
		public const short LesionChandelier = 3964;

		// Token: 0x0400432B RID: 17195
		public const short LesionChest = 3965;

		// Token: 0x0400432C RID: 17196
		public const short LesionClock = 3966;

		// Token: 0x0400432D RID: 17197
		public const short LesionDoor = 3967;

		// Token: 0x0400432E RID: 17198
		public const short LesionDresser = 3968;

		// Token: 0x0400432F RID: 17199
		public const short LesionLamp = 3969;

		// Token: 0x04004330 RID: 17200
		public const short LesionLantern = 3970;

		// Token: 0x04004331 RID: 17201
		public const short LesionPiano = 3971;

		// Token: 0x04004332 RID: 17202
		public const short LesionSink = 3972;

		// Token: 0x04004333 RID: 17203
		public const short LesionSofa = 3973;

		// Token: 0x04004334 RID: 17204
		public const short LesionTable = 3974;

		// Token: 0x04004335 RID: 17205
		public const short LesionWorkbench = 3975;

		// Token: 0x04004336 RID: 17206
		public const short Fake_LesionChest = 3976;

		// Token: 0x04004337 RID: 17207
		public const short HatRack = 3977;

		// Token: 0x04004338 RID: 17208
		public const short ColorOnlyDye = 3978;

		// Token: 0x04004339 RID: 17209
		public const short WoodenCrateHard = 3979;

		// Token: 0x0400433A RID: 17210
		public const short IronCrateHard = 3980;

		// Token: 0x0400433B RID: 17211
		public const short GoldenCrateHard = 3981;

		// Token: 0x0400433C RID: 17212
		public const short CorruptFishingCrateHard = 3982;

		// Token: 0x0400433D RID: 17213
		public const short CrimsonFishingCrateHard = 3983;

		// Token: 0x0400433E RID: 17214
		public const short DungeonFishingCrateHard = 3984;

		// Token: 0x0400433F RID: 17215
		public const short FloatingIslandFishingCrateHard = 3985;

		// Token: 0x04004340 RID: 17216
		public const short HallowedFishingCrateHard = 3986;

		// Token: 0x04004341 RID: 17217
		public const short JungleFishingCrateHard = 3987;

		// Token: 0x04004342 RID: 17218
		public const short DeadMansChest = 3988;

		// Token: 0x04004343 RID: 17219
		public const short GolfBall = 3989;

		// Token: 0x04004344 RID: 17220
		public const short AmphibianBoots = 3990;

		// Token: 0x04004345 RID: 17221
		public const short ArcaneFlower = 3991;

		// Token: 0x04004346 RID: 17222
		public const short BerserkerGlove = 3992;

		// Token: 0x04004347 RID: 17223
		public const short FairyBoots = 3993;

		// Token: 0x04004348 RID: 17224
		public const short FrogFlipper = 3994;

		// Token: 0x04004349 RID: 17225
		public const short FrogGear = 3995;

		// Token: 0x0400434A RID: 17226
		public const short FrogWebbing = 3996;

		// Token: 0x0400434B RID: 17227
		public const short FrozenShield = 3997;

		// Token: 0x0400434C RID: 17228
		public const short HeroShield = 3998;

		// Token: 0x0400434D RID: 17229
		public const short LavaSkull = 3999;

		// Token: 0x0400434E RID: 17230
		public const short MagnetFlower = 4000;

		// Token: 0x0400434F RID: 17231
		public const short ManaCloak = 4001;

		// Token: 0x04004350 RID: 17232
		public const short MoltenQuiver = 4002;

		// Token: 0x04004351 RID: 17233
		public const short MoltenSkullRose = 4003;

		// Token: 0x04004352 RID: 17234
		public const short ObsidianSkullRose = 4004;

		// Token: 0x04004353 RID: 17235
		public const short ReconScope = 4005;

		// Token: 0x04004354 RID: 17236
		public const short StalkersQuiver = 4006;

		// Token: 0x04004355 RID: 17237
		public const short StingerNecklace = 4007;

		// Token: 0x04004356 RID: 17238
		public const short UltrabrightHelmet = 4008;

		// Token: 0x04004357 RID: 17239
		public const short Apple = 4009;

		// Token: 0x04004358 RID: 17240
		public const short ApplePieSlice = 4010;

		// Token: 0x04004359 RID: 17241
		public const short ApplePie = 4011;

		// Token: 0x0400435A RID: 17242
		public const short BananaSplit = 4012;

		// Token: 0x0400435B RID: 17243
		public const short BBQRibs = 4013;

		// Token: 0x0400435C RID: 17244
		public const short BunnyStew = 4014;

		// Token: 0x0400435D RID: 17245
		public const short Burger = 4015;

		// Token: 0x0400435E RID: 17246
		public const short ChickenNugget = 4016;

		// Token: 0x0400435F RID: 17247
		public const short ChocolateChipCookie = 4017;

		// Token: 0x04004360 RID: 17248
		public const short CreamSoda = 4018;

		// Token: 0x04004361 RID: 17249
		public const short Escargot = 4019;

		// Token: 0x04004362 RID: 17250
		public const short FriedEgg = 4020;

		// Token: 0x04004363 RID: 17251
		public const short Fries = 4021;

		// Token: 0x04004364 RID: 17252
		public const short GoldenDelight = 4022;

		// Token: 0x04004365 RID: 17253
		public const short Grapes = 4023;

		// Token: 0x04004366 RID: 17254
		public const short GrilledSquirrel = 4024;

		// Token: 0x04004367 RID: 17255
		public const short Hotdog = 4025;

		// Token: 0x04004368 RID: 17256
		public const short IceCream = 4026;

		// Token: 0x04004369 RID: 17257
		public const short Milkshake = 4027;

		// Token: 0x0400436A RID: 17258
		public const short Nachos = 4028;

		// Token: 0x0400436B RID: 17259
		public const short Pizza = 4029;

		// Token: 0x0400436C RID: 17260
		public const short PotatoChips = 4030;

		// Token: 0x0400436D RID: 17261
		public const short RoastedBird = 4031;

		// Token: 0x0400436E RID: 17262
		public const short RoastedDuck = 4032;

		// Token: 0x0400436F RID: 17263
		public const short SauteedFrogLegs = 4033;

		// Token: 0x04004370 RID: 17264
		public const short SeafoodDinner = 4034;

		// Token: 0x04004371 RID: 17265
		public const short ShrimpPoBoy = 4035;

		// Token: 0x04004372 RID: 17266
		public const short Spaghetti = 4036;

		// Token: 0x04004373 RID: 17267
		public const short Steak = 4037;

		// Token: 0x04004374 RID: 17268
		public const short MoltenCharm = 4038;

		// Token: 0x04004375 RID: 17269
		public const short GolfClubIron = 4039;

		// Token: 0x04004376 RID: 17270
		public const short GolfCup = 4040;

		// Token: 0x04004377 RID: 17271
		public const short FlowerPacketBlue = 4041;

		// Token: 0x04004378 RID: 17272
		public const short FlowerPacketMagenta = 4042;

		// Token: 0x04004379 RID: 17273
		public const short FlowerPacketPink = 4043;

		// Token: 0x0400437A RID: 17274
		public const short FlowerPacketRed = 4044;

		// Token: 0x0400437B RID: 17275
		public const short FlowerPacketYellow = 4045;

		// Token: 0x0400437C RID: 17276
		public const short FlowerPacketViolet = 4046;

		// Token: 0x0400437D RID: 17277
		public const short FlowerPacketWhite = 4047;

		// Token: 0x0400437E RID: 17278
		public const short FlowerPacketTallGrass = 4048;

		// Token: 0x0400437F RID: 17279
		public const short LawnMower = 4049;

		// Token: 0x04004380 RID: 17280
		public const short CrimstoneBrick = 4050;

		// Token: 0x04004381 RID: 17281
		public const short SmoothSandstone = 4051;

		// Token: 0x04004382 RID: 17282
		public const short CrimstoneBrickWall = 4052;

		// Token: 0x04004383 RID: 17283
		public const short SmoothSandstoneWall = 4053;

		// Token: 0x04004384 RID: 17284
		public const short BloodMoonMonolith = 4054;

		// Token: 0x04004385 RID: 17285
		public const short SandBoots = 4055;

		// Token: 0x04004386 RID: 17286
		public const short AncientChisel = 4056;

		// Token: 0x04004387 RID: 17287
		public const short CarbonGuitar = 4057;

		// Token: 0x04004388 RID: 17288
		public const short SkeletonBow = 4058;

		// Token: 0x04004389 RID: 17289
		public const short FossilPickaxe = 4059;

		// Token: 0x0400438A RID: 17290
		public const short SuperStarCannon = 4060;

		// Token: 0x0400438B RID: 17291
		public const short ThunderSpear = 4061;

		// Token: 0x0400438C RID: 17292
		public const short ThunderStaff = 4062;

		// Token: 0x0400438D RID: 17293
		public const short DrumSet = 4063;

		// Token: 0x0400438E RID: 17294
		public const short PicnicTable = 4064;

		// Token: 0x0400438F RID: 17295
		public const short PicnicTableWithCloth = 4065;

		// Token: 0x04004390 RID: 17296
		public const short DesertMinecart = 4066;

		// Token: 0x04004391 RID: 17297
		public const short FishMinecart = 4067;

		// Token: 0x04004392 RID: 17298
		public const short FairyCritterPink = 4068;

		// Token: 0x04004393 RID: 17299
		public const short FairyCritterGreen = 4069;

		// Token: 0x04004394 RID: 17300
		public const short FairyCritterBlue = 4070;

		// Token: 0x04004395 RID: 17301
		public const short JunoniaShell = 4071;

		// Token: 0x04004396 RID: 17302
		public const short LightningWhelkShell = 4072;

		// Token: 0x04004397 RID: 17303
		public const short TulipShell = 4073;

		// Token: 0x04004398 RID: 17304
		public const short PinWheel = 4074;

		// Token: 0x04004399 RID: 17305
		public const short WeatherVane = 4075;

		// Token: 0x0400439A RID: 17306
		public const short VoidVault = 4076;

		// Token: 0x0400439B RID: 17307
		public const short MusicBoxOceanAlt = 4077;

		// Token: 0x0400439C RID: 17308
		public const short MusicBoxSlimeRain = 4078;

		// Token: 0x0400439D RID: 17309
		public const short MusicBoxSpaceAlt = 4079;

		// Token: 0x0400439E RID: 17310
		public const short MusicBoxTownDay = 4080;

		// Token: 0x0400439F RID: 17311
		public const short MusicBoxTownNight = 4081;

		// Token: 0x040043A0 RID: 17312
		public const short MusicBoxWindyDay = 4082;

		// Token: 0x040043A1 RID: 17313
		public const short GolfCupFlagWhite = 4083;

		// Token: 0x040043A2 RID: 17314
		public const short GolfCupFlagRed = 4084;

		// Token: 0x040043A3 RID: 17315
		public const short GolfCupFlagGreen = 4085;

		// Token: 0x040043A4 RID: 17316
		public const short GolfCupFlagBlue = 4086;

		// Token: 0x040043A5 RID: 17317
		public const short GolfCupFlagYellow = 4087;

		// Token: 0x040043A6 RID: 17318
		public const short GolfCupFlagPurple = 4088;

		// Token: 0x040043A7 RID: 17319
		public const short GolfTee = 4089;

		// Token: 0x040043A8 RID: 17320
		public const short ShellPileBlock = 4090;

		// Token: 0x040043A9 RID: 17321
		public const short AntiPortalBlock = 4091;

		// Token: 0x040043AA RID: 17322
		public const short GolfClubPutter = 4092;

		// Token: 0x040043AB RID: 17323
		public const short GolfClubWedge = 4093;

		// Token: 0x040043AC RID: 17324
		public const short GolfClubDriver = 4094;

		// Token: 0x040043AD RID: 17325
		public const short GolfWhistle = 4095;

		// Token: 0x040043AE RID: 17326
		public const short ToiletEbonyWood = 4096;

		// Token: 0x040043AF RID: 17327
		public const short ToiletRichMahogany = 4097;

		// Token: 0x040043B0 RID: 17328
		public const short ToiletPearlwood = 4098;

		// Token: 0x040043B1 RID: 17329
		public const short ToiletLivingWood = 4099;

		// Token: 0x040043B2 RID: 17330
		public const short ToiletCactus = 4100;

		// Token: 0x040043B3 RID: 17331
		public const short ToiletBone = 4101;

		// Token: 0x040043B4 RID: 17332
		public const short ToiletFlesh = 4102;

		// Token: 0x040043B5 RID: 17333
		public const short ToiletMushroom = 4103;

		// Token: 0x040043B6 RID: 17334
		public const short ToiletSunplate = 4104;

		// Token: 0x040043B7 RID: 17335
		public const short ToiletShadewood = 4105;

		// Token: 0x040043B8 RID: 17336
		public const short ToiletLihzhard = 4106;

		// Token: 0x040043B9 RID: 17337
		public const short ToiletDungeonBlue = 4107;

		// Token: 0x040043BA RID: 17338
		public const short ToiletDungeonGreen = 4108;

		// Token: 0x040043BB RID: 17339
		public const short ToiletDungeonPink = 4109;

		// Token: 0x040043BC RID: 17340
		public const short ToiletObsidian = 4110;

		// Token: 0x040043BD RID: 17341
		public const short ToiletFrozen = 4111;

		// Token: 0x040043BE RID: 17342
		public const short ToiletGlass = 4112;

		// Token: 0x040043BF RID: 17343
		public const short ToiletHoney = 4113;

		// Token: 0x040043C0 RID: 17344
		public const short ToiletSteampunk = 4114;

		// Token: 0x040043C1 RID: 17345
		public const short ToiletPumpkin = 4115;

		// Token: 0x040043C2 RID: 17346
		public const short ToiletSpooky = 4116;

		// Token: 0x040043C3 RID: 17347
		public const short ToiletDynasty = 4117;

		// Token: 0x040043C4 RID: 17348
		public const short ToiletPalm = 4118;

		// Token: 0x040043C5 RID: 17349
		public const short ToiletBoreal = 4119;

		// Token: 0x040043C6 RID: 17350
		public const short ToiletSlime = 4120;

		// Token: 0x040043C7 RID: 17351
		public const short ToiletMartian = 4121;

		// Token: 0x040043C8 RID: 17352
		public const short ToiletGranite = 4122;

		// Token: 0x040043C9 RID: 17353
		public const short ToiletMarble = 4123;

		// Token: 0x040043CA RID: 17354
		public const short ToiletCrystal = 4124;

		// Token: 0x040043CB RID: 17355
		public const short ToiletSpider = 4125;

		// Token: 0x040043CC RID: 17356
		public const short ToiletLesion = 4126;

		// Token: 0x040043CD RID: 17357
		public const short ToiletDiamond = 4127;

		// Token: 0x040043CE RID: 17358
		public const short MaidHead = 4128;

		// Token: 0x040043CF RID: 17359
		public const short MaidShirt = 4129;

		// Token: 0x040043D0 RID: 17360
		public const short MaidPants = 4130;

		// Token: 0x040043D1 RID: 17361
		public const short VoidLens = 4131;

		// Token: 0x040043D2 RID: 17362
		public const short MaidHead2 = 4132;

		// Token: 0x040043D3 RID: 17363
		public const short MaidShirt2 = 4133;

		// Token: 0x040043D4 RID: 17364
		public const short MaidPants2 = 4134;

		// Token: 0x040043D5 RID: 17365
		public const short GolfHat = 4135;

		// Token: 0x040043D6 RID: 17366
		public const short GolfShirt = 4136;

		// Token: 0x040043D7 RID: 17367
		public const short GolfPants = 4137;

		// Token: 0x040043D8 RID: 17368
		public const short GolfVisor = 4138;

		// Token: 0x040043D9 RID: 17369
		public const short SpiderBlock = 4139;

		// Token: 0x040043DA RID: 17370
		public const short SpiderWall = 4140;

		// Token: 0x040043DB RID: 17371
		public const short ToiletMeteor = 4141;

		// Token: 0x040043DC RID: 17372
		public const short LesionStation = 4142;

		// Token: 0x040043DD RID: 17373
		public const short ManaCloakStar = 4143;

		// Token: 0x040043DE RID: 17374
		public const short Terragrim = 4144;

		// Token: 0x040043DF RID: 17375
		public const short SolarBathtub = 4145;

		// Token: 0x040043E0 RID: 17376
		public const short SolarBed = 4146;

		// Token: 0x040043E1 RID: 17377
		public const short SolarBookcase = 4147;

		// Token: 0x040043E2 RID: 17378
		public const short SolarDresser = 4148;

		// Token: 0x040043E3 RID: 17379
		public const short SolarCandelabra = 4149;

		// Token: 0x040043E4 RID: 17380
		public const short SolarCandle = 4150;

		// Token: 0x040043E5 RID: 17381
		public const short SolarChair = 4151;

		// Token: 0x040043E6 RID: 17382
		public const short SolarChandelier = 4152;

		// Token: 0x040043E7 RID: 17383
		public const short SolarChest = 4153;

		// Token: 0x040043E8 RID: 17384
		public const short SolarClock = 4154;

		// Token: 0x040043E9 RID: 17385
		public const short SolarDoor = 4155;

		// Token: 0x040043EA RID: 17386
		public const short SolarLamp = 4156;

		// Token: 0x040043EB RID: 17387
		public const short SolarLantern = 4157;

		// Token: 0x040043EC RID: 17388
		public const short SolarPiano = 4158;

		// Token: 0x040043ED RID: 17389
		public const short SolarPlatform = 4159;

		// Token: 0x040043EE RID: 17390
		public const short SolarSink = 4160;

		// Token: 0x040043EF RID: 17391
		public const short SolarSofa = 4161;

		// Token: 0x040043F0 RID: 17392
		public const short SolarTable = 4162;

		// Token: 0x040043F1 RID: 17393
		public const short SolarWorkbench = 4163;

		// Token: 0x040043F2 RID: 17394
		public const short Fake_SolarChest = 4164;

		// Token: 0x040043F3 RID: 17395
		public const short SolarToilet = 4165;

		// Token: 0x040043F4 RID: 17396
		public const short VortexBathtub = 4166;

		// Token: 0x040043F5 RID: 17397
		public const short VortexBed = 4167;

		// Token: 0x040043F6 RID: 17398
		public const short VortexBookcase = 4168;

		// Token: 0x040043F7 RID: 17399
		public const short VortexDresser = 4169;

		// Token: 0x040043F8 RID: 17400
		public const short VortexCandelabra = 4170;

		// Token: 0x040043F9 RID: 17401
		public const short VortexCandle = 4171;

		// Token: 0x040043FA RID: 17402
		public const short VortexChair = 4172;

		// Token: 0x040043FB RID: 17403
		public const short VortexChandelier = 4173;

		// Token: 0x040043FC RID: 17404
		public const short VortexChest = 4174;

		// Token: 0x040043FD RID: 17405
		public const short VortexClock = 4175;

		// Token: 0x040043FE RID: 17406
		public const short VortexDoor = 4176;

		// Token: 0x040043FF RID: 17407
		public const short VortexLamp = 4177;

		// Token: 0x04004400 RID: 17408
		public const short VortexLantern = 4178;

		// Token: 0x04004401 RID: 17409
		public const short VortexPiano = 4179;

		// Token: 0x04004402 RID: 17410
		public const short VortexPlatform = 4180;

		// Token: 0x04004403 RID: 17411
		public const short VortexSink = 4181;

		// Token: 0x04004404 RID: 17412
		public const short VortexSofa = 4182;

		// Token: 0x04004405 RID: 17413
		public const short VortexTable = 4183;

		// Token: 0x04004406 RID: 17414
		public const short VortexWorkbench = 4184;

		// Token: 0x04004407 RID: 17415
		public const short Fake_VortexChest = 4185;

		// Token: 0x04004408 RID: 17416
		public const short VortexToilet = 4186;

		// Token: 0x04004409 RID: 17417
		public const short NebulaBathtub = 4187;

		// Token: 0x0400440A RID: 17418
		public const short NebulaBed = 4188;

		// Token: 0x0400440B RID: 17419
		public const short NebulaBookcase = 4189;

		// Token: 0x0400440C RID: 17420
		public const short NebulaDresser = 4190;

		// Token: 0x0400440D RID: 17421
		public const short NebulaCandelabra = 4191;

		// Token: 0x0400440E RID: 17422
		public const short NebulaCandle = 4192;

		// Token: 0x0400440F RID: 17423
		public const short NebulaChair = 4193;

		// Token: 0x04004410 RID: 17424
		public const short NebulaChandelier = 4194;

		// Token: 0x04004411 RID: 17425
		public const short NebulaChest = 4195;

		// Token: 0x04004412 RID: 17426
		public const short NebulaClock = 4196;

		// Token: 0x04004413 RID: 17427
		public const short NebulaDoor = 4197;

		// Token: 0x04004414 RID: 17428
		public const short NebulaLamp = 4198;

		// Token: 0x04004415 RID: 17429
		public const short NebulaLantern = 4199;

		// Token: 0x04004416 RID: 17430
		public const short NebulaPiano = 4200;

		// Token: 0x04004417 RID: 17431
		public const short NebulaPlatform = 4201;

		// Token: 0x04004418 RID: 17432
		public const short NebulaSink = 4202;

		// Token: 0x04004419 RID: 17433
		public const short NebulaSofa = 4203;

		// Token: 0x0400441A RID: 17434
		public const short NebulaTable = 4204;

		// Token: 0x0400441B RID: 17435
		public const short NebulaWorkbench = 4205;

		// Token: 0x0400441C RID: 17436
		public const short Fake_NebulaChest = 4206;

		// Token: 0x0400441D RID: 17437
		public const short NebulaToilet = 4207;

		// Token: 0x0400441E RID: 17438
		public const short StardustBathtub = 4208;

		// Token: 0x0400441F RID: 17439
		public const short StardustBed = 4209;

		// Token: 0x04004420 RID: 17440
		public const short StardustBookcase = 4210;

		// Token: 0x04004421 RID: 17441
		public const short StardustDresser = 4211;

		// Token: 0x04004422 RID: 17442
		public const short StardustCandelabra = 4212;

		// Token: 0x04004423 RID: 17443
		public const short StardustCandle = 4213;

		// Token: 0x04004424 RID: 17444
		public const short StardustChair = 4214;

		// Token: 0x04004425 RID: 17445
		public const short StardustChandelier = 4215;

		// Token: 0x04004426 RID: 17446
		public const short StardustChest = 4216;

		// Token: 0x04004427 RID: 17447
		public const short StardustClock = 4217;

		// Token: 0x04004428 RID: 17448
		public const short StardustDoor = 4218;

		// Token: 0x04004429 RID: 17449
		public const short StardustLamp = 4219;

		// Token: 0x0400442A RID: 17450
		public const short StardustLantern = 4220;

		// Token: 0x0400442B RID: 17451
		public const short StardustPiano = 4221;

		// Token: 0x0400442C RID: 17452
		public const short StardustPlatform = 4222;

		// Token: 0x0400442D RID: 17453
		public const short StardustSink = 4223;

		// Token: 0x0400442E RID: 17454
		public const short StardustSofa = 4224;

		// Token: 0x0400442F RID: 17455
		public const short StardustTable = 4225;

		// Token: 0x04004430 RID: 17456
		public const short StardustWorkbench = 4226;

		// Token: 0x04004431 RID: 17457
		public const short Fake_StardustChest = 4227;

		// Token: 0x04004432 RID: 17458
		public const short StardustToilet = 4228;

		// Token: 0x04004433 RID: 17459
		public const short SolarBrick = 4229;

		// Token: 0x04004434 RID: 17460
		public const short VortexBrick = 4230;

		// Token: 0x04004435 RID: 17461
		public const short NebulaBrick = 4231;

		// Token: 0x04004436 RID: 17462
		public const short StardustBrick = 4232;

		// Token: 0x04004437 RID: 17463
		public const short SolarBrickWall = 4233;

		// Token: 0x04004438 RID: 17464
		public const short VortexBrickWall = 4234;

		// Token: 0x04004439 RID: 17465
		public const short NebulaBrickWall = 4235;

		// Token: 0x0400443A RID: 17466
		public const short StardustBrickWall = 4236;

		// Token: 0x0400443B RID: 17467
		public const short MusicBoxDayRemix = 4237;

		// Token: 0x0400443C RID: 17468
		public const short CrackedBlueBrick = 4238;

		// Token: 0x0400443D RID: 17469
		public const short CrackedGreenBrick = 4239;

		// Token: 0x0400443E RID: 17470
		public const short CrackedPinkBrick = 4240;

		// Token: 0x0400443F RID: 17471
		public const short FlowerPacketWild = 4241;

		// Token: 0x04004440 RID: 17472
		public const short GolfBallDyedBlack = 4242;

		// Token: 0x04004441 RID: 17473
		public const short GolfBallDyedBlue = 4243;

		// Token: 0x04004442 RID: 17474
		public const short GolfBallDyedBrown = 4244;

		// Token: 0x04004443 RID: 17475
		public const short GolfBallDyedCyan = 4245;

		// Token: 0x04004444 RID: 17476
		public const short GolfBallDyedGreen = 4246;

		// Token: 0x04004445 RID: 17477
		public const short GolfBallDyedLimeGreen = 4247;

		// Token: 0x04004446 RID: 17478
		public const short GolfBallDyedOrange = 4248;

		// Token: 0x04004447 RID: 17479
		public const short GolfBallDyedPink = 4249;

		// Token: 0x04004448 RID: 17480
		public const short GolfBallDyedPurple = 4250;

		// Token: 0x04004449 RID: 17481
		public const short GolfBallDyedRed = 4251;

		// Token: 0x0400444A RID: 17482
		public const short GolfBallDyedSkyBlue = 4252;

		// Token: 0x0400444B RID: 17483
		public const short GolfBallDyedTeal = 4253;

		// Token: 0x0400444C RID: 17484
		public const short GolfBallDyedViolet = 4254;

		// Token: 0x0400444D RID: 17485
		public const short GolfBallDyedYellow = 4255;

		// Token: 0x0400444E RID: 17486
		public const short AmberRobe = 4256;

		// Token: 0x0400444F RID: 17487
		public const short AmberHook = 4257;

		// Token: 0x04004450 RID: 17488
		public const short OrangePhaseblade = 4258;

		// Token: 0x04004451 RID: 17489
		public const short OrangePhasesaber = 4259;

		// Token: 0x04004452 RID: 17490
		public const short OrangeStainedGlass = 4260;

		// Token: 0x04004453 RID: 17491
		public const short OrangePressurePlate = 4261;

		// Token: 0x04004454 RID: 17492
		public const short MysticCoilSnake = 4262;

		// Token: 0x04004455 RID: 17493
		public const short MagicConch = 4263;

		// Token: 0x04004456 RID: 17494
		public const short GolfCart = 4264;

		// Token: 0x04004457 RID: 17495
		public const short GolfChest = 4265;

		// Token: 0x04004458 RID: 17496
		public const short Fake_GolfChest = 4266;

		// Token: 0x04004459 RID: 17497
		public const short DesertChest = 4267;

		// Token: 0x0400445A RID: 17498
		public const short Fake_DesertChest = 4268;

		// Token: 0x0400445B RID: 17499
		public const short SanguineStaff = 4269;

		// Token: 0x0400445C RID: 17500
		public const short SharpTears = 4270;

		// Token: 0x0400445D RID: 17501
		public const short BloodMoonStarter = 4271;

		// Token: 0x0400445E RID: 17502
		public const short DripplerFlail = 4272;

		// Token: 0x0400445F RID: 17503
		public const short VampireFrogStaff = 4273;

		// Token: 0x04004460 RID: 17504
		public const short GoldGoldfish = 4274;

		// Token: 0x04004461 RID: 17505
		public const short GoldGoldfishBowl = 4275;

		// Token: 0x04004462 RID: 17506
		public const short CatBast = 4276;

		// Token: 0x04004463 RID: 17507
		public const short GoldStarryGlassBlock = 4277;

		// Token: 0x04004464 RID: 17508
		public const short BlueStarryGlassBlock = 4278;

		// Token: 0x04004465 RID: 17509
		public const short GoldStarryGlassWall = 4279;

		// Token: 0x04004466 RID: 17510
		public const short BlueStarryGlassWall = 4280;

		// Token: 0x04004467 RID: 17511
		public const short BabyBirdStaff = 4281;

		// Token: 0x04004468 RID: 17512
		public const short Apricot = 4282;

		// Token: 0x04004469 RID: 17513
		public const short Banana = 4283;

		// Token: 0x0400446A RID: 17514
		public const short BlackCurrant = 4284;

		// Token: 0x0400446B RID: 17515
		public const short BloodOrange = 4285;

		// Token: 0x0400446C RID: 17516
		public const short Cherry = 4286;

		// Token: 0x0400446D RID: 17517
		public const short Coconut = 4287;

		// Token: 0x0400446E RID: 17518
		public const short Dragonfruit = 4288;

		// Token: 0x0400446F RID: 17519
		public const short Elderberry = 4289;

		// Token: 0x04004470 RID: 17520
		public const short Grapefruit = 4290;

		// Token: 0x04004471 RID: 17521
		public const short Lemon = 4291;

		// Token: 0x04004472 RID: 17522
		public const short Mango = 4292;

		// Token: 0x04004473 RID: 17523
		public const short Peach = 4293;

		// Token: 0x04004474 RID: 17524
		public const short Pineapple = 4294;

		// Token: 0x04004475 RID: 17525
		public const short Plum = 4295;

		// Token: 0x04004476 RID: 17526
		public const short Rambutan = 4296;

		// Token: 0x04004477 RID: 17527
		public const short Starfruit = 4297;

		// Token: 0x04004478 RID: 17528
		public const short SandstoneBathtub = 4298;

		// Token: 0x04004479 RID: 17529
		public const short SandstoneBed = 4299;

		// Token: 0x0400447A RID: 17530
		public const short SandstoneBookcase = 4300;

		// Token: 0x0400447B RID: 17531
		public const short SandstoneDresser = 4301;

		// Token: 0x0400447C RID: 17532
		public const short SandstoneCandelabra = 4302;

		// Token: 0x0400447D RID: 17533
		public const short SandstoneCandle = 4303;

		// Token: 0x0400447E RID: 17534
		public const short SandstoneChair = 4304;

		// Token: 0x0400447F RID: 17535
		public const short SandstoneChandelier = 4305;

		// Token: 0x04004480 RID: 17536
		public const short SandstoneClock = 4306;

		// Token: 0x04004481 RID: 17537
		public const short SandstoneDoor = 4307;

		// Token: 0x04004482 RID: 17538
		public const short SandstoneLamp = 4308;

		// Token: 0x04004483 RID: 17539
		public const short SandstoneLantern = 4309;

		// Token: 0x04004484 RID: 17540
		public const short SandstonePiano = 4310;

		// Token: 0x04004485 RID: 17541
		public const short SandstonePlatform = 4311;

		// Token: 0x04004486 RID: 17542
		public const short SandstoneSink = 4312;

		// Token: 0x04004487 RID: 17543
		public const short SandstoneSofa = 4313;

		// Token: 0x04004488 RID: 17544
		public const short SandstoneTable = 4314;

		// Token: 0x04004489 RID: 17545
		public const short SandstoneWorkbench = 4315;

		// Token: 0x0400448A RID: 17546
		public const short SandstoneToilet = 4316;

		// Token: 0x0400448B RID: 17547
		public const short BloodHamaxe = 4317;

		// Token: 0x0400448C RID: 17548
		public const short VoidMonolith = 4318;

		// Token: 0x0400448D RID: 17549
		public const short ArrowSign = 4319;

		// Token: 0x0400448E RID: 17550
		public const short PaintedArrowSign = 4320;

		// Token: 0x0400448F RID: 17551
		public const short GameMasterShirt = 4321;

		// Token: 0x04004490 RID: 17552
		public const short GameMasterPants = 4322;

		// Token: 0x04004491 RID: 17553
		public const short StarPrincessCrown = 4323;

		// Token: 0x04004492 RID: 17554
		public const short StarPrincessDress = 4324;

		// Token: 0x04004493 RID: 17555
		public const short BloodFishingRod = 4325;

		// Token: 0x04004494 RID: 17556
		public const short FoodPlatter = 4326;

		// Token: 0x04004495 RID: 17557
		public const short BlackDragonflyJar = 4327;

		// Token: 0x04004496 RID: 17558
		public const short BlueDragonflyJar = 4328;

		// Token: 0x04004497 RID: 17559
		public const short GreenDragonflyJar = 4329;

		// Token: 0x04004498 RID: 17560
		public const short OrangeDragonflyJar = 4330;

		// Token: 0x04004499 RID: 17561
		public const short RedDragonflyJar = 4331;

		// Token: 0x0400449A RID: 17562
		public const short YellowDragonflyJar = 4332;

		// Token: 0x0400449B RID: 17563
		public const short GoldDragonflyJar = 4333;

		// Token: 0x0400449C RID: 17564
		public const short BlackDragonfly = 4334;

		// Token: 0x0400449D RID: 17565
		public const short BlueDragonfly = 4335;

		// Token: 0x0400449E RID: 17566
		public const short GreenDragonfly = 4336;

		// Token: 0x0400449F RID: 17567
		public const short OrangeDragonfly = 4337;

		// Token: 0x040044A0 RID: 17568
		public const short RedDragonfly = 4338;

		// Token: 0x040044A1 RID: 17569
		public const short YellowDragonfly = 4339;

		// Token: 0x040044A2 RID: 17570
		public const short GoldDragonfly = 4340;

		// Token: 0x040044A3 RID: 17571
		public const short PortableStool = 4341;

		// Token: 0x040044A4 RID: 17572
		public const short DragonflyStatue = 4342;

		// Token: 0x040044A5 RID: 17573
		public const short PaperAirplaneA = 4343;

		// Token: 0x040044A6 RID: 17574
		public const short PaperAirplaneB = 4344;

		// Token: 0x040044A7 RID: 17575
		public const short CanOfWorms = 4345;

		// Token: 0x040044A8 RID: 17576
		public const short EncumberingStone = 4346;

		// Token: 0x040044A9 RID: 17577
		public const short ZapinatorGray = 4347;

		// Token: 0x040044AA RID: 17578
		public const short ZapinatorOrange = 4348;

		// Token: 0x040044AB RID: 17579
		public const short GreenMoss = 4349;

		// Token: 0x040044AC RID: 17580
		public const short BrownMoss = 4350;

		// Token: 0x040044AD RID: 17581
		public const short RedMoss = 4351;

		// Token: 0x040044AE RID: 17582
		public const short BlueMoss = 4352;

		// Token: 0x040044AF RID: 17583
		public const short PurpleMoss = 4353;

		// Token: 0x040044B0 RID: 17584
		public const short LavaMoss = 4354;

		// Token: 0x040044B1 RID: 17585
		public const short BoulderStatue = 4355;

		// Token: 0x040044B2 RID: 17586
		public const short MusicBoxTitleAlt = 4356;

		// Token: 0x040044B3 RID: 17587
		public const short MusicBoxStorm = 4357;

		// Token: 0x040044B4 RID: 17588
		public const short MusicBoxGraveyard = 4358;

		// Token: 0x040044B5 RID: 17589
		public const short Seagull = 4359;

		// Token: 0x040044B6 RID: 17590
		public const short SeagullStatue = 4360;

		// Token: 0x040044B7 RID: 17591
		public const short LadyBug = 4361;

		// Token: 0x040044B8 RID: 17592
		public const short GoldLadyBug = 4362;

		// Token: 0x040044B9 RID: 17593
		public const short Maggot = 4363;

		// Token: 0x040044BA RID: 17594
		public const short MaggotCage = 4364;

		// Token: 0x040044BB RID: 17595
		public const short CelestialWand = 4365;

		// Token: 0x040044BC RID: 17596
		public const short EucaluptusSap = 4366;

		// Token: 0x040044BD RID: 17597
		public const short KiteBlue = 4367;

		// Token: 0x040044BE RID: 17598
		public const short KiteBlueAndYellow = 4368;

		// Token: 0x040044BF RID: 17599
		public const short KiteRed = 4369;

		// Token: 0x040044C0 RID: 17600
		public const short KiteRedAndYellow = 4370;

		// Token: 0x040044C1 RID: 17601
		public const short KiteYellow = 4371;

		// Token: 0x040044C2 RID: 17602
		public const short IvyGuitar = 4372;

		// Token: 0x040044C3 RID: 17603
		public const short Pupfish = 4373;

		// Token: 0x040044C4 RID: 17604
		public const short Grebe = 4374;

		// Token: 0x040044C5 RID: 17605
		public const short Rat = 4375;

		// Token: 0x040044C6 RID: 17606
		public const short RatCage = 4376;

		// Token: 0x040044C7 RID: 17607
		public const short KryptonMoss = 4377;

		// Token: 0x040044C8 RID: 17608
		public const short XenonMoss = 4378;

		// Token: 0x040044C9 RID: 17609
		public const short KiteWyvern = 4379;

		// Token: 0x040044CA RID: 17610
		public const short LadybugCage = 4380;

		// Token: 0x040044CB RID: 17611
		public const short BloodRainBow = 4381;

		// Token: 0x040044CC RID: 17612
		public const short CombatBook = 4382;

		// Token: 0x040044CD RID: 17613
		public const short DesertTorch = 4383;

		// Token: 0x040044CE RID: 17614
		public const short CoralTorch = 4384;

		// Token: 0x040044CF RID: 17615
		public const short CorruptTorch = 4385;

		// Token: 0x040044D0 RID: 17616
		public const short CrimsonTorch = 4386;

		// Token: 0x040044D1 RID: 17617
		public const short HallowedTorch = 4387;

		// Token: 0x040044D2 RID: 17618
		public const short JungleTorch = 4388;

		// Token: 0x040044D3 RID: 17619
		public const short ArgonMoss = 4389;

		// Token: 0x040044D4 RID: 17620
		public const short RollingCactus = 4390;

		// Token: 0x040044D5 RID: 17621
		public const short ThinIce = 4391;

		// Token: 0x040044D6 RID: 17622
		public const short EchoBlock = 4392;

		// Token: 0x040044D7 RID: 17623
		public const short ScarabFish = 4393;

		// Token: 0x040044D8 RID: 17624
		public const short ScorpioFish = 4394;

		// Token: 0x040044D9 RID: 17625
		public const short Owl = 4395;

		// Token: 0x040044DA RID: 17626
		public const short OwlCage = 4396;

		// Token: 0x040044DB RID: 17627
		public const short OwlStatue = 4397;

		// Token: 0x040044DC RID: 17628
		public const short PupfishBowl = 4398;

		// Token: 0x040044DD RID: 17629
		public const short GoldLadybugCage = 4399;

		// Token: 0x040044DE RID: 17630
		public const short Geode = 4400;

		// Token: 0x040044DF RID: 17631
		public const short Flounder = 4401;

		// Token: 0x040044E0 RID: 17632
		public const short RockLobster = 4402;

		// Token: 0x040044E1 RID: 17633
		public const short LobsterTail = 4403;

		// Token: 0x040044E2 RID: 17634
		public const short FloatingTube = 4404;

		// Token: 0x040044E3 RID: 17635
		public const short FrozenCrate = 4405;

		// Token: 0x040044E4 RID: 17636
		public const short FrozenCrateHard = 4406;

		// Token: 0x040044E5 RID: 17637
		public const short OasisCrate = 4407;

		// Token: 0x040044E6 RID: 17638
		public const short OasisCrateHard = 4408;

		// Token: 0x040044E7 RID: 17639
		public const short SpectreGoggles = 4409;

		// Token: 0x040044E8 RID: 17640
		public const short Oyster = 4410;

		// Token: 0x040044E9 RID: 17641
		public const short ShuckedOyster = 4411;

		// Token: 0x040044EA RID: 17642
		public const short WhitePearl = 4412;

		// Token: 0x040044EB RID: 17643
		public const short BlackPearl = 4413;

		// Token: 0x040044EC RID: 17644
		public const short PinkPearl = 4414;

		// Token: 0x040044ED RID: 17645
		public const short StoneDoor = 4415;

		// Token: 0x040044EE RID: 17646
		public const short StonePlatform = 4416;

		// Token: 0x040044EF RID: 17647
		public const short OasisFountain = 4417;

		// Token: 0x040044F0 RID: 17648
		public const short WaterStrider = 4418;

		// Token: 0x040044F1 RID: 17649
		public const short GoldWaterStrider = 4419;

		// Token: 0x040044F2 RID: 17650
		public const short LawnFlamingo = 4420;

		// Token: 0x040044F3 RID: 17651
		public const short MusicBoxUndergroundJungle = 4421;

		// Token: 0x040044F4 RID: 17652
		public const short Grate = 4422;

		// Token: 0x040044F5 RID: 17653
		public const short ScarabBomb = 4423;

		// Token: 0x040044F6 RID: 17654
		public const short WroughtIronFence = 4424;

		// Token: 0x040044F7 RID: 17655
		public const short SharkBait = 4425;

		// Token: 0x040044F8 RID: 17656
		public const short BeeMinecart = 4426;

		// Token: 0x040044F9 RID: 17657
		public const short LadybugMinecart = 4427;

		// Token: 0x040044FA RID: 17658
		public const short PigronMinecart = 4428;

		// Token: 0x040044FB RID: 17659
		public const short SunflowerMinecart = 4429;

		// Token: 0x040044FC RID: 17660
		public const short PottedForestCedar = 4430;

		// Token: 0x040044FD RID: 17661
		public const short PottedJungleCedar = 4431;

		// Token: 0x040044FE RID: 17662
		public const short PottedHallowCedar = 4432;

		// Token: 0x040044FF RID: 17663
		public const short PottedForestTree = 4433;

		// Token: 0x04004500 RID: 17664
		public const short PottedJungleTree = 4434;

		// Token: 0x04004501 RID: 17665
		public const short PottedHallowTree = 4435;

		// Token: 0x04004502 RID: 17666
		public const short PottedForestPalm = 4436;

		// Token: 0x04004503 RID: 17667
		public const short PottedJunglePalm = 4437;

		// Token: 0x04004504 RID: 17668
		public const short PottedHallowPalm = 4438;

		// Token: 0x04004505 RID: 17669
		public const short PottedForestBamboo = 4439;

		// Token: 0x04004506 RID: 17670
		public const short PottedJungleBamboo = 4440;

		// Token: 0x04004507 RID: 17671
		public const short PottedHallowBamboo = 4441;

		// Token: 0x04004508 RID: 17672
		public const short ScarabFishingRod = 4442;

		// Token: 0x04004509 RID: 17673
		public const short HellMinecart = 4443;

		// Token: 0x0400450A RID: 17674
		public const short WitchBroom = 4444;

		// Token: 0x0400450B RID: 17675
		public const short ClusterRocketI = 4445;

		// Token: 0x0400450C RID: 17676
		public const short ClusterRocketII = 4446;

		// Token: 0x0400450D RID: 17677
		public const short WetRocket = 4447;

		// Token: 0x0400450E RID: 17678
		public const short LavaRocket = 4448;

		// Token: 0x0400450F RID: 17679
		public const short HoneyRocket = 4449;

		// Token: 0x04004510 RID: 17680
		public const short ShroomMinecart = 4450;

		// Token: 0x04004511 RID: 17681
		public const short AmethystMinecart = 4451;

		// Token: 0x04004512 RID: 17682
		public const short TopazMinecart = 4452;

		// Token: 0x04004513 RID: 17683
		public const short SapphireMinecart = 4453;

		// Token: 0x04004514 RID: 17684
		public const short EmeraldMinecart = 4454;

		// Token: 0x04004515 RID: 17685
		public const short RubyMinecart = 4455;

		// Token: 0x04004516 RID: 17686
		public const short DiamondMinecart = 4456;

		// Token: 0x04004517 RID: 17687
		public const short MiniNukeI = 4457;

		// Token: 0x04004518 RID: 17688
		public const short MiniNukeII = 4458;

		// Token: 0x04004519 RID: 17689
		public const short DryRocket = 4459;

		// Token: 0x0400451A RID: 17690
		public const short SandcastleBucket = 4460;

		// Token: 0x0400451B RID: 17691
		public const short TurtleCage = 4461;

		// Token: 0x0400451C RID: 17692
		public const short TurtleJungleCage = 4462;

		// Token: 0x0400451D RID: 17693
		public const short Gladius = 4463;

		// Token: 0x0400451E RID: 17694
		public const short Turtle = 4464;

		// Token: 0x0400451F RID: 17695
		public const short TurtleJungle = 4465;

		// Token: 0x04004520 RID: 17696
		public const short TurtleStatue = 4466;

		// Token: 0x04004521 RID: 17697
		public const short AmberMinecart = 4467;

		// Token: 0x04004522 RID: 17698
		public const short BeetleMinecart = 4468;

		// Token: 0x04004523 RID: 17699
		public const short MeowmereMinecart = 4469;

		// Token: 0x04004524 RID: 17700
		public const short PartyMinecart = 4470;

		// Token: 0x04004525 RID: 17701
		public const short PirateMinecart = 4471;

		// Token: 0x04004526 RID: 17702
		public const short SteampunkMinecart = 4472;

		// Token: 0x04004527 RID: 17703
		public const short GrebeCage = 4473;

		// Token: 0x04004528 RID: 17704
		public const short SeagullCage = 4474;

		// Token: 0x04004529 RID: 17705
		public const short WaterStriderCage = 4475;

		// Token: 0x0400452A RID: 17706
		public const short GoldWaterStriderCage = 4476;

		// Token: 0x0400452B RID: 17707
		public const short LuckPotionLesser = 4477;

		// Token: 0x0400452C RID: 17708
		public const short LuckPotion = 4478;

		// Token: 0x0400452D RID: 17709
		public const short LuckPotionGreater = 4479;

		// Token: 0x0400452E RID: 17710
		public const short Seahorse = 4480;

		// Token: 0x0400452F RID: 17711
		public const short SeahorseCage = 4481;

		// Token: 0x04004530 RID: 17712
		public const short GoldSeahorse = 4482;

		// Token: 0x04004531 RID: 17713
		public const short GoldSeahorseCage = 4483;

		// Token: 0x04004532 RID: 17714
		public const short TimerOneHalfSecond = 4484;

		// Token: 0x04004533 RID: 17715
		public const short TimerOneFourthSecond = 4485;

		// Token: 0x04004534 RID: 17716
		public const short EbonstoneEcho = 4486;

		// Token: 0x04004535 RID: 17717
		public const short MudWallEcho = 4487;

		// Token: 0x04004536 RID: 17718
		public const short PearlstoneEcho = 4488;

		// Token: 0x04004537 RID: 17719
		public const short SnowWallEcho = 4489;

		// Token: 0x04004538 RID: 17720
		public const short AmethystEcho = 4490;

		// Token: 0x04004539 RID: 17721
		public const short TopazEcho = 4491;

		// Token: 0x0400453A RID: 17722
		public const short SapphireEcho = 4492;

		// Token: 0x0400453B RID: 17723
		public const short EmeraldEcho = 4493;

		// Token: 0x0400453C RID: 17724
		public const short RubyEcho = 4494;

		// Token: 0x0400453D RID: 17725
		public const short DiamondEcho = 4495;

		// Token: 0x0400453E RID: 17726
		public const short Cave1Echo = 4496;

		// Token: 0x0400453F RID: 17727
		public const short Cave2Echo = 4497;

		// Token: 0x04004540 RID: 17728
		public const short Cave3Echo = 4498;

		// Token: 0x04004541 RID: 17729
		public const short Cave4Echo = 4499;

		// Token: 0x04004542 RID: 17730
		public const short Cave5Echo = 4500;

		// Token: 0x04004543 RID: 17731
		public const short Cave6Echo = 4501;

		// Token: 0x04004544 RID: 17732
		public const short Cave7Echo = 4502;

		// Token: 0x04004545 RID: 17733
		public const short SpiderEcho = 4503;

		// Token: 0x04004546 RID: 17734
		public const short CorruptGrassEcho = 4504;

		// Token: 0x04004547 RID: 17735
		public const short HallowedGrassEcho = 4505;

		// Token: 0x04004548 RID: 17736
		public const short IceEcho = 4506;

		// Token: 0x04004549 RID: 17737
		public const short ObsidianBackEcho = 4507;

		// Token: 0x0400454A RID: 17738
		public const short CrimsonGrassEcho = 4508;

		// Token: 0x0400454B RID: 17739
		public const short CrimstoneEcho = 4509;

		// Token: 0x0400454C RID: 17740
		public const short CaveWall1Echo = 4510;

		// Token: 0x0400454D RID: 17741
		public const short CaveWall2Echo = 4511;

		// Token: 0x0400454E RID: 17742
		public const short Cave8Echo = 4512;

		// Token: 0x0400454F RID: 17743
		public const short Corruption1Echo = 4513;

		// Token: 0x04004550 RID: 17744
		public const short Corruption2Echo = 4514;

		// Token: 0x04004551 RID: 17745
		public const short Corruption3Echo = 4515;

		// Token: 0x04004552 RID: 17746
		public const short Corruption4Echo = 4516;

		// Token: 0x04004553 RID: 17747
		public const short Crimson1Echo = 4517;

		// Token: 0x04004554 RID: 17748
		public const short Crimson2Echo = 4518;

		// Token: 0x04004555 RID: 17749
		public const short Crimson3Echo = 4519;

		// Token: 0x04004556 RID: 17750
		public const short Crimson4Echo = 4520;

		// Token: 0x04004557 RID: 17751
		public const short Dirt1Echo = 4521;

		// Token: 0x04004558 RID: 17752
		public const short Dirt2Echo = 4522;

		// Token: 0x04004559 RID: 17753
		public const short Dirt3Echo = 4523;

		// Token: 0x0400455A RID: 17754
		public const short Dirt4Echo = 4524;

		// Token: 0x0400455B RID: 17755
		public const short Hallow1Echo = 4525;

		// Token: 0x0400455C RID: 17756
		public const short Hallow2Echo = 4526;

		// Token: 0x0400455D RID: 17757
		public const short Hallow3Echo = 4527;

		// Token: 0x0400455E RID: 17758
		public const short Hallow4Echo = 4528;

		// Token: 0x0400455F RID: 17759
		public const short Jungle1Echo = 4529;

		// Token: 0x04004560 RID: 17760
		public const short Jungle2Echo = 4530;

		// Token: 0x04004561 RID: 17761
		public const short Jungle3Echo = 4531;

		// Token: 0x04004562 RID: 17762
		public const short Jungle4Echo = 4532;

		// Token: 0x04004563 RID: 17763
		public const short Lava1Echo = 4533;

		// Token: 0x04004564 RID: 17764
		public const short Lava2Echo = 4534;

		// Token: 0x04004565 RID: 17765
		public const short Lava3Echo = 4535;

		// Token: 0x04004566 RID: 17766
		public const short Lava4Echo = 4536;

		// Token: 0x04004567 RID: 17767
		public const short Rocks1Echo = 4537;

		// Token: 0x04004568 RID: 17768
		public const short Rocks2Echo = 4538;

		// Token: 0x04004569 RID: 17769
		public const short Rocks3Echo = 4539;

		// Token: 0x0400456A RID: 17770
		public const short Rocks4Echo = 4540;

		// Token: 0x0400456B RID: 17771
		public const short TheBrideBanner = 4541;

		// Token: 0x0400456C RID: 17772
		public const short ZombieMermanBanner = 4542;

		// Token: 0x0400456D RID: 17773
		public const short EyeballFlyingFishBanner = 4543;

		// Token: 0x0400456E RID: 17774
		public const short BloodSquidBanner = 4544;

		// Token: 0x0400456F RID: 17775
		public const short BloodEelBanner = 4545;

		// Token: 0x04004570 RID: 17776
		public const short GoblinSharkBanner = 4546;

		// Token: 0x04004571 RID: 17777
		public const short LargeBambooBlock = 4547;

		// Token: 0x04004572 RID: 17778
		public const short LargeBambooBlockWall = 4548;

		// Token: 0x04004573 RID: 17779
		public const short DemonHorns = 4549;

		// Token: 0x04004574 RID: 17780
		public const short BambooLeaf = 4550;

		// Token: 0x04004575 RID: 17781
		public const short HellCake = 4551;

		// Token: 0x04004576 RID: 17782
		public const short FogMachine = 4552;

		// Token: 0x04004577 RID: 17783
		public const short PlasmaLamp = 4553;

		// Token: 0x04004578 RID: 17784
		public const short MarbleColumn = 4554;

		// Token: 0x04004579 RID: 17785
		public const short ChefHat = 4555;

		// Token: 0x0400457A RID: 17786
		public const short ChefShirt = 4556;

		// Token: 0x0400457B RID: 17787
		public const short ChefPants = 4557;

		// Token: 0x0400457C RID: 17788
		public const short StarHairpin = 4558;

		// Token: 0x0400457D RID: 17789
		public const short HeartHairpin = 4559;

		// Token: 0x0400457E RID: 17790
		public const short BunnyEars = 4560;

		// Token: 0x0400457F RID: 17791
		public const short DevilHorns = 4561;

		// Token: 0x04004580 RID: 17792
		public const short Fedora = 4562;

		// Token: 0x04004581 RID: 17793
		public const short UnicornHornHat = 4563;

		// Token: 0x04004582 RID: 17794
		public const short BambooBlock = 4564;

		// Token: 0x04004583 RID: 17795
		public const short BambooBlockWall = 4565;

		// Token: 0x04004584 RID: 17796
		public const short BambooBathtub = 4566;

		// Token: 0x04004585 RID: 17797
		public const short BambooBed = 4567;

		// Token: 0x04004586 RID: 17798
		public const short BambooBookcase = 4568;

		// Token: 0x04004587 RID: 17799
		public const short BambooDresser = 4569;

		// Token: 0x04004588 RID: 17800
		public const short BambooCandelabra = 4570;

		// Token: 0x04004589 RID: 17801
		public const short BambooCandle = 4571;

		// Token: 0x0400458A RID: 17802
		public const short BambooChair = 4572;

		// Token: 0x0400458B RID: 17803
		public const short BambooChandelier = 4573;

		// Token: 0x0400458C RID: 17804
		public const short BambooChest = 4574;

		// Token: 0x0400458D RID: 17805
		public const short BambooClock = 4575;

		// Token: 0x0400458E RID: 17806
		public const short BambooDoor = 4576;

		// Token: 0x0400458F RID: 17807
		public const short BambooLamp = 4577;

		// Token: 0x04004590 RID: 17808
		public const short BambooLantern = 4578;

		// Token: 0x04004591 RID: 17809
		public const short BambooPiano = 4579;

		// Token: 0x04004592 RID: 17810
		public const short BambooPlatform = 4580;

		// Token: 0x04004593 RID: 17811
		public const short BambooSink = 4581;

		// Token: 0x04004594 RID: 17812
		public const short BambooSofa = 4582;

		// Token: 0x04004595 RID: 17813
		public const short BambooTable = 4583;

		// Token: 0x04004596 RID: 17814
		public const short BambooWorkbench = 4584;

		// Token: 0x04004597 RID: 17815
		public const short Fake_BambooChest = 4585;

		// Token: 0x04004598 RID: 17816
		public const short BambooToilet = 4586;

		// Token: 0x04004599 RID: 17817
		public const short GolfClubStoneIron = 4587;

		// Token: 0x0400459A RID: 17818
		public const short GolfClubRustyPutter = 4588;

		// Token: 0x0400459B RID: 17819
		public const short GolfClubBronzeWedge = 4589;

		// Token: 0x0400459C RID: 17820
		public const short GolfClubWoodDriver = 4590;

		// Token: 0x0400459D RID: 17821
		public const short GolfClubMythrilIron = 4591;

		// Token: 0x0400459E RID: 17822
		public const short GolfClubLeadPutter = 4592;

		// Token: 0x0400459F RID: 17823
		public const short GolfClubGoldWedge = 4593;

		// Token: 0x040045A0 RID: 17824
		public const short GolfClubPearlwoodDriver = 4594;

		// Token: 0x040045A1 RID: 17825
		public const short GolfClubTitaniumIron = 4595;

		// Token: 0x040045A2 RID: 17826
		public const short GolfClubShroomitePutter = 4596;

		// Token: 0x040045A3 RID: 17827
		public const short GolfClubDiamondWedge = 4597;

		// Token: 0x040045A4 RID: 17828
		public const short GolfClubChlorophyteDriver = 4598;

		// Token: 0x040045A5 RID: 17829
		public const short GolfTrophyBronze = 4599;

		// Token: 0x040045A6 RID: 17830
		public const short GolfTrophySilver = 4600;

		// Token: 0x040045A7 RID: 17831
		public const short GolfTrophyGold = 4601;

		// Token: 0x040045A8 RID: 17832
		public const short BloodNautilusBanner = 4602;

		// Token: 0x040045A9 RID: 17833
		public const short BirdieRattle = 4603;

		// Token: 0x040045AA RID: 17834
		public const short ExoticEasternChewToy = 4604;

		// Token: 0x040045AB RID: 17835
		public const short BedazzledNectar = 4605;

		// Token: 0x040045AC RID: 17836
		public const short MusicBoxJungleNight = 4606;

		// Token: 0x040045AD RID: 17837
		public const short StormTigerStaff = 4607;

		// Token: 0x040045AE RID: 17838
		public const short ChumBucket = 4608;

		// Token: 0x040045AF RID: 17839
		public const short GardenGnome = 4609;

		// Token: 0x040045B0 RID: 17840
		public const short KiteBoneSerpent = 4610;

		// Token: 0x040045B1 RID: 17841
		public const short KiteWorldFeeder = 4611;

		// Token: 0x040045B2 RID: 17842
		public const short KiteBunny = 4612;

		// Token: 0x040045B3 RID: 17843
		public const short KitePigron = 4613;

		// Token: 0x040045B4 RID: 17844
		public const short AppleJuice = 4614;

		// Token: 0x040045B5 RID: 17845
		public const short GrapeJuice = 4615;

		// Token: 0x040045B6 RID: 17846
		public const short Lemonade = 4616;

		// Token: 0x040045B7 RID: 17847
		public const short BananaDaiquiri = 4617;

		// Token: 0x040045B8 RID: 17848
		public const short PeachSangria = 4618;

		// Token: 0x040045B9 RID: 17849
		public const short PinaColada = 4619;

		// Token: 0x040045BA RID: 17850
		public const short TropicalSmoothie = 4620;

		// Token: 0x040045BB RID: 17851
		public const short BloodyMoscato = 4621;

		// Token: 0x040045BC RID: 17852
		public const short SmoothieofDarkness = 4622;

		// Token: 0x040045BD RID: 17853
		public const short PrismaticPunch = 4623;

		// Token: 0x040045BE RID: 17854
		public const short FruitJuice = 4624;

		// Token: 0x040045BF RID: 17855
		public const short FruitSalad = 4625;

		// Token: 0x040045C0 RID: 17856
		public const short AndrewSphinx = 4626;

		// Token: 0x040045C1 RID: 17857
		public const short WatchfulAntlion = 4627;

		// Token: 0x040045C2 RID: 17858
		public const short BurningSpirit = 4628;

		// Token: 0x040045C3 RID: 17859
		public const short JawsOfDeath = 4629;

		// Token: 0x040045C4 RID: 17860
		public const short TheSandsOfSlime = 4630;

		// Token: 0x040045C5 RID: 17861
		public const short SnakesIHateSnakes = 4631;

		// Token: 0x040045C6 RID: 17862
		public const short LifeAboveTheSand = 4632;

		// Token: 0x040045C7 RID: 17863
		public const short Oasis = 4633;

		// Token: 0x040045C8 RID: 17864
		public const short PrehistoryPreserved = 4634;

		// Token: 0x040045C9 RID: 17865
		public const short AncientTablet = 4635;

		// Token: 0x040045CA RID: 17866
		public const short Uluru = 4636;

		// Token: 0x040045CB RID: 17867
		public const short VisitingThePyramids = 4637;

		// Token: 0x040045CC RID: 17868
		public const short BandageBoy = 4638;

		// Token: 0x040045CD RID: 17869
		public const short DivineEye = 4639;

		// Token: 0x040045CE RID: 17870
		public const short AmethystStoneBlock = 4640;

		// Token: 0x040045CF RID: 17871
		public const short TopazStoneBlock = 4641;

		// Token: 0x040045D0 RID: 17872
		public const short SapphireStoneBlock = 4642;

		// Token: 0x040045D1 RID: 17873
		public const short EmeraldStoneBlock = 4643;

		// Token: 0x040045D2 RID: 17874
		public const short RubyStoneBlock = 4644;

		// Token: 0x040045D3 RID: 17875
		public const short DiamondStoneBlock = 4645;

		// Token: 0x040045D4 RID: 17876
		public const short AmberStoneBlock = 4646;

		// Token: 0x040045D5 RID: 17877
		public const short AmberStoneWallEcho = 4647;

		// Token: 0x040045D6 RID: 17878
		public const short KiteManEater = 4648;

		// Token: 0x040045D7 RID: 17879
		public const short KiteJellyfishBlue = 4649;

		// Token: 0x040045D8 RID: 17880
		public const short KiteJellyfishPink = 4650;

		// Token: 0x040045D9 RID: 17881
		public const short KiteShark = 4651;

		// Token: 0x040045DA RID: 17882
		public const short SuperHeroMask = 4652;

		// Token: 0x040045DB RID: 17883
		public const short SuperHeroCostume = 4653;

		// Token: 0x040045DC RID: 17884
		public const short SuperHeroTights = 4654;

		// Token: 0x040045DD RID: 17885
		public const short PinkFairyJar = 4655;

		// Token: 0x040045DE RID: 17886
		public const short GreenFairyJar = 4656;

		// Token: 0x040045DF RID: 17887
		public const short BlueFairyJar = 4657;

		// Token: 0x040045E0 RID: 17888
		public const short GolfPainting1 = 4658;

		// Token: 0x040045E1 RID: 17889
		public const short GolfPainting2 = 4659;

		// Token: 0x040045E2 RID: 17890
		public const short GolfPainting3 = 4660;

		// Token: 0x040045E3 RID: 17891
		public const short GolfPainting4 = 4661;

		// Token: 0x040045E4 RID: 17892
		public const short FogboundDye = 4662;

		// Token: 0x040045E5 RID: 17893
		public const short BloodbathDye = 4663;

		// Token: 0x040045E6 RID: 17894
		public const short PrettyPinkDressSkirt = 4664;

		// Token: 0x040045E7 RID: 17895
		public const short PrettyPinkDressPants = 4665;

		// Token: 0x040045E8 RID: 17896
		public const short PrettyPinkRibbon = 4666;

		// Token: 0x040045E9 RID: 17897
		public const short BambooFence = 4667;

		// Token: 0x040045EA RID: 17898
		public const short GlowPaint = 4668;

		// Token: 0x040045EB RID: 17899
		public const short KiteSandShark = 4669;

		// Token: 0x040045EC RID: 17900
		public const short KiteBunnyCorrupt = 4670;

		// Token: 0x040045ED RID: 17901
		public const short KiteBunnyCrimson = 4671;

		// Token: 0x040045EE RID: 17902
		public const short BlandWhip = 4672;

		// Token: 0x040045EF RID: 17903
		public const short DrumStick = 4673;

		// Token: 0x040045F0 RID: 17904
		public const short KiteGoldfish = 4674;

		// Token: 0x040045F1 RID: 17905
		public const short KiteAngryTrapper = 4675;

		// Token: 0x040045F2 RID: 17906
		public const short KiteKoi = 4676;

		// Token: 0x040045F3 RID: 17907
		public const short KiteCrawltipede = 4677;

		// Token: 0x040045F4 RID: 17908
		public const short SwordWhip = 4678;

		// Token: 0x040045F5 RID: 17909
		public const short MaceWhip = 4679;

		// Token: 0x040045F6 RID: 17910
		public const short ScytheWhip = 4680;

		// Token: 0x040045F7 RID: 17911
		public const short KiteSpectrum = 4681;

		// Token: 0x040045F8 RID: 17912
		public const short ReleaseDoves = 4682;

		// Token: 0x040045F9 RID: 17913
		public const short KiteWanderingEye = 4683;

		// Token: 0x040045FA RID: 17914
		public const short KiteUnicorn = 4684;

		// Token: 0x040045FB RID: 17915
		public const short UndertakerHat = 4685;

		// Token: 0x040045FC RID: 17916
		public const short UndertakerCoat = 4686;

		// Token: 0x040045FD RID: 17917
		public const short DandelionBanner = 4687;

		// Token: 0x040045FE RID: 17918
		public const short GnomeBanner = 4688;

		// Token: 0x040045FF RID: 17919
		public const short DesertCampfire = 4689;

		// Token: 0x04004600 RID: 17920
		public const short CoralCampfire = 4690;

		// Token: 0x04004601 RID: 17921
		public const short CorruptCampfire = 4691;

		// Token: 0x04004602 RID: 17922
		public const short CrimsonCampfire = 4692;

		// Token: 0x04004603 RID: 17923
		public const short HallowedCampfire = 4693;

		// Token: 0x04004604 RID: 17924
		public const short JungleCampfire = 4694;

		// Token: 0x04004605 RID: 17925
		public const short SoulBottleLight = 4695;

		// Token: 0x04004606 RID: 17926
		public const short SoulBottleNight = 4696;

		// Token: 0x04004607 RID: 17927
		public const short SoulBottleFlight = 4697;

		// Token: 0x04004608 RID: 17928
		public const short SoulBottleSight = 4698;

		// Token: 0x04004609 RID: 17929
		public const short SoulBottleMight = 4699;

		// Token: 0x0400460A RID: 17930
		public const short SoulBottleFright = 4700;

		// Token: 0x0400460B RID: 17931
		public const short MudBud = 4701;

		// Token: 0x0400460C RID: 17932
		public const short ReleaseLantern = 4702;

		// Token: 0x0400460D RID: 17933
		public const short QuadBarrelShotgun = 4703;

		// Token: 0x0400460E RID: 17934
		public const short FuneralHat = 4704;

		// Token: 0x0400460F RID: 17935
		public const short FuneralCoat = 4705;

		// Token: 0x04004610 RID: 17936
		public const short FuneralPants = 4706;

		// Token: 0x04004611 RID: 17937
		public const short TragicUmbrella = 4707;

		// Token: 0x04004612 RID: 17938
		public const short VictorianGothHat = 4708;

		// Token: 0x04004613 RID: 17939
		public const short VictorianGothDress = 4709;

		// Token: 0x04004614 RID: 17940
		public const short TatteredWoodSign = 4710;

		// Token: 0x04004615 RID: 17941
		public const short GravediggerShovel = 4711;

		// Token: 0x04004616 RID: 17942
		public const short DungeonDesertChest = 4712;

		// Token: 0x04004617 RID: 17943
		public const short Fake_DungeonDesertChest = 4713;

		// Token: 0x04004618 RID: 17944
		public const short DungeonDesertKey = 4714;

		// Token: 0x04004619 RID: 17945
		public const short SparkleGuitar = 4715;

		// Token: 0x0400461A RID: 17946
		public const short MolluskWhistle = 4716;

		// Token: 0x0400461B RID: 17947
		public const short BorealBeam = 4717;

		// Token: 0x0400461C RID: 17948
		public const short RichMahoganyBeam = 4718;

		// Token: 0x0400461D RID: 17949
		public const short GraniteColumn = 4719;

		// Token: 0x0400461E RID: 17950
		public const short SandstoneColumn = 4720;

		// Token: 0x0400461F RID: 17951
		public const short MushroomBeam = 4721;

		// Token: 0x04004620 RID: 17952
		public const short FirstFractal = 4722;

		// Token: 0x04004621 RID: 17953
		public const short Nevermore = 4723;

		// Token: 0x04004622 RID: 17954
		public const short Reborn = 4724;

		// Token: 0x04004623 RID: 17955
		public const short Graveyard = 4725;

		// Token: 0x04004624 RID: 17956
		public const short GhostManifestation = 4726;

		// Token: 0x04004625 RID: 17957
		public const short WickedUndead = 4727;

		// Token: 0x04004626 RID: 17958
		public const short BloodyGoblet = 4728;

		// Token: 0x04004627 RID: 17959
		public const short StillLife = 4729;

		// Token: 0x04004628 RID: 17960
		public const short GhostarsWings = 4730;

		// Token: 0x04004629 RID: 17961
		public const short TerraToilet = 4731;

		// Token: 0x0400462A RID: 17962
		public const short GhostarSkullPin = 4732;

		// Token: 0x0400462B RID: 17963
		public const short GhostarShirt = 4733;

		// Token: 0x0400462C RID: 17964
		public const short GhostarPants = 4734;

		// Token: 0x0400462D RID: 17965
		public const short BallOfFuseWire = 4735;

		// Token: 0x0400462E RID: 17966
		public const short FullMoonSqueakyToy = 4736;

		// Token: 0x0400462F RID: 17967
		public const short OrnateShadowKey = 4737;

		// Token: 0x04004630 RID: 17968
		public const short DrManFlyMask = 4738;

		// Token: 0x04004631 RID: 17969
		public const short DrManFlyLabCoat = 4739;

		// Token: 0x04004632 RID: 17970
		public const short ButcherMask = 4740;

		// Token: 0x04004633 RID: 17971
		public const short ButcherApron = 4741;

		// Token: 0x04004634 RID: 17972
		public const short ButcherPants = 4742;

		// Token: 0x04004635 RID: 17973
		public const short Football = 4743;

		// Token: 0x04004636 RID: 17974
		public const short HunterCloak = 4744;

		// Token: 0x04004637 RID: 17975
		public const short CoffinMinecart = 4745;

		// Token: 0x04004638 RID: 17976
		public const short SafemanWings = 4746;

		// Token: 0x04004639 RID: 17977
		public const short SafemanSunHair = 4747;

		// Token: 0x0400463A RID: 17978
		public const short SafemanSunDress = 4748;

		// Token: 0x0400463B RID: 17979
		public const short SafemanDressLeggings = 4749;

		// Token: 0x0400463C RID: 17980
		public const short FoodBarbarianWings = 4750;

		// Token: 0x0400463D RID: 17981
		public const short FoodBarbarianHelm = 4751;

		// Token: 0x0400463E RID: 17982
		public const short FoodBarbarianArmor = 4752;

		// Token: 0x0400463F RID: 17983
		public const short FoodBarbarianGreaves = 4753;

		// Token: 0x04004640 RID: 17984
		public const short GroxTheGreatWings = 4754;

		// Token: 0x04004641 RID: 17985
		public const short GroxTheGreatHelm = 4755;

		// Token: 0x04004642 RID: 17986
		public const short GroxTheGreatArmor = 4756;

		// Token: 0x04004643 RID: 17987
		public const short GroxTheGreatGreaves = 4757;

		// Token: 0x04004644 RID: 17988
		public const short Smolstar = 4758;

		// Token: 0x04004645 RID: 17989
		public const short SquirrelHook = 4759;

		// Token: 0x04004646 RID: 17990
		public const short BouncingShield = 4760;

		// Token: 0x04004647 RID: 17991
		public const short RockGolemHead = 4761;

		// Token: 0x04004648 RID: 17992
		public const short CritterShampoo = 4762;

		// Token: 0x04004649 RID: 17993
		public const short DiggingMoleMinecart = 4763;

		// Token: 0x0400464A RID: 17994
		public const short Shroomerang = 4764;

		// Token: 0x0400464B RID: 17995
		public const short TreeGlobe = 4765;

		// Token: 0x0400464C RID: 17996
		public const short WorldGlobe = 4766;

		// Token: 0x0400464D RID: 17997
		public const short DontHurtCrittersBook = 4767;

		// Token: 0x0400464E RID: 17998
		public const short DogEars = 4768;

		// Token: 0x0400464F RID: 17999
		public const short DogTail = 4769;

		// Token: 0x04004650 RID: 18000
		public const short FoxEars = 4770;

		// Token: 0x04004651 RID: 18001
		public const short FoxTail = 4771;

		// Token: 0x04004652 RID: 18002
		public const short LizardEars = 4772;

		// Token: 0x04004653 RID: 18003
		public const short LizardTail = 4773;

		// Token: 0x04004654 RID: 18004
		public const short PandaEars = 4774;

		// Token: 0x04004655 RID: 18005
		public const short BunnyTail = 4775;

		// Token: 0x04004656 RID: 18006
		public const short FairyGlowstick = 4776;

		// Token: 0x04004657 RID: 18007
		public const short LightningCarrot = 4777;

		// Token: 0x04004658 RID: 18008
		public const short HallowBossDye = 4778;

		// Token: 0x04004659 RID: 18009
		public const short MushroomHat = 4779;

		// Token: 0x0400465A RID: 18010
		public const short MushroomVest = 4780;

		// Token: 0x0400465B RID: 18011
		public const short MushroomPants = 4781;

		// Token: 0x0400465C RID: 18012
		public const short FairyQueenBossBag = 4782;

		// Token: 0x0400465D RID: 18013
		public const short FairyQueenTrophy = 4783;

		// Token: 0x0400465E RID: 18014
		public const short FairyQueenMask = 4784;

		// Token: 0x0400465F RID: 18015
		public const short PaintedHorseSaddle = 4785;

		// Token: 0x04004660 RID: 18016
		public const short MajesticHorseSaddle = 4786;

		// Token: 0x04004661 RID: 18017
		public const short DarkHorseSaddle = 4787;

		// Token: 0x04004662 RID: 18018
		public const short JoustingLance = 4788;

		// Token: 0x04004663 RID: 18019
		public const short ShadowJoustingLance = 4789;

		// Token: 0x04004664 RID: 18020
		public const short HallowJoustingLance = 4790;

		// Token: 0x04004665 RID: 18021
		public const short PogoStick = 4791;

		// Token: 0x04004666 RID: 18022
		public const short PirateShipMountItem = 4792;

		// Token: 0x04004667 RID: 18023
		public const short SpookyWoodMountItem = 4793;

		// Token: 0x04004668 RID: 18024
		public const short SantankMountItem = 4794;

		// Token: 0x04004669 RID: 18025
		public const short WallOfFleshGoatMountItem = 4795;

		// Token: 0x0400466A RID: 18026
		public const short DarkMageBookMountItem = 4796;

		// Token: 0x0400466B RID: 18027
		public const short KingSlimePetItem = 4797;

		// Token: 0x0400466C RID: 18028
		public const short EyeOfCthulhuPetItem = 4798;

		// Token: 0x0400466D RID: 18029
		public const short EaterOfWorldsPetItem = 4799;

		// Token: 0x0400466E RID: 18030
		public const short BrainOfCthulhuPetItem = 4800;

		// Token: 0x0400466F RID: 18031
		public const short SkeletronPetItem = 4801;

		// Token: 0x04004670 RID: 18032
		public const short QueenBeePetItem = 4802;

		// Token: 0x04004671 RID: 18033
		public const short DestroyerPetItem = 4803;

		// Token: 0x04004672 RID: 18034
		public const short TwinsPetItem = 4804;

		// Token: 0x04004673 RID: 18035
		public const short SkeletronPrimePetItem = 4805;

		// Token: 0x04004674 RID: 18036
		public const short PlanteraPetItem = 4806;

		// Token: 0x04004675 RID: 18037
		public const short GolemPetItem = 4807;

		// Token: 0x04004676 RID: 18038
		public const short DukeFishronPetItem = 4808;

		// Token: 0x04004677 RID: 18039
		public const short LunaticCultistPetItem = 4809;

		// Token: 0x04004678 RID: 18040
		public const short MoonLordPetItem = 4810;

		// Token: 0x04004679 RID: 18041
		public const short FairyQueenPetItem = 4811;

		// Token: 0x0400467A RID: 18042
		public const short PumpkingPetItem = 4812;

		// Token: 0x0400467B RID: 18043
		public const short EverscreamPetItem = 4813;

		// Token: 0x0400467C RID: 18044
		public const short IceQueenPetItem = 4814;

		// Token: 0x0400467D RID: 18045
		public const short MartianPetItem = 4815;

		// Token: 0x0400467E RID: 18046
		public const short DD2OgrePetItem = 4816;

		// Token: 0x0400467F RID: 18047
		public const short DD2BetsyPetItem = 4817;

		// Token: 0x04004680 RID: 18048
		public const short CombatWrench = 4818;

		// Token: 0x04004681 RID: 18049
		public const short DemonConch = 4819;

		// Token: 0x04004682 RID: 18050
		public const short BottomlessLavaBucket = 4820;

		// Token: 0x04004683 RID: 18051
		public const short FireproofBugNet = 4821;

		// Token: 0x04004684 RID: 18052
		public const short FlameWakerBoots = 4822;

		// Token: 0x04004685 RID: 18053
		public const short RainbowWings = 4823;

		// Token: 0x04004686 RID: 18054
		public const short WetBomb = 4824;

		// Token: 0x04004687 RID: 18055
		public const short LavaBomb = 4825;

		// Token: 0x04004688 RID: 18056
		public const short HoneyBomb = 4826;

		// Token: 0x04004689 RID: 18057
		public const short DryBomb = 4827;

		// Token: 0x0400468A RID: 18058
		public const short SuperheatedBlood = 4828;

		// Token: 0x0400468B RID: 18059
		public const short LicenseCat = 4829;

		// Token: 0x0400468C RID: 18060
		public const short LicenseDog = 4830;

		// Token: 0x0400468D RID: 18061
		public const short GemSquirrelAmethyst = 4831;

		// Token: 0x0400468E RID: 18062
		public const short GemSquirrelTopaz = 4832;

		// Token: 0x0400468F RID: 18063
		public const short GemSquirrelSapphire = 4833;

		// Token: 0x04004690 RID: 18064
		public const short GemSquirrelEmerald = 4834;

		// Token: 0x04004691 RID: 18065
		public const short GemSquirrelRuby = 4835;

		// Token: 0x04004692 RID: 18066
		public const short GemSquirrelDiamond = 4836;

		// Token: 0x04004693 RID: 18067
		public const short GemSquirrelAmber = 4837;

		// Token: 0x04004694 RID: 18068
		public const short GemBunnyAmethyst = 4838;

		// Token: 0x04004695 RID: 18069
		public const short GemBunnyTopaz = 4839;

		// Token: 0x04004696 RID: 18070
		public const short GemBunnySapphire = 4840;

		// Token: 0x04004697 RID: 18071
		public const short GemBunnyEmerald = 4841;

		// Token: 0x04004698 RID: 18072
		public const short GemBunnyRuby = 4842;

		// Token: 0x04004699 RID: 18073
		public const short GemBunnyDiamond = 4843;

		// Token: 0x0400469A RID: 18074
		public const short GemBunnyAmber = 4844;

		// Token: 0x0400469B RID: 18075
		public const short HellButterfly = 4845;

		// Token: 0x0400469C RID: 18076
		public const short HellButterflyJar = 4846;

		// Token: 0x0400469D RID: 18077
		public const short Lavafly = 4847;

		// Token: 0x0400469E RID: 18078
		public const short LavaflyinaBottle = 4848;

		// Token: 0x0400469F RID: 18079
		public const short MagmaSnail = 4849;

		// Token: 0x040046A0 RID: 18080
		public const short MagmaSnailCage = 4850;

		// Token: 0x040046A1 RID: 18081
		public const short GemTreeTopazSeed = 4851;

		// Token: 0x040046A2 RID: 18082
		public const short GemTreeAmethystSeed = 4852;

		// Token: 0x040046A3 RID: 18083
		public const short GemTreeSapphireSeed = 4853;

		// Token: 0x040046A4 RID: 18084
		public const short GemTreeEmeraldSeed = 4854;

		// Token: 0x040046A5 RID: 18085
		public const short GemTreeRubySeed = 4855;

		// Token: 0x040046A6 RID: 18086
		public const short GemTreeDiamondSeed = 4856;

		// Token: 0x040046A7 RID: 18087
		public const short GemTreeAmberSeed = 4857;

		// Token: 0x040046A8 RID: 18088
		public const short PotSuspended = 4858;

		// Token: 0x040046A9 RID: 18089
		public const short PotSuspendedDaybloom = 4859;

		// Token: 0x040046AA RID: 18090
		public const short PotSuspendedMoonglow = 4860;

		// Token: 0x040046AB RID: 18091
		public const short PotSuspendedWaterleaf = 4861;

		// Token: 0x040046AC RID: 18092
		public const short PotSuspendedShiverthorn = 4862;

		// Token: 0x040046AD RID: 18093
		public const short PotSuspendedBlinkroot = 4863;

		// Token: 0x040046AE RID: 18094
		public const short PotSuspendedDeathweedCorrupt = 4864;

		// Token: 0x040046AF RID: 18095
		public const short PotSuspendedDeathweedCrimson = 4865;

		// Token: 0x040046B0 RID: 18096
		public const short PotSuspendedFireblossom = 4866;

		// Token: 0x040046B1 RID: 18097
		public const short BrazierSuspended = 4867;

		// Token: 0x040046B2 RID: 18098
		public const short VolcanoSmall = 4868;

		// Token: 0x040046B3 RID: 18099
		public const short VolcanoLarge = 4869;

		// Token: 0x040046B4 RID: 18100
		public const short PotionOfReturn = 4870;

		// Token: 0x040046B5 RID: 18101
		public const short VanityTreeSakuraSeed = 4871;

		// Token: 0x040046B6 RID: 18102
		public const short LavaAbsorbantSponge = 4872;

		// Token: 0x040046B7 RID: 18103
		public const short HallowedHood = 4873;

		// Token: 0x040046B8 RID: 18104
		public const short HellfireTreads = 4874;

		// Token: 0x040046B9 RID: 18105
		public const short TeleportationPylonJungle = 4875;

		// Token: 0x040046BA RID: 18106
		public const short TeleportationPylonPurity = 4876;

		// Token: 0x040046BB RID: 18107
		public const short LavaCrate = 4877;

		// Token: 0x040046BC RID: 18108
		public const short LavaCrateHard = 4878;

		// Token: 0x040046BD RID: 18109
		public const short ObsidianLockbox = 4879;

		// Token: 0x040046BE RID: 18110
		public const short LavaFishbowl = 4880;

		// Token: 0x040046BF RID: 18111
		public const short LavaFishingHook = 4881;

		// Token: 0x040046C0 RID: 18112
		public const short AmethystBunnyCage = 4882;

		// Token: 0x040046C1 RID: 18113
		public const short TopazBunnyCage = 4883;

		// Token: 0x040046C2 RID: 18114
		public const short SapphireBunnyCage = 4884;

		// Token: 0x040046C3 RID: 18115
		public const short EmeraldBunnyCage = 4885;

		// Token: 0x040046C4 RID: 18116
		public const short RubyBunnyCage = 4886;

		// Token: 0x040046C5 RID: 18117
		public const short DiamondBunnyCage = 4887;

		// Token: 0x040046C6 RID: 18118
		public const short AmberBunnyCage = 4888;

		// Token: 0x040046C7 RID: 18119
		public const short AmethystSquirrelCage = 4889;

		// Token: 0x040046C8 RID: 18120
		public const short TopazSquirrelCage = 4890;

		// Token: 0x040046C9 RID: 18121
		public const short SapphireSquirrelCage = 4891;

		// Token: 0x040046CA RID: 18122
		public const short EmeraldSquirrelCage = 4892;

		// Token: 0x040046CB RID: 18123
		public const short RubySquirrelCage = 4893;

		// Token: 0x040046CC RID: 18124
		public const short DiamondSquirrelCage = 4894;

		// Token: 0x040046CD RID: 18125
		public const short AmberSquirrelCage = 4895;

		// Token: 0x040046CE RID: 18126
		public const short AncientHallowedMask = 4896;

		// Token: 0x040046CF RID: 18127
		public const short AncientHallowedHelmet = 4897;

		// Token: 0x040046D0 RID: 18128
		public const short AncientHallowedHeadgear = 4898;

		// Token: 0x040046D1 RID: 18129
		public const short AncientHallowedHood = 4899;

		// Token: 0x040046D2 RID: 18130
		public const short AncientHallowedPlateMail = 4900;

		// Token: 0x040046D3 RID: 18131
		public const short AncientHallowedGreaves = 4901;

		// Token: 0x040046D4 RID: 18132
		public const short PottedLavaPlantPalm = 4902;

		// Token: 0x040046D5 RID: 18133
		public const short PottedLavaPlantBush = 4903;

		// Token: 0x040046D6 RID: 18134
		public const short PottedLavaPlantBramble = 4904;

		// Token: 0x040046D7 RID: 18135
		public const short PottedLavaPlantBulb = 4905;

		// Token: 0x040046D8 RID: 18136
		public const short PottedLavaPlantTendrils = 4906;

		// Token: 0x040046D9 RID: 18137
		public const short VanityTreeYellowWillowSeed = 4907;

		// Token: 0x040046DA RID: 18138
		public const short DirtBomb = 4908;

		// Token: 0x040046DB RID: 18139
		public const short DirtStickyBomb = 4909;

		// Token: 0x040046DC RID: 18140
		public const short LicenseBunny = 4910;

		// Token: 0x040046DD RID: 18141
		public const short CoolWhip = 4911;

		// Token: 0x040046DE RID: 18142
		public const short FireWhip = 4912;

		// Token: 0x040046DF RID: 18143
		public const short ThornWhip = 4913;

		// Token: 0x040046E0 RID: 18144
		public const short RainbowWhip = 4914;

		// Token: 0x040046E1 RID: 18145
		public const short TungstenBullet = 4915;

		// Token: 0x040046E2 RID: 18146
		public const short TeleportationPylonHallow = 4916;

		// Token: 0x040046E3 RID: 18147
		public const short TeleportationPylonUnderground = 4917;

		// Token: 0x040046E4 RID: 18148
		public const short TeleportationPylonOcean = 4918;

		// Token: 0x040046E5 RID: 18149
		public const short TeleportationPylonDesert = 4919;

		// Token: 0x040046E6 RID: 18150
		public const short TeleportationPylonSnow = 4920;

		// Token: 0x040046E7 RID: 18151
		public const short TeleportationPylonMushroom = 4921;

		// Token: 0x040046E8 RID: 18152
		public const short CavernFountain = 4922;

		// Token: 0x040046E9 RID: 18153
		public const short PiercingStarlight = 4923;

		// Token: 0x040046EA RID: 18154
		public const short EyeofCthulhuMasterTrophy = 4924;

		// Token: 0x040046EB RID: 18155
		public const short EaterofWorldsMasterTrophy = 4925;

		// Token: 0x040046EC RID: 18156
		public const short BrainofCthulhuMasterTrophy = 4926;

		// Token: 0x040046ED RID: 18157
		public const short SkeletronMasterTrophy = 4927;

		// Token: 0x040046EE RID: 18158
		public const short QueenBeeMasterTrophy = 4928;

		// Token: 0x040046EF RID: 18159
		public const short KingSlimeMasterTrophy = 4929;

		// Token: 0x040046F0 RID: 18160
		public const short WallofFleshMasterTrophy = 4930;

		// Token: 0x040046F1 RID: 18161
		public const short TwinsMasterTrophy = 4931;

		// Token: 0x040046F2 RID: 18162
		public const short DestroyerMasterTrophy = 4932;

		// Token: 0x040046F3 RID: 18163
		public const short SkeletronPrimeMasterTrophy = 4933;

		// Token: 0x040046F4 RID: 18164
		public const short PlanteraMasterTrophy = 4934;

		// Token: 0x040046F5 RID: 18165
		public const short GolemMasterTrophy = 4935;

		// Token: 0x040046F6 RID: 18166
		public const short DukeFishronMasterTrophy = 4936;

		// Token: 0x040046F7 RID: 18167
		public const short LunaticCultistMasterTrophy = 4937;

		// Token: 0x040046F8 RID: 18168
		public const short MoonLordMasterTrophy = 4938;

		// Token: 0x040046F9 RID: 18169
		public const short UFOMasterTrophy = 4939;

		// Token: 0x040046FA RID: 18170
		public const short FlyingDutchmanMasterTrophy = 4940;

		// Token: 0x040046FB RID: 18171
		public const short MourningWoodMasterTrophy = 4941;

		// Token: 0x040046FC RID: 18172
		public const short PumpkingMasterTrophy = 4942;

		// Token: 0x040046FD RID: 18173
		public const short IceQueenMasterTrophy = 4943;

		// Token: 0x040046FE RID: 18174
		public const short EverscreamMasterTrophy = 4944;

		// Token: 0x040046FF RID: 18175
		public const short SantankMasterTrophy = 4945;

		// Token: 0x04004700 RID: 18176
		public const short DarkMageMasterTrophy = 4946;

		// Token: 0x04004701 RID: 18177
		public const short OgreMasterTrophy = 4947;

		// Token: 0x04004702 RID: 18178
		public const short BetsyMasterTrophy = 4948;

		// Token: 0x04004703 RID: 18179
		public const short FairyQueenMasterTrophy = 4949;

		// Token: 0x04004704 RID: 18180
		public const short QueenSlimeMasterTrophy = 4950;

		// Token: 0x04004705 RID: 18181
		public const short TeleportationPylonVictory = 4951;

		// Token: 0x04004706 RID: 18182
		public const short FairyQueenMagicItem = 4952;

		// Token: 0x04004707 RID: 18183
		public const short FairyQueenRangedItem = 4953;

		// Token: 0x04004708 RID: 18184
		public const short LongRainbowTrailWings = 4954;

		// Token: 0x04004709 RID: 18185
		public const short RabbitOrder = 4955;

		// Token: 0x0400470A RID: 18186
		public const short Zenith = 4956;

		// Token: 0x0400470B RID: 18187
		public const short QueenSlimeBossBag = 4957;

		// Token: 0x0400470C RID: 18188
		public const short QueenSlimeTrophy = 4958;

		// Token: 0x0400470D RID: 18189
		public const short QueenSlimeMask = 4959;

		// Token: 0x0400470E RID: 18190
		public const short QueenSlimePetItem = 4960;

		// Token: 0x0400470F RID: 18191
		public const short EmpressButterfly = 4961;

		// Token: 0x04004710 RID: 18192
		public const short AccentSlab = 4962;

		// Token: 0x04004711 RID: 18193
		public const short TruffleWormCage = 4963;

		// Token: 0x04004712 RID: 18194
		public const short EmpressButterflyJar = 4964;

		// Token: 0x04004713 RID: 18195
		public const short RockGolemBanner = 4965;

		// Token: 0x04004714 RID: 18196
		public const short BloodMummyBanner = 4966;

		// Token: 0x04004715 RID: 18197
		public const short SporeSkeletonBanner = 4967;

		// Token: 0x04004716 RID: 18198
		public const short SporeBatBanner = 4968;

		// Token: 0x04004717 RID: 18199
		public const short LarvaeAntlionBanner = 4969;

		// Token: 0x04004718 RID: 18200
		public const short CrimsonBunnyBanner = 4970;

		// Token: 0x04004719 RID: 18201
		public const short CrimsonGoldfishBanner = 4971;

		// Token: 0x0400471A RID: 18202
		public const short CrimsonPenguinBanner = 4972;

		// Token: 0x0400471B RID: 18203
		public const short BigMimicCorruptionBanner = 4973;

		// Token: 0x0400471C RID: 18204
		public const short BigMimicCrimsonBanner = 4974;

		// Token: 0x0400471D RID: 18205
		public const short BigMimicHallowBanner = 4975;

		// Token: 0x0400471E RID: 18206
		public const short MossHornetBanner = 4976;

		// Token: 0x0400471F RID: 18207
		public const short WanderingEyeBanner = 4977;

		// Token: 0x04004720 RID: 18208
		public const short CreativeWings = 4978;

		// Token: 0x04004721 RID: 18209
		public const short MusicBoxQueenSlime = 4979;

		// Token: 0x04004722 RID: 18210
		public const short QueenSlimeHook = 4980;

		// Token: 0x04004723 RID: 18211
		public const short QueenSlimeMountSaddle = 4981;

		// Token: 0x04004724 RID: 18212
		public const short CrystalNinjaHelmet = 4982;

		// Token: 0x04004725 RID: 18213
		public const short CrystalNinjaChestplate = 4983;

		// Token: 0x04004726 RID: 18214
		public const short CrystalNinjaLeggings = 4984;

		// Token: 0x04004727 RID: 18215
		public const short MusicBoxEmpressOfLight = 4985;

		// Token: 0x04004728 RID: 18216
		public const short GelBalloon = 4986;

		// Token: 0x04004729 RID: 18217
		public const short VolatileGelatin = 4987;

		// Token: 0x0400472A RID: 18218
		public const short QueenSlimeCrystal = 4988;

		// Token: 0x0400472B RID: 18219
		public const short EmpressFlightBooster = 4989;

		// Token: 0x0400472C RID: 18220
		public const short MusicBoxDukeFishron = 4990;

		// Token: 0x0400472D RID: 18221
		public const short MusicBoxMorningRain = 4991;

		// Token: 0x0400472E RID: 18222
		public const short MusicBoxConsoleTitle = 4992;

		// Token: 0x0400472F RID: 18223
		public const short ChippysCouch = 4993;

		// Token: 0x04004730 RID: 18224
		public const short GraduationCapBlue = 4994;

		// Token: 0x04004731 RID: 18225
		public const short GraduationCapMaroon = 4995;

		// Token: 0x04004732 RID: 18226
		public const short GraduationCapBlack = 4996;

		// Token: 0x04004733 RID: 18227
		public const short GraduationGownBlue = 4997;

		// Token: 0x04004734 RID: 18228
		public const short GraduationGownMaroon = 4998;

		// Token: 0x04004735 RID: 18229
		public const short GraduationGownBlack = 4999;

		// Token: 0x04004736 RID: 18230
		public const short TerrasparkBoots = 5000;

		// Token: 0x04004737 RID: 18231
		public const short MoonLordLegs = 5001;

		// Token: 0x04004738 RID: 18232
		public const short OceanCrate = 5002;

		// Token: 0x04004739 RID: 18233
		public const short OceanCrateHard = 5003;

		// Token: 0x0400473A RID: 18234
		public const short BadgersHat = 5004;

		// Token: 0x0400473B RID: 18235
		public const short EmpressBlade = 5005;

		// Token: 0x0400473C RID: 18236
		public const short MusicBoxUndergroundDesert = 5006;

		// Token: 0x0400473D RID: 18237
		public const short DeadMansSweater = 5007;

		// Token: 0x0400473E RID: 18238
		public const short TeaKettle = 5008;

		// Token: 0x0400473F RID: 18239
		public const short Teacup = 5009;

		// Token: 0x04004740 RID: 18240
		public const short TreasureMagnet = 5010;

		// Token: 0x04004741 RID: 18241
		public const short Mace = 5011;

		// Token: 0x04004742 RID: 18242
		public const short FlamingMace = 5012;

		// Token: 0x04004743 RID: 18243
		public const short SleepingIcon = 5013;

		// Token: 0x04004744 RID: 18244
		public const short MusicBoxOWRain = 5014;

		// Token: 0x04004745 RID: 18245
		public const short MusicBoxOWDay = 5015;

		// Token: 0x04004746 RID: 18246
		public const short MusicBoxOWNight = 5016;

		// Token: 0x04004747 RID: 18247
		public const short MusicBoxOWUnderground = 5017;

		// Token: 0x04004748 RID: 18248
		public const short MusicBoxOWDesert = 5018;

		// Token: 0x04004749 RID: 18249
		public const short MusicBoxOWOcean = 5019;

		// Token: 0x0400474A RID: 18250
		public const short MusicBoxOWMushroom = 5020;

		// Token: 0x0400474B RID: 18251
		public const short MusicBoxOWDungeon = 5021;

		// Token: 0x0400474C RID: 18252
		public const short MusicBoxOWSpace = 5022;

		// Token: 0x0400474D RID: 18253
		public const short MusicBoxOWUnderworld = 5023;

		// Token: 0x0400474E RID: 18254
		public const short MusicBoxOWSnow = 5024;

		// Token: 0x0400474F RID: 18255
		public const short MusicBoxOWCorruption = 5025;

		// Token: 0x04004750 RID: 18256
		public const short MusicBoxOWUndergroundCorruption = 5026;

		// Token: 0x04004751 RID: 18257
		public const short MusicBoxOWCrimson = 5027;

		// Token: 0x04004752 RID: 18258
		public const short MusicBoxOWUndergroundCrimson = 5028;

		// Token: 0x04004753 RID: 18259
		public const short MusicBoxOWUndergroundSnow = 5029;

		// Token: 0x04004754 RID: 18260
		public const short MusicBoxOWUndergroundHallow = 5030;

		// Token: 0x04004755 RID: 18261
		public const short MusicBoxOWBloodMoon = 5031;

		// Token: 0x04004756 RID: 18262
		public const short MusicBoxOWBoss2 = 5032;

		// Token: 0x04004757 RID: 18263
		public const short MusicBoxOWBoss1 = 5033;

		// Token: 0x04004758 RID: 18264
		public const short MusicBoxOWInvasion = 5034;

		// Token: 0x04004759 RID: 18265
		public const short MusicBoxOWTowers = 5035;

		// Token: 0x0400475A RID: 18266
		public const short MusicBoxOWMoonLord = 5036;

		// Token: 0x0400475B RID: 18267
		public const short MusicBoxOWPlantera = 5037;

		// Token: 0x0400475C RID: 18268
		public const short MusicBoxOWJungle = 5038;

		// Token: 0x0400475D RID: 18269
		public const short MusicBoxOWWallOfFlesh = 5039;

		// Token: 0x0400475E RID: 18270
		public const short MusicBoxOWHallow = 5040;

		// Token: 0x0400475F RID: 18271
		public const short MilkCarton = 5041;

		// Token: 0x04004760 RID: 18272
		public const short CoffeeCup = 5042;

		// Token: 0x04004761 RID: 18273
		public const short TorchGodsFavor = 5043;

		// Token: 0x04004762 RID: 18274
		public const short MusicBoxCredits = 5044;

		// Token: 0x04004763 RID: 18275
		public const short PlaguebringerHelmet = 5045;

		// Token: 0x04004764 RID: 18276
		public const short PlaguebringerChestplate = 5046;

		// Token: 0x04004765 RID: 18277
		public const short PlaguebringerGreaves = 5047;

		// Token: 0x04004766 RID: 18278
		public const short RoninHat = 5048;

		// Token: 0x04004767 RID: 18279
		public const short RoninShirt = 5049;

		// Token: 0x04004768 RID: 18280
		public const short RoninPants = 5050;

		// Token: 0x04004769 RID: 18281
		public const short TimelessTravelerHood = 5051;

		// Token: 0x0400476A RID: 18282
		public const short TimelessTravelerRobe = 5052;

		// Token: 0x0400476B RID: 18283
		public const short TimelessTravelerBottom = 5053;

		// Token: 0x0400476C RID: 18284
		public const short FloretProtectorHelmet = 5054;

		// Token: 0x0400476D RID: 18285
		public const short FloretProtectorChestplate = 5055;

		// Token: 0x0400476E RID: 18286
		public const short FloretProtectorLegs = 5056;

		// Token: 0x0400476F RID: 18287
		public const short CapricornMask = 5057;

		// Token: 0x04004770 RID: 18288
		public const short CapricornChestplate = 5058;

		// Token: 0x04004771 RID: 18289
		public const short CapricornLegs = 5059;

		// Token: 0x04004772 RID: 18290
		public const short CapricornTail = 5060;

		// Token: 0x04004773 RID: 18291
		public const short TVHeadMask = 5061;

		// Token: 0x04004774 RID: 18292
		public const short TVHeadSuit = 5062;

		// Token: 0x04004775 RID: 18293
		public const short TVHeadPants = 5063;

		// Token: 0x04004776 RID: 18294
		public const short LavaproofTackleBag = 5064;

		// Token: 0x04004777 RID: 18295
		public const short PrincessWeapon = 5065;

		// Token: 0x04004778 RID: 18296
		public const short BeeHive = 5066;

		// Token: 0x04004779 RID: 18297
		public const short AntlionEggs = 5067;

		// Token: 0x0400477A RID: 18298
		public const short FlinxFurCoat = 5068;

		// Token: 0x0400477B RID: 18299
		public const short FlinxStaff = 5069;

		// Token: 0x0400477C RID: 18300
		public const short FlinxFur = 5070;

		// Token: 0x0400477D RID: 18301
		public const short RoyalTiara = 5071;

		// Token: 0x0400477E RID: 18302
		public const short RoyalDressTop = 5072;

		// Token: 0x0400477F RID: 18303
		public const short RoyalDressBottom = 5073;

		// Token: 0x04004780 RID: 18304
		public const short BoneWhip = 5074;

		// Token: 0x04004781 RID: 18305
		public const short RainbowCursor = 5075;

		// Token: 0x04004782 RID: 18306
		public const short RoyalScepter = 5076;

		// Token: 0x04004783 RID: 18307
		public const short GlassSlipper = 5077;

		// Token: 0x04004784 RID: 18308
		public const short PrinceUniform = 5078;

		// Token: 0x04004785 RID: 18309
		public const short PrincePants = 5079;

		// Token: 0x04004786 RID: 18310
		public const short PrinceCape = 5080;

		// Token: 0x04004787 RID: 18311
		public const short PottedCrystalPlantFern = 5081;

		// Token: 0x04004788 RID: 18312
		public const short PottedCrystalPlantSpiral = 5082;

		// Token: 0x04004789 RID: 18313
		public const short PottedCrystalPlantTeardrop = 5083;

		// Token: 0x0400478A RID: 18314
		public const short PottedCrystalPlantTree = 5084;

		// Token: 0x0400478B RID: 18315
		public const short Princess64 = 5085;

		// Token: 0x0400478C RID: 18316
		public const short PaintingOfALass = 5086;

		// Token: 0x0400478D RID: 18317
		public const short DarkSideHallow = 5087;

		// Token: 0x0400478E RID: 18318
		public const short BerniePetItem = 5088;

		// Token: 0x0400478F RID: 18319
		public const short GlommerPetItem = 5089;

		// Token: 0x04004790 RID: 18320
		public const short DeerclopsPetItem = 5090;

		// Token: 0x04004791 RID: 18321
		public const short PigPetItem = 5091;

		// Token: 0x04004792 RID: 18322
		public const short MonsterLasagna = 5092;

		// Token: 0x04004793 RID: 18323
		public const short FroggleBunwich = 5093;

		// Token: 0x04004794 RID: 18324
		public const short TentacleSpike = 5094;

		// Token: 0x04004795 RID: 18325
		public const short LucyTheAxe = 5095;

		// Token: 0x04004796 RID: 18326
		public const short HamBat = 5096;

		// Token: 0x04004797 RID: 18327
		public const short BatBat = 5097;

		// Token: 0x04004798 RID: 18328
		public const short ChesterPetItem = 5098;

		// Token: 0x04004799 RID: 18329
		public const short GarlandHat = 5099;

		// Token: 0x0400479A RID: 18330
		public const short BoneHelm = 5100;

		// Token: 0x0400479B RID: 18331
		public const short Eyebrella = 5101;

		// Token: 0x0400479C RID: 18332
		public const short WilsonShirt = 5102;

		// Token: 0x0400479D RID: 18333
		public const short WilsonPants = 5103;

		// Token: 0x0400479E RID: 18334
		public const short WilsonBeardShort = 5104;

		// Token: 0x0400479F RID: 18335
		public const short WilsonBeardLong = 5105;

		// Token: 0x040047A0 RID: 18336
		public const short WilsonBeardMagnificent = 5106;

		// Token: 0x040047A1 RID: 18337
		public const short Magiluminescence = 5107;

		// Token: 0x040047A2 RID: 18338
		public const short DeerclopsTrophy = 5108;

		// Token: 0x040047A3 RID: 18339
		public const short DeerclopsMask = 5109;

		// Token: 0x040047A4 RID: 18340
		public const short DeerclopsMasterTrophy = 5110;

		// Token: 0x040047A5 RID: 18341
		public const short DeerclopsBossBag = 5111;

		// Token: 0x040047A6 RID: 18342
		public const short MusicBoxDeerclops = 5112;

		// Token: 0x040047A7 RID: 18343
		public const short DontStarveShaderItem = 5113;

		// Token: 0x040047A8 RID: 18344
		public const short AbigailsFlower = 5114;

		// Token: 0x040047A9 RID: 18345
		public const short WillowShirt = 5115;

		// Token: 0x040047AA RID: 18346
		public const short WillowSkirt = 5116;

		// Token: 0x040047AB RID: 18347
		public const short PewMaticHorn = 5117;

		// Token: 0x040047AC RID: 18348
		public const short WeatherPain = 5118;

		// Token: 0x040047AD RID: 18349
		public const short HoundiusShootius = 5119;

		// Token: 0x040047AE RID: 18350
		public const short DeerThing = 5120;

		// Token: 0x040047AF RID: 18351
		public const short PaintingWilson = 5121;

		// Token: 0x040047B0 RID: 18352
		public const short PaintingWillow = 5122;

		// Token: 0x040047B1 RID: 18353
		public const short PaintingWendy = 5123;

		// Token: 0x040047B2 RID: 18354
		public const short PaintingWolfgang = 5124;

		// Token: 0x040047B3 RID: 18355
		public const short FartMinecart = 5125;

		// Token: 0x040047B4 RID: 18356
		public const short HandOfCreation = 5126;

		// Token: 0x040047B5 RID: 18357
		public const short VioletMoss = 5127;

		// Token: 0x040047B6 RID: 18358
		public const short RainbowMoss = 5128;

		// Token: 0x040047B7 RID: 18359
		public const short Flymeal = 5129;

		// Token: 0x040047B8 RID: 18360
		public const short WolfMountItem = 5130;

		// Token: 0x040047B9 RID: 18361
		public const short ResplendentDessert = 5131;

		// Token: 0x040047BA RID: 18362
		public const short Stinkbug = 5132;

		// Token: 0x040047BB RID: 18363
		public const short StinkbugCage = 5133;

		// Token: 0x040047BC RID: 18364
		public const short Clentaminator2 = 5134;

		// Token: 0x040047BD RID: 18365
		public const short VenomDartTrap = 5135;

		// Token: 0x040047BE RID: 18366
		public const short VulkelfEar = 5136;

		// Token: 0x040047BF RID: 18367
		public const short StinkbugHousingBlocker = 5137;

		// Token: 0x040047C0 RID: 18368
		public const short StinkbugHousingBlockerEcho = 5138;

		// Token: 0x040047C1 RID: 18369
		public const short FishingBobber = 5139;

		// Token: 0x040047C2 RID: 18370
		public const short FishingBobberGlowingStar = 5140;

		// Token: 0x040047C3 RID: 18371
		public const short FishingBobberGlowingLava = 5141;

		// Token: 0x040047C4 RID: 18372
		public const short FishingBobberGlowingKrypton = 5142;

		// Token: 0x040047C5 RID: 18373
		public const short FishingBobberGlowingXenon = 5143;

		// Token: 0x040047C6 RID: 18374
		public const short FishingBobberGlowingArgon = 5144;

		// Token: 0x040047C7 RID: 18375
		public const short FishingBobberGlowingViolet = 5145;

		// Token: 0x040047C8 RID: 18376
		public const short FishingBobberGlowingRainbow = 5146;

		// Token: 0x040047C9 RID: 18377
		public const short WandofFrosting = 5147;

		// Token: 0x040047CA RID: 18378
		public const short CoralBathtub = 5148;

		// Token: 0x040047CB RID: 18379
		public const short CoralBed = 5149;

		// Token: 0x040047CC RID: 18380
		public const short CoralBookcase = 5150;

		// Token: 0x040047CD RID: 18381
		public const short CoralDresser = 5151;

		// Token: 0x040047CE RID: 18382
		public const short CoralCandelabra = 5152;

		// Token: 0x040047CF RID: 18383
		public const short CoralCandle = 5153;

		// Token: 0x040047D0 RID: 18384
		public const short CoralChair = 5154;

		// Token: 0x040047D1 RID: 18385
		public const short CoralChandelier = 5155;

		// Token: 0x040047D2 RID: 18386
		public const short CoralChest = 5156;

		// Token: 0x040047D3 RID: 18387
		public const short CoralClock = 5157;

		// Token: 0x040047D4 RID: 18388
		public const short CoralDoor = 5158;

		// Token: 0x040047D5 RID: 18389
		public const short CoralLamp = 5159;

		// Token: 0x040047D6 RID: 18390
		public const short CoralLantern = 5160;

		// Token: 0x040047D7 RID: 18391
		public const short CoralPiano = 5161;

		// Token: 0x040047D8 RID: 18392
		public const short CoralPlatform = 5162;

		// Token: 0x040047D9 RID: 18393
		public const short CoralSink = 5163;

		// Token: 0x040047DA RID: 18394
		public const short CoralSofa = 5164;

		// Token: 0x040047DB RID: 18395
		public const short CoralTable = 5165;

		// Token: 0x040047DC RID: 18396
		public const short CoralWorkbench = 5166;

		// Token: 0x040047DD RID: 18397
		public const short Fake_CoralChest = 5167;

		// Token: 0x040047DE RID: 18398
		public const short CoralToilet = 5168;

		// Token: 0x040047DF RID: 18399
		public const short BalloonBathtub = 5169;

		// Token: 0x040047E0 RID: 18400
		public const short BalloonBed = 5170;

		// Token: 0x040047E1 RID: 18401
		public const short BalloonBookcase = 5171;

		// Token: 0x040047E2 RID: 18402
		public const short BalloonDresser = 5172;

		// Token: 0x040047E3 RID: 18403
		public const short BalloonCandelabra = 5173;

		// Token: 0x040047E4 RID: 18404
		public const short BalloonCandle = 5174;

		// Token: 0x040047E5 RID: 18405
		public const short BalloonChair = 5175;

		// Token: 0x040047E6 RID: 18406
		public const short BalloonChandelier = 5176;

		// Token: 0x040047E7 RID: 18407
		public const short BalloonChest = 5177;

		// Token: 0x040047E8 RID: 18408
		public const short BalloonClock = 5178;

		// Token: 0x040047E9 RID: 18409
		public const short BalloonDoor = 5179;

		// Token: 0x040047EA RID: 18410
		public const short BalloonLamp = 5180;

		// Token: 0x040047EB RID: 18411
		public const short BalloonLantern = 5181;

		// Token: 0x040047EC RID: 18412
		public const short BalloonPiano = 5182;

		// Token: 0x040047ED RID: 18413
		public const short BalloonPlatform = 5183;

		// Token: 0x040047EE RID: 18414
		public const short BalloonSink = 5184;

		// Token: 0x040047EF RID: 18415
		public const short BalloonSofa = 5185;

		// Token: 0x040047F0 RID: 18416
		public const short BalloonTable = 5186;

		// Token: 0x040047F1 RID: 18417
		public const short BalloonWorkbench = 5187;

		// Token: 0x040047F2 RID: 18418
		public const short Fake_BalloonChest = 5188;

		// Token: 0x040047F3 RID: 18419
		public const short BalloonToilet = 5189;

		// Token: 0x040047F4 RID: 18420
		public const short AshWoodBathtub = 5190;

		// Token: 0x040047F5 RID: 18421
		public const short AshWoodBed = 5191;

		// Token: 0x040047F6 RID: 18422
		public const short AshWoodBookcase = 5192;

		// Token: 0x040047F7 RID: 18423
		public const short AshWoodDresser = 5193;

		// Token: 0x040047F8 RID: 18424
		public const short AshWoodCandelabra = 5194;

		// Token: 0x040047F9 RID: 18425
		public const short AshWoodCandle = 5195;

		// Token: 0x040047FA RID: 18426
		public const short AshWoodChair = 5196;

		// Token: 0x040047FB RID: 18427
		public const short AshWoodChandelier = 5197;

		// Token: 0x040047FC RID: 18428
		public const short AshWoodChest = 5198;

		// Token: 0x040047FD RID: 18429
		public const short AshWoodClock = 5199;

		// Token: 0x040047FE RID: 18430
		public const short AshWoodDoor = 5200;

		// Token: 0x040047FF RID: 18431
		public const short AshWoodLamp = 5201;

		// Token: 0x04004800 RID: 18432
		public const short AshWoodLantern = 5202;

		// Token: 0x04004801 RID: 18433
		public const short AshWoodPiano = 5203;

		// Token: 0x04004802 RID: 18434
		public const short AshWoodPlatform = 5204;

		// Token: 0x04004803 RID: 18435
		public const short AshWoodSink = 5205;

		// Token: 0x04004804 RID: 18436
		public const short AshWoodSofa = 5206;

		// Token: 0x04004805 RID: 18437
		public const short AshWoodTable = 5207;

		// Token: 0x04004806 RID: 18438
		public const short AshWoodWorkbench = 5208;

		// Token: 0x04004807 RID: 18439
		public const short Fake_AshWoodChest = 5209;

		// Token: 0x04004808 RID: 18440
		public const short AshWoodToilet = 5210;

		// Token: 0x04004809 RID: 18441
		public const short BiomeSightPotion = 5211;

		// Token: 0x0400480A RID: 18442
		public const short ScarletMacaw = 5212;

		// Token: 0x0400480B RID: 18443
		public const short ScarletMacawCage = 5213;

		// Token: 0x0400480C RID: 18444
		public const short AshGrassSeeds = 5214;

		// Token: 0x0400480D RID: 18445
		public const short AshWood = 5215;

		// Token: 0x0400480E RID: 18446
		public const short AshWoodWall = 5216;

		// Token: 0x0400480F RID: 18447
		public const short AshWoodFence = 5217;

		// Token: 0x04004810 RID: 18448
		public const short Outcast = 5218;

		// Token: 0x04004811 RID: 18449
		public const short FairyGuides = 5219;

		// Token: 0x04004812 RID: 18450
		public const short AHorribleNightforAlchemy = 5220;

		// Token: 0x04004813 RID: 18451
		public const short MorningHunt = 5221;

		// Token: 0x04004814 RID: 18452
		public const short SuspiciouslySparkly = 5222;

		// Token: 0x04004815 RID: 18453
		public const short Requiem = 5223;

		// Token: 0x04004816 RID: 18454
		public const short CatSword = 5224;

		// Token: 0x04004817 RID: 18455
		public const short KargohsSummon = 5225;

		// Token: 0x04004818 RID: 18456
		public const short HighPitch = 5226;

		// Token: 0x04004819 RID: 18457
		public const short AMachineforTerrarians = 5227;

		// Token: 0x0400481A RID: 18458
		public const short TerraBladeChronicles = 5228;

		// Token: 0x0400481B RID: 18459
		public const short BennyWarhol = 5229;

		// Token: 0x0400481C RID: 18460
		public const short LizardKing = 5230;

		// Token: 0x0400481D RID: 18461
		public const short MySon = 5231;

		// Token: 0x0400481E RID: 18462
		public const short Duality = 5232;

		// Token: 0x0400481F RID: 18463
		public const short ParsecPals = 5233;

		// Token: 0x04004820 RID: 18464
		public const short RemnantsofDevotion = 5234;

		// Token: 0x04004821 RID: 18465
		public const short NotSoLostInParadise = 5235;

		// Token: 0x04004822 RID: 18466
		public const short OcularResonance = 5236;

		// Token: 0x04004823 RID: 18467
		public const short WingsofEvil = 5237;

		// Token: 0x04004824 RID: 18468
		public const short Constellation = 5238;

		// Token: 0x04004825 RID: 18469
		public const short Eyezorhead = 5239;

		// Token: 0x04004826 RID: 18470
		public const short DreadoftheRedSea = 5240;

		// Token: 0x04004827 RID: 18471
		public const short DoNotEattheVileMushroom = 5241;

		// Token: 0x04004828 RID: 18472
		public const short YuumaTheBlueTiger = 5242;

		// Token: 0x04004829 RID: 18473
		public const short MoonmanandCompany = 5243;

		// Token: 0x0400482A RID: 18474
		public const short SunshineofIsrapony = 5244;

		// Token: 0x0400482B RID: 18475
		public const short Purity = 5245;

		// Token: 0x0400482C RID: 18476
		public const short SufficientlyAdvanced = 5246;

		// Token: 0x0400482D RID: 18477
		public const short StrangeGrowth = 5247;

		// Token: 0x0400482E RID: 18478
		public const short HappyLittleTree = 5248;

		// Token: 0x0400482F RID: 18479
		public const short StrangeDeadFellows = 5249;

		// Token: 0x04004830 RID: 18480
		public const short Secrets = 5250;

		// Token: 0x04004831 RID: 18481
		public const short Thunderbolt = 5251;

		// Token: 0x04004832 RID: 18482
		public const short Crustography = 5252;

		// Token: 0x04004833 RID: 18483
		public const short TheWerewolf = 5253;

		// Token: 0x04004834 RID: 18484
		public const short BlessingfromTheHeavens = 5254;

		// Token: 0x04004835 RID: 18485
		public const short LoveisintheTrashSlot = 5255;

		// Token: 0x04004836 RID: 18486
		public const short Fangs = 5256;

		// Token: 0x04004837 RID: 18487
		public const short HailtotheKing = 5257;

		// Token: 0x04004838 RID: 18488
		public const short SeeTheWorldForWhatItIs = 5258;

		// Token: 0x04004839 RID: 18489
		public const short WhatLurksBelow = 5259;

		// Token: 0x0400483A RID: 18490
		public const short ThisIsGettingOutOfHand = 5260;

		// Token: 0x0400483B RID: 18491
		public const short Buddies = 5261;

		// Token: 0x0400483C RID: 18492
		public const short MidnightSun = 5262;

		// Token: 0x0400483D RID: 18493
		public const short CouchGag = 5263;

		// Token: 0x0400483E RID: 18494
		public const short SilentFish = 5264;

		// Token: 0x0400483F RID: 18495
		public const short TheDuke = 5265;

		// Token: 0x04004840 RID: 18496
		public const short RoyalRomance = 5266;

		// Token: 0x04004841 RID: 18497
		public const short Bioluminescence = 5267;

		// Token: 0x04004842 RID: 18498
		public const short Wildflowers = 5268;

		// Token: 0x04004843 RID: 18499
		public const short VikingVoyage = 5269;

		// Token: 0x04004844 RID: 18500
		public const short Bifrost = 5270;

		// Token: 0x04004845 RID: 18501
		public const short Heartlands = 5271;

		// Token: 0x04004846 RID: 18502
		public const short ForestTroll = 5272;

		// Token: 0x04004847 RID: 18503
		public const short AuroraBorealis = 5273;

		// Token: 0x04004848 RID: 18504
		public const short LadyOfTheLake = 5274;

		// Token: 0x04004849 RID: 18505
		public const short JojaCola = 5275;

		// Token: 0x0400484A RID: 18506
		public const short JunimoPetItem = 5276;

		// Token: 0x0400484B RID: 18507
		public const short SpicyPepper = 5277;

		// Token: 0x0400484C RID: 18508
		public const short Pomegranate = 5278;

		// Token: 0x0400484D RID: 18509
		public const short AshWoodHelmet = 5279;

		// Token: 0x0400484E RID: 18510
		public const short AshWoodBreastplate = 5280;

		// Token: 0x0400484F RID: 18511
		public const short AshWoodGreaves = 5281;

		// Token: 0x04004850 RID: 18512
		public const short AshWoodBow = 5282;

		// Token: 0x04004851 RID: 18513
		public const short AshWoodHammer = 5283;

		// Token: 0x04004852 RID: 18514
		public const short AshWoodSword = 5284;

		// Token: 0x04004853 RID: 18515
		public const short MoonGlobe = 5285;

		// Token: 0x04004854 RID: 18516
		public const short RepairedLifeCrystal = 5286;

		// Token: 0x04004855 RID: 18517
		public const short RepairedManaCrystal = 5287;

		// Token: 0x04004856 RID: 18518
		public const short TerraFartMinecart = 5288;

		// Token: 0x04004857 RID: 18519
		public const short MinecartPowerup = 5289;

		// Token: 0x04004858 RID: 18520
		public const short JimsCap = 5290;

		// Token: 0x04004859 RID: 18521
		public const short EchoWall = 5291;

		// Token: 0x0400485A RID: 18522
		public const short EchoPlatform = 5292;

		// Token: 0x0400485B RID: 18523
		public const short MushroomTorch = 5293;

		// Token: 0x0400485C RID: 18524
		public const short HiveFive = 5294;

		// Token: 0x0400485D RID: 18525
		public const short AcornAxe = 5295;

		// Token: 0x0400485E RID: 18526
		public const short ChlorophyteExtractinator = 5296;

		// Token: 0x0400485F RID: 18527
		public const short BlueEgg = 5297;

		// Token: 0x04004860 RID: 18528
		public const short Trimarang = 5298;

		// Token: 0x04004861 RID: 18529
		public const short MushroomCampfire = 5299;

		// Token: 0x04004862 RID: 18530
		public const short BlueMacaw = 5300;

		// Token: 0x04004863 RID: 18531
		public const short BlueMacawCage = 5301;

		// Token: 0x04004864 RID: 18532
		public const short BottomlessHoneyBucket = 5302;

		// Token: 0x04004865 RID: 18533
		public const short HoneyAbsorbantSponge = 5303;

		// Token: 0x04004866 RID: 18534
		public const short UltraAbsorbantSponge = 5304;

		// Token: 0x04004867 RID: 18535
		public const short GoblorcEar = 5305;

		// Token: 0x04004868 RID: 18536
		public const short ReefBlock = 5306;

		// Token: 0x04004869 RID: 18537
		public const short ReefWall = 5307;

		// Token: 0x0400486A RID: 18538
		public const short PlacePainting = 5308;

		// Token: 0x0400486B RID: 18539
		public const short DontHurtNatureBook = 5309;

		// Token: 0x0400486C RID: 18540
		public const short PrincessStyle = 5310;

		// Token: 0x0400486D RID: 18541
		public const short Toucan = 5311;

		// Token: 0x0400486E RID: 18542
		public const short YellowCockatiel = 5312;

		// Token: 0x0400486F RID: 18543
		public const short GrayCockatiel = 5313;

		// Token: 0x04004870 RID: 18544
		public const short ToucanCage = 5314;

		// Token: 0x04004871 RID: 18545
		public const short YellowCockatielCage = 5315;

		// Token: 0x04004872 RID: 18546
		public const short GrayCockatielCage = 5316;

		// Token: 0x04004873 RID: 18547
		public const short MacawStatue = 5317;

		// Token: 0x04004874 RID: 18548
		public const short ToucanStatue = 5318;

		// Token: 0x04004875 RID: 18549
		public const short CockatielStatue = 5319;

		// Token: 0x04004876 RID: 18550
		public const short PlaceableHealingPotion = 5320;

		// Token: 0x04004877 RID: 18551
		public const short PlaceableManaPotion = 5321;

		// Token: 0x04004878 RID: 18552
		public const short ShadowCandle = 5322;

		// Token: 0x04004879 RID: 18553
		public const short DontHurtComboBook = 5323;

		// Token: 0x0400487A RID: 18554
		public const short RubblemakerSmall = 5324;

		// Token: 0x0400487B RID: 18555
		public const short ClosedVoidBag = 5325;

		// Token: 0x0400487C RID: 18556
		public const short ArtisanLoaf = 5326;

		// Token: 0x0400487D RID: 18557
		public const short TNTBarrel = 5327;

		// Token: 0x0400487E RID: 18558
		public const short ChestLock = 5328;

		// Token: 0x0400487F RID: 18559
		public const short RubblemakerMedium = 5329;

		// Token: 0x04004880 RID: 18560
		public const short RubblemakerLarge = 5330;

		// Token: 0x04004881 RID: 18561
		public const short HorseshoeBundle = 5331;

		// Token: 0x04004882 RID: 18562
		public const short SpiffoPlush = 5332;

		// Token: 0x04004883 RID: 18563
		public const short GlowTulip = 5333;

		// Token: 0x04004884 RID: 18564
		public const short MechdusaSummon = 5334;

		// Token: 0x04004885 RID: 18565
		public const short RodOfHarmony = 5335;

		// Token: 0x04004886 RID: 18566
		public const short CombatBookVolumeTwo = 5336;

		// Token: 0x04004887 RID: 18567
		public const short AegisCrystal = 5337;

		// Token: 0x04004888 RID: 18568
		public const short AegisFruit = 5338;

		// Token: 0x04004889 RID: 18569
		public const short ArcaneCrystal = 5339;

		// Token: 0x0400488A RID: 18570
		public const short GalaxyPearl = 5340;

		// Token: 0x0400488B RID: 18571
		public const short GummyWorm = 5341;

		// Token: 0x0400488C RID: 18572
		public const short Ambrosia = 5342;

		// Token: 0x0400488D RID: 18573
		public const short PeddlersSatchel = 5343;

		// Token: 0x0400488E RID: 18574
		public const short EchoCoating = 5344;

		// Token: 0x0400488F RID: 18575
		public const short EchoMonolith = 5345;

		// Token: 0x04004890 RID: 18576
		public const short GasTrap = 5346;

		// Token: 0x04004891 RID: 18577
		public const short ShimmerMonolith = 5347;

		// Token: 0x04004892 RID: 18578
		public const short ShimmerArrow = 5348;

		// Token: 0x04004893 RID: 18579
		public const short ShimmerBlock = 5349;

		// Token: 0x04004894 RID: 18580
		public const short Shimmerfly = 5350;

		// Token: 0x04004895 RID: 18581
		public const short ShimmerflyinaBottle = 5351;

		// Token: 0x04004896 RID: 18582
		public const short ShimmerSlimeBanner = 5352;

		// Token: 0x04004897 RID: 18583
		public const short ShimmerTorch = 5353;

		// Token: 0x04004898 RID: 18584
		public const short ReflectiveShades = 5354;

		// Token: 0x04004899 RID: 18585
		public const short ShimmerCloak = 5355;

		// Token: 0x0400489A RID: 18586
		public const short UsedGasTrap = 5356;

		// Token: 0x0400489B RID: 18587
		public const short ShimmerCampfire = 5357;

		// Token: 0x0400489C RID: 18588
		public const short Shellphone = 5358;

		// Token: 0x0400489D RID: 18589
		public const short ShellphoneSpawn = 5359;

		// Token: 0x0400489E RID: 18590
		public const short ShellphoneOcean = 5360;

		// Token: 0x0400489F RID: 18591
		public const short ShellphoneHell = 5361;

		// Token: 0x040048A0 RID: 18592
		public const short MusicBoxShimmer = 5362;

		// Token: 0x040048A1 RID: 18593
		public const short SpiderWallUnsafe = 5363;

		// Token: 0x040048A2 RID: 18594
		public const short BottomlessShimmerBucket = 5364;

		// Token: 0x040048A3 RID: 18595
		public const short BlueBrickWallUnsafe = 5365;

		// Token: 0x040048A4 RID: 18596
		public const short BlueSlabWallUnsafe = 5366;

		// Token: 0x040048A5 RID: 18597
		public const short BlueTiledWallUnsafe = 5367;

		// Token: 0x040048A6 RID: 18598
		public const short PinkBrickWallUnsafe = 5368;

		// Token: 0x040048A7 RID: 18599
		public const short PinkSlabWallUnsafe = 5369;

		// Token: 0x040048A8 RID: 18600
		public const short PinkTiledWallUnsafe = 5370;

		// Token: 0x040048A9 RID: 18601
		public const short GreenBrickWallUnsafe = 5371;

		// Token: 0x040048AA RID: 18602
		public const short GreenSlabWallUnsafe = 5372;

		// Token: 0x040048AB RID: 18603
		public const short GreenTiledWallUnsafe = 5373;

		// Token: 0x040048AC RID: 18604
		public const short SandstoneWallUnsafe = 5374;

		// Token: 0x040048AD RID: 18605
		public const short HardenedSandWallUnsafe = 5375;

		// Token: 0x040048AE RID: 18606
		public const short LihzahrdWallUnsafe = 5376;

		// Token: 0x040048AF RID: 18607
		public const short SpelunkerFlare = 5377;

		// Token: 0x040048B0 RID: 18608
		public const short CursedFlare = 5378;

		// Token: 0x040048B1 RID: 18609
		public const short RainbowFlare = 5379;

		// Token: 0x040048B2 RID: 18610
		public const short ShimmerFlare = 5380;

		// Token: 0x040048B3 RID: 18611
		public const short Moondial = 5381;

		// Token: 0x040048B4 RID: 18612
		public const short WaffleIron = 5382;

		// Token: 0x040048B5 RID: 18613
		public const short BouncyBoulder = 5383;

		// Token: 0x040048B6 RID: 18614
		public const short LifeCrystalBoulder = 5384;

		// Token: 0x040048B7 RID: 18615
		public const short DizzyHat = 5385;

		// Token: 0x040048B8 RID: 18616
		public const short LincolnsHoodie = 5386;

		// Token: 0x040048B9 RID: 18617
		public const short LincolnsPants = 5387;

		// Token: 0x040048BA RID: 18618
		public const short SunOrnament = 5388;

		// Token: 0x040048BB RID: 18619
		public const short HoplitePizza = 5389;

		// Token: 0x040048BC RID: 18620
		public const short LincolnsHood = 5390;

		// Token: 0x040048BD RID: 18621
		public const short UncumberingStone = 5391;

		// Token: 0x040048BE RID: 18622
		public const short SandSolution = 5392;

		// Token: 0x040048BF RID: 18623
		public const short SnowSolution = 5393;

		// Token: 0x040048C0 RID: 18624
		public const short DirtSolution = 5394;

		// Token: 0x040048C1 RID: 18625
		public const short PoopBlock = 5395;

		// Token: 0x040048C2 RID: 18626
		public const short PoopWall = 5396;

		// Token: 0x040048C3 RID: 18627
		public const short ShimmerWall = 5397;

		// Token: 0x040048C4 RID: 18628
		public const short ShimmerBrick = 5398;

		// Token: 0x040048C5 RID: 18629
		public const short ShimmerBrickWall = 5399;

		// Token: 0x040048C6 RID: 18630
		public const short DirtiestBlock = 5400;

		// Token: 0x040048C7 RID: 18631
		public const short LunarRustBrick = 5401;

		// Token: 0x040048C8 RID: 18632
		public const short DarkCelestialBrick = 5402;

		// Token: 0x040048C9 RID: 18633
		public const short AstraBrick = 5403;

		// Token: 0x040048CA RID: 18634
		public const short CosmicEmberBrick = 5404;

		// Token: 0x040048CB RID: 18635
		public const short CryocoreBrick = 5405;

		// Token: 0x040048CC RID: 18636
		public const short MercuryBrick = 5406;

		// Token: 0x040048CD RID: 18637
		public const short StarRoyaleBrick = 5407;

		// Token: 0x040048CE RID: 18638
		public const short HeavenforgeBrick = 5408;

		// Token: 0x040048CF RID: 18639
		public const short LunarRustBrickWall = 5409;

		// Token: 0x040048D0 RID: 18640
		public const short DarkCelestialBrickWall = 5410;

		// Token: 0x040048D1 RID: 18641
		public const short AstraBrickWall = 5411;

		// Token: 0x040048D2 RID: 18642
		public const short CosmicEmberBrickWall = 5412;

		// Token: 0x040048D3 RID: 18643
		public const short CryocoreBrickWall = 5413;

		// Token: 0x040048D4 RID: 18644
		public const short MercuryBrickWall = 5414;

		// Token: 0x040048D5 RID: 18645
		public const short StarRoyaleBrickWall = 5415;

		// Token: 0x040048D6 RID: 18646
		public const short HeavenforgeBrickWall = 5416;

		// Token: 0x040048D7 RID: 18647
		public const short AncientBlueDungeonBrick = 5417;

		// Token: 0x040048D8 RID: 18648
		public const short AncientBlueDungeonBrickWall = 5418;

		// Token: 0x040048D9 RID: 18649
		public const short AncientGreenDungeonBrick = 5419;

		// Token: 0x040048DA RID: 18650
		public const short AncientGreenDungeonBrickWall = 5420;

		// Token: 0x040048DB RID: 18651
		public const short AncientPinkDungeonBrick = 5421;

		// Token: 0x040048DC RID: 18652
		public const short AncientPinkDungeonBrickWall = 5422;

		// Token: 0x040048DD RID: 18653
		public const short AncientGoldBrick = 5423;

		// Token: 0x040048DE RID: 18654
		public const short AncientGoldBrickWall = 5424;

		// Token: 0x040048DF RID: 18655
		public const short AncientSilverBrick = 5425;

		// Token: 0x040048E0 RID: 18656
		public const short AncientSilverBrickWall = 5426;

		// Token: 0x040048E1 RID: 18657
		public const short AncientCopperBrick = 5427;

		// Token: 0x040048E2 RID: 18658
		public const short AncientCopperBrickWall = 5428;

		// Token: 0x040048E3 RID: 18659
		public const short AncientCobaltBrick = 5429;

		// Token: 0x040048E4 RID: 18660
		public const short AncientCobaltBrickWall = 5430;

		// Token: 0x040048E5 RID: 18661
		public const short AncientMythrilBrick = 5431;

		// Token: 0x040048E6 RID: 18662
		public const short AncientMythrilBrickWall = 5432;

		// Token: 0x040048E7 RID: 18663
		public const short AncientObsidianBrick = 5433;

		// Token: 0x040048E8 RID: 18664
		public const short AncientObsidianBrickWall = 5434;

		// Token: 0x040048E9 RID: 18665
		public const short AncientHellstoneBrick = 5435;

		// Token: 0x040048EA RID: 18666
		public const short AncientHellstoneBrickWall = 5436;

		// Token: 0x040048EB RID: 18667
		public const short ShellphoneDummy = 5437;

		// Token: 0x040048EC RID: 18668
		public const short Fertilizer = 5438;

		// Token: 0x040048ED RID: 18669
		public const short LavaMossBlock = 5439;

		// Token: 0x040048EE RID: 18670
		public const short ArgonMossBlock = 5440;

		// Token: 0x040048EF RID: 18671
		public const short KryptonMossBlock = 5441;

		// Token: 0x040048F0 RID: 18672
		public const short XenonMossBlock = 5442;

		// Token: 0x040048F1 RID: 18673
		public const short VioletMossBlock = 5443;

		// Token: 0x040048F2 RID: 18674
		public const short RainbowMossBlock = 5444;

		// Token: 0x040048F3 RID: 18675
		public const short LavaMossBlockWall = 5445;

		// Token: 0x040048F4 RID: 18676
		public const short ArgonMossBlockWall = 5446;

		// Token: 0x040048F5 RID: 18677
		public const short KryptonMossBlockWall = 5447;

		// Token: 0x040048F6 RID: 18678
		public const short XenonMossBlockWall = 5448;

		// Token: 0x040048F7 RID: 18679
		public const short VioletMossBlockWall = 5449;

		// Token: 0x040048F8 RID: 18680
		public const short RainbowMossBlockWall = 5450;

		// Token: 0x040048F9 RID: 18681
		public const short JimsDrone = 5451;

		// Token: 0x040048FA RID: 18682
		public const short JimsDroneVisor = 5452;

		// Token: 0x040048FB RID: 18683
		public const short DontHurtCrittersBookInactive = 5453;

		// Token: 0x040048FC RID: 18684
		public const short DontHurtNatureBookInactive = 5454;

		// Token: 0x040048FD RID: 18685
		public const short DontHurtComboBookInactive = 5455;

		// Token: 0x040048FE RID: 18686
		public const short DeadCellsMushroomBoiSummonItem = 5456;

		// Token: 0x040048FF RID: 18687
		public const short DeadCellsBeheadedHead = 5457;

		// Token: 0x04004900 RID: 18688
		public const short DeadCellsBeheadedBody = 5458;

		// Token: 0x04004901 RID: 18689
		public const short DeadCellsBeheadedLegs = 5459;

		// Token: 0x04004902 RID: 18690
		public const short DeadCellsBarrelLauncher = 5460;

		// Token: 0x04004903 RID: 18691
		public const short DeadCellsKillingDeck = 5461;

		// Token: 0x04004904 RID: 18692
		public const short DeadCellsFlint = 5462;

		// Token: 0x04004905 RID: 18693
		public const short DeadCellsBarnacleSummonItem = 5463;

		// Token: 0x04004906 RID: 18694
		public const short MiteyTitey = 5464;

		// Token: 0x04004907 RID: 18695
		public const short DeadCellsRamRune = 5465;

		// Token: 0x04004908 RID: 18696
		public const short DeadCellsSwarmGrenade = 5466;

		// Token: 0x04004909 RID: 18697
		public const short DemonAltarReplica = 5467;

		// Token: 0x0400490A RID: 18698
		public const short CrimsonAltarReplica = 5468;

		// Token: 0x0400490B RID: 18699
		public const short ShadowOrbReplica = 5469;

		// Token: 0x0400490C RID: 18700
		public const short CrimsonHeartReplica = 5470;

		// Token: 0x0400490D RID: 18701
		public const short CobwebReplica = 5471;

		// Token: 0x0400490E RID: 18702
		public const short DeadCellsDisplayJar = 5472;

		// Token: 0x0400490F RID: 18703
		public const short CobWhip = 5473;

		// Token: 0x04004910 RID: 18704
		public const short CorruptWhip = 5474;

		// Token: 0x04004911 RID: 18705
		public const short CrimsonWhip = 5475;

		// Token: 0x04004912 RID: 18706
		public const short MeteorWhip = 5476;

		// Token: 0x04004913 RID: 18707
		public const short FlowerWhip = 5477;

		// Token: 0x04004914 RID: 18708
		public const short EelWhip = 5478;

		// Token: 0x04004915 RID: 18709
		public const short ConstellationWhip = 5479;

		// Token: 0x04004916 RID: 18710
		public const short MoonLordWhip = 5480;

		// Token: 0x04004917 RID: 18711
		public const short PortableKiln = 5481;

		// Token: 0x04004918 RID: 18712
		public const short DeadCellsPotionStation = 5482;

		// Token: 0x04004919 RID: 18713
		public const short QueenOfBees = 5483;

		// Token: 0x0400491A RID: 18714
		public const short PlayerVoiceCowbellItem = 5484;

		// Token: 0x0400491B RID: 18715
		public const short PlayerVoiceChickenFeetItem = 5485;

		// Token: 0x0400491C RID: 18716
		public const short TheSeaOfSilence = 5486;

		// Token: 0x0400491D RID: 18717
		public const short HeroesFromAnotherWorld = 5487;

		// Token: 0x0400491E RID: 18718
		public const short Crystallize = 5488;

		// Token: 0x0400491F RID: 18719
		public const short EaterOfLife = 5489;

		// Token: 0x04004920 RID: 18720
		public const short ThisIsCanonNow = 5490;

		// Token: 0x04004921 RID: 18721
		public const short WinterAtVaringskollen = 5491;

		// Token: 0x04004922 RID: 18722
		public const short MagicShimmerDropper = 5492;

		// Token: 0x04004923 RID: 18723
		public const short ShimmerFallBlock = 5493;

		// Token: 0x04004924 RID: 18724
		public const short ShimmerFallWall = 5494;

		// Token: 0x04004925 RID: 18725
		public const short ShimmerGun = 5495;

		// Token: 0x04004926 RID: 18726
		public const short LifeFruitHealingPotion = 5496;

		// Token: 0x04004927 RID: 18727
		public const short PinkBanner = 5497;

		// Token: 0x04004928 RID: 18728
		public const short WhiteBanner = 5498;

		// Token: 0x04004929 RID: 18729
		public const short PlayerVoiceFrogItem = 5499;

		// Token: 0x0400492A RID: 18730
		public const short PlayerVoiceGoatItem = 5500;

		// Token: 0x0400492B RID: 18731
		public const short PlayerVoiceRetroItem = 5501;

		// Token: 0x0400492C RID: 18732
		public const short PlayerVoiceCatItem = 5502;

		// Token: 0x0400492D RID: 18733
		public const short PlayerVoiceDogItem = 5503;

		// Token: 0x0400492E RID: 18734
		public const short PlayerVoiceTurkeyItem = 5504;

		// Token: 0x0400492F RID: 18735
		public const short PlayerVoiceGoblinItem = 5505;

		// Token: 0x04004930 RID: 18736
		public const short PlayerVoiceCrowItem = 5506;

		// Token: 0x04004931 RID: 18737
		public const short PlayerVoiceBalloonItem = 5507;

		// Token: 0x04004932 RID: 18738
		public const short PlayerVoiceUndeadItem = 5508;

		// Token: 0x04004933 RID: 18739
		public const short PlayerVoiceVampireItem = 5509;

		// Token: 0x04004934 RID: 18740
		public const short VelociraptorMountItem = 5510;

		// Token: 0x04004935 RID: 18741
		public const short Pufferfish = 5511;

		// Token: 0x04004936 RID: 18742
		public const short PufferfishCage = 5512;

		// Token: 0x04004937 RID: 18743
		public const short PufferfishPet = 5513;

		// Token: 0x04004938 RID: 18744
		public const short RainbowBoulder = 5514;

		// Token: 0x04004939 RID: 18745
		public const short MoonLordBody = 5515;

		// Token: 0x0400493A RID: 18746
		public const short Poulder = 5516;

		// Token: 0x0400493B RID: 18747
		public const short AxeFairyPetItem = 5517;

		// Token: 0x0400493C RID: 18748
		public const short SuperFertilizer = 5518;

		// Token: 0x0400493D RID: 18749
		public const short Axearang = 5519;

		// Token: 0x0400493E RID: 18750
		public const short LavaBoulder = 5520;

		// Token: 0x0400493F RID: 18751
		public const short SpiderBoulder = 5521;

		// Token: 0x04004940 RID: 18752
		public const short Ghoulder = 5522;

		// Token: 0x04004941 RID: 18753
		public const short BoulderPet = 5523;

		// Token: 0x04004942 RID: 18754
		public const short ChlorophyteVisor = 5524;

		// Token: 0x04004943 RID: 18755
		public const short RatMountItem = 5525;

		// Token: 0x04004944 RID: 18756
		public const short FlaironFlail = 5526;

		// Token: 0x04004945 RID: 18757
		public const short OfSeaAndDreams = 5527;

		// Token: 0x04004946 RID: 18758
		public const short TheRunicPixie = 5528;

		// Token: 0x04004947 RID: 18759
		public const short BannerOfTheBeast = 5529;

		// Token: 0x04004948 RID: 18760
		public const short StickmanVsTerrTerr = 5530;

		// Token: 0x04004949 RID: 18761
		public const short CozyWindow = 5531;

		// Token: 0x0400494A RID: 18762
		public const short DemonAltar = 5532;

		// Token: 0x0400494B RID: 18763
		public const short CrimsonAltar = 5533;

		// Token: 0x0400494C RID: 18764
		public const short PlayerVoiceFairyItem = 5534;

		// Token: 0x0400494D RID: 18765
		public const short PinkPhaseblade = 5535;

		// Token: 0x0400494E RID: 18766
		public const short PinkPhasesaber = 5536;

		// Token: 0x0400494F RID: 18767
		public const short BlackenedFish = 5537;

		// Token: 0x04004950 RID: 18768
		public const short MusicBoxQueenBee = 5538;

		// Token: 0x04004951 RID: 18769
		public const short MusicBoxTwins = 5539;

		// Token: 0x04004952 RID: 18770
		public const short MagicString = 5540;

		// Token: 0x04004953 RID: 18771
		public const short MagicYoyoBag = 5541;

		// Token: 0x04004954 RID: 18772
		public const short FreezeBomb = 5542;

		// Token: 0x04004955 RID: 18773
		public const short StressBall = 5543;

		// Token: 0x04004956 RID: 18774
		public const short CloudPlatform = 5544;

		// Token: 0x04004957 RID: 18775
		public const short LivingWoodWallUnsafe = 5545;

		// Token: 0x04004958 RID: 18776
		public const short DirtWallUnsafe = 5546;

		// Token: 0x04004959 RID: 18777
		public const short StrungCounterweight = 5547;

		// Token: 0x0400495A RID: 18778
		public const short AetheriumBathtub = 5548;

		// Token: 0x0400495B RID: 18779
		public const short AetheriumBed = 5549;

		// Token: 0x0400495C RID: 18780
		public const short AetheriumBookcase = 5550;

		// Token: 0x0400495D RID: 18781
		public const short AetheriumDresser = 5551;

		// Token: 0x0400495E RID: 18782
		public const short AetheriumCandelabra = 5552;

		// Token: 0x0400495F RID: 18783
		public const short AetheriumCandle = 5553;

		// Token: 0x04004960 RID: 18784
		public const short AetheriumChair = 5554;

		// Token: 0x04004961 RID: 18785
		public const short AetheriumChandelier = 5555;

		// Token: 0x04004962 RID: 18786
		public const short AetheriumChest = 5556;

		// Token: 0x04004963 RID: 18787
		public const short AetheriumClock = 5557;

		// Token: 0x04004964 RID: 18788
		public const short AetheriumDoor = 5558;

		// Token: 0x04004965 RID: 18789
		public const short AetheriumLamp = 5559;

		// Token: 0x04004966 RID: 18790
		public const short AetheriumLantern = 5560;

		// Token: 0x04004967 RID: 18791
		public const short AetheriumPiano = 5561;

		// Token: 0x04004968 RID: 18792
		public const short AetheriumPlatform = 5562;

		// Token: 0x04004969 RID: 18793
		public const short AetheriumSink = 5563;

		// Token: 0x0400496A RID: 18794
		public const short AetheriumSofa = 5564;

		// Token: 0x0400496B RID: 18795
		public const short AetheriumTable = 5565;

		// Token: 0x0400496C RID: 18796
		public const short AetheriumWorkbench = 5566;

		// Token: 0x0400496D RID: 18797
		public const short Fake_AetheriumChest = 5567;

		// Token: 0x0400496E RID: 18798
		public const short AetheriumToilet = 5568;

		// Token: 0x0400496F RID: 18799
		public const short LavaCloud = 5569;

		// Token: 0x04004970 RID: 18800
		public const short StarCloud = 5570;

		// Token: 0x04004971 RID: 18801
		public const short RainbowCloud = 5571;

		// Token: 0x04004972 RID: 18802
		public const short MudBallPlayer = 5572;

		// Token: 0x04004973 RID: 18803
		public const short TorchGodPotion = 5573;

		// Token: 0x04004974 RID: 18804
		public const short LuckyClover = 5574;

		// Token: 0x04004975 RID: 18805
		public const short WiltedClover = 5575;

		// Token: 0x04004976 RID: 18806
		public const short RavenFeather = 5576;

		// Token: 0x04004977 RID: 18807
		public const short PrettyMirror = 5577;

		// Token: 0x04004978 RID: 18808
		public const short MusicBoxKingSlime = 5578;

		// Token: 0x04004979 RID: 18809
		public const short MusicBoxQueenBeeAlt = 5579;

		// Token: 0x0400497A RID: 18810
		public const short MusicBoxLunaticCultist = 5580;

		// Token: 0x0400497B RID: 18811
		public const short MusicBoxSkeletronPrime = 5581;

		// Token: 0x0400497C RID: 18812
		public const short MusicBoxDestroyer = 5582;

		// Token: 0x0400497D RID: 18813
		public const short ChickenBonesHead = 5583;

		// Token: 0x0400497E RID: 18814
		public const short ChickenBonesBody = 5584;

		// Token: 0x0400497F RID: 18815
		public const short ChickenBonesLegs = 5585;

		// Token: 0x04004980 RID: 18816
		public const short ChickenBonesWings = 5586;

		// Token: 0x04004981 RID: 18817
		public const short ChickenBonesRobe = 5587;

		// Token: 0x04004982 RID: 18818
		public const short UpgradedMiningHead = 5588;

		// Token: 0x04004983 RID: 18819
		public const short UpgradedMiningBody = 5589;

		// Token: 0x04004984 RID: 18820
		public const short UpgradedMiningLegs = 5590;

		// Token: 0x04004985 RID: 18821
		public const short UpgradedFishingHead = 5591;

		// Token: 0x04004986 RID: 18822
		public const short UpgradedFishingBody = 5592;

		// Token: 0x04004987 RID: 18823
		public const short UpgradedFishingLegs = 5593;

		// Token: 0x04004988 RID: 18824
		public const short SuperBomb = 5594;

		// Token: 0x04004989 RID: 18825
		public const short SuperStickyBomb = 5595;

		// Token: 0x0400498A RID: 18826
		public const short WeldingMask = 5596;

		// Token: 0x0400498B RID: 18827
		public const short BatMountItem = 5597;

		// Token: 0x0400498C RID: 18828
		public const short CRTMonolith = 5598;

		// Token: 0x0400498D RID: 18829
		public const short RetroMonolith = 5599;

		// Token: 0x0400498E RID: 18830
		public const short RollerSkatesBlueMountItem = 5600;

		// Token: 0x0400498F RID: 18831
		public const short FallenStarBathtub = 5601;

		// Token: 0x04004990 RID: 18832
		public const short FallenStarBed = 5602;

		// Token: 0x04004991 RID: 18833
		public const short FallenStarBookcase = 5603;

		// Token: 0x04004992 RID: 18834
		public const short FallenStarDresser = 5604;

		// Token: 0x04004993 RID: 18835
		public const short FallenStarCandelabra = 5605;

		// Token: 0x04004994 RID: 18836
		public const short FallenStarCandle = 5606;

		// Token: 0x04004995 RID: 18837
		public const short FallenStarChair = 5607;

		// Token: 0x04004996 RID: 18838
		public const short FallenStarChandelier = 5608;

		// Token: 0x04004997 RID: 18839
		public const short FallenStarChest = 5609;

		// Token: 0x04004998 RID: 18840
		public const short FallenStarClock = 5610;

		// Token: 0x04004999 RID: 18841
		public const short FallenStarDoor = 5611;

		// Token: 0x0400499A RID: 18842
		public const short FallenStarLamp = 5612;

		// Token: 0x0400499B RID: 18843
		public const short FallenStarLantern = 5613;

		// Token: 0x0400499C RID: 18844
		public const short FallenStarPiano = 5614;

		// Token: 0x0400499D RID: 18845
		public const short FallenStarPlatform = 5615;

		// Token: 0x0400499E RID: 18846
		public const short FallenStarSink = 5616;

		// Token: 0x0400499F RID: 18847
		public const short FallenStarSofa = 5617;

		// Token: 0x040049A0 RID: 18848
		public const short FallenStarTable = 5618;

		// Token: 0x040049A1 RID: 18849
		public const short FallenStarWorkbench = 5619;

		// Token: 0x040049A2 RID: 18850
		public const short Fake_FallenStarChest = 5620;

		// Token: 0x040049A3 RID: 18851
		public const short FallenStarToilet = 5621;

		// Token: 0x040049A4 RID: 18852
		public const short FallenStarBlock = 5622;

		// Token: 0x040049A5 RID: 18853
		public const short FallenStarWall = 5623;

		// Token: 0x040049A6 RID: 18854
		public const short ChippysHead = 5624;

		// Token: 0x040049A7 RID: 18855
		public const short ChippysBody = 5625;

		// Token: 0x040049A8 RID: 18856
		public const short ChippysLegs = 5626;

		// Token: 0x040049A9 RID: 18857
		public const short ChippysWings = 5627;

		// Token: 0x040049AA RID: 18858
		public const short ChippysHeadband = 5628;

		// Token: 0x040049AB RID: 18859
		public const short AcornSlingshot = 5629;

		// Token: 0x040049AC RID: 18860
		public const short PaintingRPlace2023 = 5630;

		// Token: 0x040049AD RID: 18861
		public const short PaintingBouldChoices = 5631;

		// Token: 0x040049AE RID: 18862
		public const short PaintingDarkForebodings = 5632;

		// Token: 0x040049AF RID: 18863
		public const short PaintingGermanZenith = 5633;

		// Token: 0x040049B0 RID: 18864
		public const short PaintingItsScragglinTime = 5634;

		// Token: 0x040049B1 RID: 18865
		public const short PaintingKaguya = 5635;

		// Token: 0x040049B2 RID: 18866
		public const short PaintingGermanBeer = 5636;

		// Token: 0x040049B3 RID: 18867
		public const short MusicBoxEaterOfWorlds = 5637;

		// Token: 0x040049B4 RID: 18868
		public const short MusicBoxTorchGod = 5638;

		// Token: 0x040049B5 RID: 18869
		public const short MusicBoxTorchGodAlt = 5639;

		// Token: 0x040049B6 RID: 18870
		public const short RollerSkatesGreenMountItem = 5640;

		// Token: 0x040049B7 RID: 18871
		public const short RollerSkatesClassicMountItem = 5641;

		// Token: 0x040049B8 RID: 18872
		public const short RollerSkatesPartyMountItem = 5642;

		// Token: 0x040049B9 RID: 18873
		public const short RainbowGlowstick = 5643;

		// Token: 0x040049BA RID: 18874
		public const short ScryingOrb = 5644;

		// Token: 0x040049BB RID: 18875
		public const short RockCandy = 5645;

		// Token: 0x040049BC RID: 18876
		public const short BlueBikiniBody = 5646;

		// Token: 0x040049BD RID: 18877
		public const short BlueBikiniLegs = 5647;

		// Token: 0x040049BE RID: 18878
		public const short RedSwimsuit = 5648;

		// Token: 0x040049BF RID: 18879
		public const short GreenSwimshorts = 5649;

		// Token: 0x040049C0 RID: 18880
		public const short GraySwimshorts = 5650;

		// Token: 0x040049C1 RID: 18881
		public const short OrcaBanner = 5651;

		// Token: 0x040049C2 RID: 18882
		public const short TeleportationPylonUnderworld = 5652;

		// Token: 0x040049C3 RID: 18883
		public const short TeleportationPylonShimmer = 5653;

		// Token: 0x040049C4 RID: 18884
		public const short RainbowBoulderPet = 5654;

		// Token: 0x040049C5 RID: 18885
		public const short NoirMonolith = 5655;

		// Token: 0x040049C6 RID: 18886
		public const short HeroicisHead = 5656;

		// Token: 0x040049C7 RID: 18887
		public const short HeroicisBody = 5657;

		// Token: 0x040049C8 RID: 18888
		public const short HeroicisLegs = 5658;

		// Token: 0x040049C9 RID: 18889
		public const short HeroicisWings = 5659;

		// Token: 0x040049CA RID: 18890
		public const short HallowedCrown = 5660;

		// Token: 0x040049CB RID: 18891
		public const short HeroicisWingsInactive = 5661;

		// Token: 0x040049CC RID: 18892
		public const short EnchantedPixieDust = 5662;

		// Token: 0x040049CD RID: 18893
		public const short PalworldMinionCattiva = 5663;

		// Token: 0x040049CE RID: 18894
		public const short PalworldMinionFoxsparks = 5664;

		// Token: 0x040049CF RID: 18895
		public const short PalworldPetChillet = 5665;

		// Token: 0x040049D0 RID: 18896
		public const short PalworldPetChilletIgnis = 5666;

		// Token: 0x040049D1 RID: 18897
		public const short PalworldDigtoise = 5667;

		// Token: 0x040049D2 RID: 18898
		public const short SoundGun = 5668;

		// Token: 0x040049D3 RID: 18899
		public const short TrueCopperShortsword = 5669;

		// Token: 0x040049D4 RID: 18900
		public const short RainbowPhaseblade = 5670;

		// Token: 0x040049D5 RID: 18901
		public const short RainbowPhasesaber = 5671;

		// Token: 0x040049D6 RID: 18902
		public const short LibrarianSkeletonBanner = 5672;

		// Token: 0x040049D7 RID: 18903
		public const short WaterBoltMimicBanner = 5673;

		// Token: 0x040049D8 RID: 18904
		public const short TeamBlockRedVariant = 5674;

		// Token: 0x040049D9 RID: 18905
		public const short TeamBlockGreenVariant = 5675;

		// Token: 0x040049DA RID: 18906
		public const short TeamBlockBlueVariant = 5676;

		// Token: 0x040049DB RID: 18907
		public const short TeamBlockYellowVariant = 5677;

		// Token: 0x040049DC RID: 18908
		public const short TeamBlockPinkVariant = 5678;

		// Token: 0x040049DD RID: 18909
		public const short TeamBlockWhiteVariant = 5679;

		// Token: 0x040049DE RID: 18910
		public const short LilacDuskHead = 5680;

		// Token: 0x040049DF RID: 18911
		public const short LilacDuskBody = 5681;

		// Token: 0x040049E0 RID: 18912
		public const short LilacDuskLegs = 5682;

		// Token: 0x040049E1 RID: 18913
		public const short KazzymodusHood = 5683;

		// Token: 0x040049E2 RID: 18914
		public const short KazzymodusChestpiece = 5684;

		// Token: 0x040049E3 RID: 18915
		public const short KazzymodusLeggings = 5685;

		// Token: 0x040049E4 RID: 18916
		public const short KazzymodusWings = 5686;

		// Token: 0x040049E5 RID: 18917
		public const short SlimeSpear = 5687;

		// Token: 0x040049E6 RID: 18918
		public const short SlimeWhip = 5688;

		// Token: 0x040049E7 RID: 18919
		public const short FeywoodBathtub = 5689;

		// Token: 0x040049E8 RID: 18920
		public const short FeywoodBed = 5690;

		// Token: 0x040049E9 RID: 18921
		public const short FeywoodBookcase = 5691;

		// Token: 0x040049EA RID: 18922
		public const short FeywoodDresser = 5692;

		// Token: 0x040049EB RID: 18923
		public const short FeywoodCandelabra = 5693;

		// Token: 0x040049EC RID: 18924
		public const short FeywoodCandle = 5694;

		// Token: 0x040049ED RID: 18925
		public const short FeywoodChair = 5695;

		// Token: 0x040049EE RID: 18926
		public const short FeywoodChandelier = 5696;

		// Token: 0x040049EF RID: 18927
		public const short FeywoodChest = 5697;

		// Token: 0x040049F0 RID: 18928
		public const short FeywoodClock = 5698;

		// Token: 0x040049F1 RID: 18929
		public const short FeywoodDoor = 5699;

		// Token: 0x040049F2 RID: 18930
		public const short FeywoodLamp = 5700;

		// Token: 0x040049F3 RID: 18931
		public const short FeywoodLantern = 5701;

		// Token: 0x040049F4 RID: 18932
		public const short FeywoodPiano = 5702;

		// Token: 0x040049F5 RID: 18933
		public const short FeywoodPlatform = 5703;

		// Token: 0x040049F6 RID: 18934
		public const short FeywoodSink = 5704;

		// Token: 0x040049F7 RID: 18935
		public const short FeywoodSofa = 5705;

		// Token: 0x040049F8 RID: 18936
		public const short FeywoodTable = 5706;

		// Token: 0x040049F9 RID: 18937
		public const short FeywoodWorkbench = 5707;

		// Token: 0x040049FA RID: 18938
		public const short Fake_FeywoodChest = 5708;

		// Token: 0x040049FB RID: 18939
		public const short FeywoodToilet = 5709;

		// Token: 0x040049FC RID: 18940
		public const short Feywood = 5710;

		// Token: 0x040049FD RID: 18941
		public const short FeywoodWall = 5711;

		// Token: 0x040049FE RID: 18942
		public const short HallowedBathtub = 5712;

		// Token: 0x040049FF RID: 18943
		public const short HallowedBed = 5713;

		// Token: 0x04004A00 RID: 18944
		public const short HallowedBookcase = 5714;

		// Token: 0x04004A01 RID: 18945
		public const short HallowedDresser = 5715;

		// Token: 0x04004A02 RID: 18946
		public const short HallowedCandelabra = 5716;

		// Token: 0x04004A03 RID: 18947
		public const short HallowedCandle = 5717;

		// Token: 0x04004A04 RID: 18948
		public const short HallowedChair = 5718;

		// Token: 0x04004A05 RID: 18949
		public const short HallowedChandelier = 5719;

		// Token: 0x04004A06 RID: 18950
		public const short HallowedFurnitureChest = 5720;

		// Token: 0x04004A07 RID: 18951
		public const short HallowedClock = 5721;

		// Token: 0x04004A08 RID: 18952
		public const short HallowedDoor = 5722;

		// Token: 0x04004A09 RID: 18953
		public const short HallowedLamp = 5723;

		// Token: 0x04004A0A RID: 18954
		public const short HallowedLantern = 5724;

		// Token: 0x04004A0B RID: 18955
		public const short HallowedPiano = 5725;

		// Token: 0x04004A0C RID: 18956
		public const short HallowedPlatform = 5726;

		// Token: 0x04004A0D RID: 18957
		public const short HallowedSink = 5727;

		// Token: 0x04004A0E RID: 18958
		public const short HallowedSofa = 5728;

		// Token: 0x04004A0F RID: 18959
		public const short HallowedTable = 5729;

		// Token: 0x04004A10 RID: 18960
		public const short HallowedWorkbench = 5730;

		// Token: 0x04004A11 RID: 18961
		public const short Fake_HallowedFurnitureChest = 5731;

		// Token: 0x04004A12 RID: 18962
		public const short HallowedToilet = 5732;

		// Token: 0x04004A13 RID: 18963
		public const short HallowedBrick = 5733;

		// Token: 0x04004A14 RID: 18964
		public const short HallowedBrickWall = 5734;

		// Token: 0x04004A15 RID: 18965
		public const short PalworldPalMetalArmorBody = 5735;

		// Token: 0x04004A16 RID: 18966
		public const short PalworldPalMetalArmorLegs = 5736;

		// Token: 0x04004A17 RID: 18967
		public const short ChippysWingsInactive = 5737;

		// Token: 0x04004A18 RID: 18968
		public const short RemoteControlCar = 5738;

		// Token: 0x04004A19 RID: 18969
		public const short GothicBathtub = 5739;

		// Token: 0x04004A1A RID: 18970
		public const short GothicBed = 5740;

		// Token: 0x04004A1B RID: 18971
		public const short GothicDresser = 5741;

		// Token: 0x04004A1C RID: 18972
		public const short GothicCandelabra = 5742;

		// Token: 0x04004A1D RID: 18973
		public const short GothicCandle = 5743;

		// Token: 0x04004A1E RID: 18974
		public const short GothicChandelier = 5744;

		// Token: 0x04004A1F RID: 18975
		public const short GothicChest = 5745;

		// Token: 0x04004A20 RID: 18976
		public const short GothicClock = 5746;

		// Token: 0x04004A21 RID: 18977
		public const short GothicDoor = 5747;

		// Token: 0x04004A22 RID: 18978
		public const short GothicLamp = 5748;

		// Token: 0x04004A23 RID: 18979
		public const short GothicLantern = 5749;

		// Token: 0x04004A24 RID: 18980
		public const short GothicPiano = 5750;

		// Token: 0x04004A25 RID: 18981
		public const short GothicPlatform = 5751;

		// Token: 0x04004A26 RID: 18982
		public const short GothicSink = 5752;

		// Token: 0x04004A27 RID: 18983
		public const short GothicSofa = 5753;

		// Token: 0x04004A28 RID: 18984
		public const short Fake_GothicChest = 5754;

		// Token: 0x04004A29 RID: 18985
		public const short GothicToilet = 5755;

		// Token: 0x04004A2A RID: 18986
		public const short DemoniteBathtub = 5756;

		// Token: 0x04004A2B RID: 18987
		public const short DemoniteBed = 5757;

		// Token: 0x04004A2C RID: 18988
		public const short DemoniteBookcase = 5758;

		// Token: 0x04004A2D RID: 18989
		public const short DemoniteCandelabra = 5759;

		// Token: 0x04004A2E RID: 18990
		public const short DemoniteCandle = 5760;

		// Token: 0x04004A2F RID: 18991
		public const short DemoniteChair = 5761;

		// Token: 0x04004A30 RID: 18992
		public const short DemoniteChandelier = 5762;

		// Token: 0x04004A31 RID: 18993
		public const short DemoniteChest = 5763;

		// Token: 0x04004A32 RID: 18994
		public const short DemoniteClock = 5764;

		// Token: 0x04004A33 RID: 18995
		public const short DemoniteDoor = 5765;

		// Token: 0x04004A34 RID: 18996
		public const short DemoniteDresser = 5766;

		// Token: 0x04004A35 RID: 18997
		public const short DemoniteLamp = 5767;

		// Token: 0x04004A36 RID: 18998
		public const short DemoniteLantern = 5768;

		// Token: 0x04004A37 RID: 18999
		public const short DemonitePiano = 5769;

		// Token: 0x04004A38 RID: 19000
		public const short DemonitePlatform = 5770;

		// Token: 0x04004A39 RID: 19001
		public const short DemoniteSink = 5771;

		// Token: 0x04004A3A RID: 19002
		public const short DemoniteSofa = 5772;

		// Token: 0x04004A3B RID: 19003
		public const short DemoniteTable = 5773;

		// Token: 0x04004A3C RID: 19004
		public const short DemoniteToilet = 5774;

		// Token: 0x04004A3D RID: 19005
		public const short DemoniteWorkbench = 5775;

		// Token: 0x04004A3E RID: 19006
		public const short Fake_DemoniteChest = 5776;

		// Token: 0x04004A3F RID: 19007
		public const short CrimtaneBathtub = 5777;

		// Token: 0x04004A40 RID: 19008
		public const short CrimtaneBed = 5778;

		// Token: 0x04004A41 RID: 19009
		public const short CrimtaneBookcase = 5779;

		// Token: 0x04004A42 RID: 19010
		public const short CrimtaneCandelabra = 5780;

		// Token: 0x04004A43 RID: 19011
		public const short CrimtaneCandle = 5781;

		// Token: 0x04004A44 RID: 19012
		public const short CrimtaneChair = 5782;

		// Token: 0x04004A45 RID: 19013
		public const short CrimtaneChandelier = 5783;

		// Token: 0x04004A46 RID: 19014
		public const short CrimtaneChest = 5784;

		// Token: 0x04004A47 RID: 19015
		public const short CrimtaneClock = 5785;

		// Token: 0x04004A48 RID: 19016
		public const short CrimtaneDoor = 5786;

		// Token: 0x04004A49 RID: 19017
		public const short CrimtaneDresser = 5787;

		// Token: 0x04004A4A RID: 19018
		public const short CrimtaneLamp = 5788;

		// Token: 0x04004A4B RID: 19019
		public const short CrimtaneLantern = 5789;

		// Token: 0x04004A4C RID: 19020
		public const short CrimtanePiano = 5790;

		// Token: 0x04004A4D RID: 19021
		public const short CrimtanePlatform = 5791;

		// Token: 0x04004A4E RID: 19022
		public const short CrimtaneSink = 5792;

		// Token: 0x04004A4F RID: 19023
		public const short CrimtaneSofa = 5793;

		// Token: 0x04004A50 RID: 19024
		public const short CrimtaneTable = 5794;

		// Token: 0x04004A51 RID: 19025
		public const short CrimtaneToilet = 5795;

		// Token: 0x04004A52 RID: 19026
		public const short CrimtaneWorkbench = 5796;

		// Token: 0x04004A53 RID: 19027
		public const short Fake_CrimtaneChest = 5797;

		// Token: 0x04004A54 RID: 19028
		public const short SnowBathtub = 5798;

		// Token: 0x04004A55 RID: 19029
		public const short SnowBed = 5799;

		// Token: 0x04004A56 RID: 19030
		public const short SnowBookcase = 5800;

		// Token: 0x04004A57 RID: 19031
		public const short SnowCandelabra = 5801;

		// Token: 0x04004A58 RID: 19032
		public const short SnowCandle = 5802;

		// Token: 0x04004A59 RID: 19033
		public const short SnowChair = 5803;

		// Token: 0x04004A5A RID: 19034
		public const short SnowChandelier = 5804;

		// Token: 0x04004A5B RID: 19035
		public const short SnowChest = 5805;

		// Token: 0x04004A5C RID: 19036
		public const short SnowClock = 5806;

		// Token: 0x04004A5D RID: 19037
		public const short SnowDoor = 5807;

		// Token: 0x04004A5E RID: 19038
		public const short SnowDresser = 5808;

		// Token: 0x04004A5F RID: 19039
		public const short SnowLamp = 5809;

		// Token: 0x04004A60 RID: 19040
		public const short SnowLantern = 5810;

		// Token: 0x04004A61 RID: 19041
		public const short SnowPiano = 5811;

		// Token: 0x04004A62 RID: 19042
		public const short SnowPlatform = 5812;

		// Token: 0x04004A63 RID: 19043
		public const short SnowSink = 5813;

		// Token: 0x04004A64 RID: 19044
		public const short SnowSofa = 5814;

		// Token: 0x04004A65 RID: 19045
		public const short SnowTable = 5815;

		// Token: 0x04004A66 RID: 19046
		public const short SnowToilet = 5816;

		// Token: 0x04004A67 RID: 19047
		public const short SnowWorkbench = 5817;

		// Token: 0x04004A68 RID: 19048
		public const short Fake_SnowChest = 5818;

		// Token: 0x04004A69 RID: 19049
		public const short FlinxFurBathtub = 5819;

		// Token: 0x04004A6A RID: 19050
		public const short FlinxFurBed = 5820;

		// Token: 0x04004A6B RID: 19051
		public const short FlinxFurBookcase = 5821;

		// Token: 0x04004A6C RID: 19052
		public const short FlinxFurCandelabra = 5822;

		// Token: 0x04004A6D RID: 19053
		public const short FlinxFurCandle = 5823;

		// Token: 0x04004A6E RID: 19054
		public const short FlinxFurChair = 5824;

		// Token: 0x04004A6F RID: 19055
		public const short FlinxFurChandelier = 5825;

		// Token: 0x04004A70 RID: 19056
		public const short FlinxFurChest = 5826;

		// Token: 0x04004A71 RID: 19057
		public const short FlinxFurClock = 5827;

		// Token: 0x04004A72 RID: 19058
		public const short FlinxFurDoor = 5828;

		// Token: 0x04004A73 RID: 19059
		public const short FlinxFurDresser = 5829;

		// Token: 0x04004A74 RID: 19060
		public const short FlinxFurLamp = 5830;

		// Token: 0x04004A75 RID: 19061
		public const short FlinxFurLantern = 5831;

		// Token: 0x04004A76 RID: 19062
		public const short FlinxFurPiano = 5832;

		// Token: 0x04004A77 RID: 19063
		public const short FlinxFurPlatform = 5833;

		// Token: 0x04004A78 RID: 19064
		public const short FlinxFurSink = 5834;

		// Token: 0x04004A79 RID: 19065
		public const short FlinxFurSofa = 5835;

		// Token: 0x04004A7A RID: 19066
		public const short FlinxFurTable = 5836;

		// Token: 0x04004A7B RID: 19067
		public const short FlinxFurToilet = 5837;

		// Token: 0x04004A7C RID: 19068
		public const short FlinxFurWorkbench = 5838;

		// Token: 0x04004A7D RID: 19069
		public const short Fake_FlinxFurChest = 5839;

		// Token: 0x04004A7E RID: 19070
		public const short PineBathtub = 5840;

		// Token: 0x04004A7F RID: 19071
		public const short PineBed = 5841;

		// Token: 0x04004A80 RID: 19072
		public const short PineBookcase = 5842;

		// Token: 0x04004A81 RID: 19073
		public const short PineCandelabra = 5843;

		// Token: 0x04004A82 RID: 19074
		public const short PineCandle = 5844;

		// Token: 0x04004A83 RID: 19075
		public const short PineChandelier = 5845;

		// Token: 0x04004A84 RID: 19076
		public const short PineChest = 5846;

		// Token: 0x04004A85 RID: 19077
		public const short PineClock = 5847;

		// Token: 0x04004A86 RID: 19078
		public const short PineDresser = 5848;

		// Token: 0x04004A87 RID: 19079
		public const short PineLamp = 5849;

		// Token: 0x04004A88 RID: 19080
		public const short PineLantern = 5850;

		// Token: 0x04004A89 RID: 19081
		public const short PinePiano = 5851;

		// Token: 0x04004A8A RID: 19082
		public const short PinePlatform = 5852;

		// Token: 0x04004A8B RID: 19083
		public const short PineSink = 5853;

		// Token: 0x04004A8C RID: 19084
		public const short PineSofa = 5854;

		// Token: 0x04004A8D RID: 19085
		public const short PineToilet = 5855;

		// Token: 0x04004A8E RID: 19086
		public const short PineWorkbench = 5856;

		// Token: 0x04004A8F RID: 19087
		public const short Fake_PineChest = 5857;

		// Token: 0x04004A90 RID: 19088
		public const short EasterBathtub = 5858;

		// Token: 0x04004A91 RID: 19089
		public const short EasterBed = 5859;

		// Token: 0x04004A92 RID: 19090
		public const short EasterBookcase = 5860;

		// Token: 0x04004A93 RID: 19091
		public const short EasterCandelabra = 5861;

		// Token: 0x04004A94 RID: 19092
		public const short EasterCandle = 5862;

		// Token: 0x04004A95 RID: 19093
		public const short EasterChair = 5863;

		// Token: 0x04004A96 RID: 19094
		public const short EasterChandelier = 5864;

		// Token: 0x04004A97 RID: 19095
		public const short EasterChest = 5865;

		// Token: 0x04004A98 RID: 19096
		public const short EasterClock = 5866;

		// Token: 0x04004A99 RID: 19097
		public const short EasterDoor = 5867;

		// Token: 0x04004A9A RID: 19098
		public const short EasterDresser = 5868;

		// Token: 0x04004A9B RID: 19099
		public const short EasterLamp = 5869;

		// Token: 0x04004A9C RID: 19100
		public const short EasterLantern = 5870;

		// Token: 0x04004A9D RID: 19101
		public const short EasterPiano = 5871;

		// Token: 0x04004A9E RID: 19102
		public const short EasterPlatform = 5872;

		// Token: 0x04004A9F RID: 19103
		public const short EasterSink = 5873;

		// Token: 0x04004AA0 RID: 19104
		public const short EasterSofa = 5874;

		// Token: 0x04004AA1 RID: 19105
		public const short EasterTable = 5875;

		// Token: 0x04004AA2 RID: 19106
		public const short EasterToilet = 5876;

		// Token: 0x04004AA3 RID: 19107
		public const short EasterWorkbench = 5877;

		// Token: 0x04004AA4 RID: 19108
		public const short Fake_EasterChest = 5878;

		// Token: 0x04004AA5 RID: 19109
		public const short StoneBathtub = 5879;

		// Token: 0x04004AA6 RID: 19110
		public const short StoneBed = 5880;

		// Token: 0x04004AA7 RID: 19111
		public const short StoneBookcase = 5881;

		// Token: 0x04004AA8 RID: 19112
		public const short StoneCandelabra = 5882;

		// Token: 0x04004AA9 RID: 19113
		public const short StoneCandle = 5883;

		// Token: 0x04004AAA RID: 19114
		public const short StoneChair = 5884;

		// Token: 0x04004AAB RID: 19115
		public const short StoneChandelier = 5885;

		// Token: 0x04004AAC RID: 19116
		public const short StoneChest = 5886;

		// Token: 0x04004AAD RID: 19117
		public const short StoneClock = 5887;

		// Token: 0x04004AAE RID: 19118
		public const short StoneDresser = 5888;

		// Token: 0x04004AAF RID: 19119
		public const short StoneLamp = 5889;

		// Token: 0x04004AB0 RID: 19120
		public const short StoneLantern = 5890;

		// Token: 0x04004AB1 RID: 19121
		public const short StonePiano = 5891;

		// Token: 0x04004AB2 RID: 19122
		public const short StoneSink = 5892;

		// Token: 0x04004AB3 RID: 19123
		public const short StoneSofa = 5893;

		// Token: 0x04004AB4 RID: 19124
		public const short StoneTable = 5894;

		// Token: 0x04004AB5 RID: 19125
		public const short StoneToilet = 5895;

		// Token: 0x04004AB6 RID: 19126
		public const short StoneWorkbench = 5896;

		// Token: 0x04004AB7 RID: 19127
		public const short Fake_StoneChest = 5897;

		// Token: 0x04004AB8 RID: 19128
		public const short JellyfishBathtub = 5898;

		// Token: 0x04004AB9 RID: 19129
		public const short JellyfishBed = 5899;

		// Token: 0x04004ABA RID: 19130
		public const short JellyfishBookcase = 5900;

		// Token: 0x04004ABB RID: 19131
		public const short JellyfishCandelabra = 5901;

		// Token: 0x04004ABC RID: 19132
		public const short JellyfishCandle = 5902;

		// Token: 0x04004ABD RID: 19133
		public const short JellyfishChair = 5903;

		// Token: 0x04004ABE RID: 19134
		public const short JellyfishChandelier = 5904;

		// Token: 0x04004ABF RID: 19135
		public const short JellyfishChest = 5905;

		// Token: 0x04004AC0 RID: 19136
		public const short JellyfishClock = 5906;

		// Token: 0x04004AC1 RID: 19137
		public const short JellyfishDoor = 5907;

		// Token: 0x04004AC2 RID: 19138
		public const short JellyfishDresser = 5908;

		// Token: 0x04004AC3 RID: 19139
		public const short JellyfishLamp = 5909;

		// Token: 0x04004AC4 RID: 19140
		public const short JellyfishLantern = 5910;

		// Token: 0x04004AC5 RID: 19141
		public const short JellyfishPiano = 5911;

		// Token: 0x04004AC6 RID: 19142
		public const short JellyfishPlatform = 5912;

		// Token: 0x04004AC7 RID: 19143
		public const short JellyfishSink = 5913;

		// Token: 0x04004AC8 RID: 19144
		public const short JellyfishSofa = 5914;

		// Token: 0x04004AC9 RID: 19145
		public const short JellyfishTable = 5915;

		// Token: 0x04004ACA RID: 19146
		public const short JellyfishToilet = 5916;

		// Token: 0x04004ACB RID: 19147
		public const short JellyfishWorkbench = 5917;

		// Token: 0x04004ACC RID: 19148
		public const short Fake_JellyfishChest = 5918;

		// Token: 0x04004ACD RID: 19149
		public const short PineTreeBlockWall = 5919;

		// Token: 0x04004ACE RID: 19150
		public const short EasterBlock = 5920;

		// Token: 0x04004ACF RID: 19151
		public const short EasterBlockWall = 5921;

		// Token: 0x04004AD0 RID: 19152
		public const short GothicBrick = 5922;

		// Token: 0x04004AD1 RID: 19153
		public const short GothicBrickWall = 5923;

		// Token: 0x04004AD2 RID: 19154
		public const short FlinxFurBlock = 5924;

		// Token: 0x04004AD3 RID: 19155
		public const short FlinxFurBlockWall = 5925;

		// Token: 0x04004AD4 RID: 19156
		public const short JellyfishBlock = 5926;

		// Token: 0x04004AD5 RID: 19157
		public const short JellyfishBlockWall = 5927;

		// Token: 0x04004AD6 RID: 19158
		public const short ToyBreakerBlock = 5928;

		// Token: 0x04004AD7 RID: 19159
		public const short PaintingRemix = 5929;

		// Token: 0x04004AD8 RID: 19160
		public const short PineWoodBlock = 5930;

		// Token: 0x04004AD9 RID: 19161
		public const short PineWoodBlockWall = 5931;

		// Token: 0x04004ADA RID: 19162
		public const short HarpyBathtub = 5932;

		// Token: 0x04004ADB RID: 19163
		public const short HarpyBed = 5933;

		// Token: 0x04004ADC RID: 19164
		public const short HarpyBookcase = 5934;

		// Token: 0x04004ADD RID: 19165
		public const short HarpyCandelabra = 5935;

		// Token: 0x04004ADE RID: 19166
		public const short HarpyCandle = 5936;

		// Token: 0x04004ADF RID: 19167
		public const short HarpyChair = 5937;

		// Token: 0x04004AE0 RID: 19168
		public const short HarpyChandelier = 5938;

		// Token: 0x04004AE1 RID: 19169
		public const short HarpyChest = 5939;

		// Token: 0x04004AE2 RID: 19170
		public const short HarpyClock = 5940;

		// Token: 0x04004AE3 RID: 19171
		public const short HarpyDoor = 5941;

		// Token: 0x04004AE4 RID: 19172
		public const short HarpyDresser = 5942;

		// Token: 0x04004AE5 RID: 19173
		public const short HarpyLamp = 5943;

		// Token: 0x04004AE6 RID: 19174
		public const short HarpyLantern = 5944;

		// Token: 0x04004AE7 RID: 19175
		public const short HarpyPiano = 5945;

		// Token: 0x04004AE8 RID: 19176
		public const short HarpyPlatform = 5946;

		// Token: 0x04004AE9 RID: 19177
		public const short HarpySink = 5947;

		// Token: 0x04004AEA RID: 19178
		public const short HarpySofa = 5948;

		// Token: 0x04004AEB RID: 19179
		public const short HarpyTable = 5949;

		// Token: 0x04004AEC RID: 19180
		public const short HarpyToilet = 5950;

		// Token: 0x04004AED RID: 19181
		public const short HarpyWorkbench = 5951;

		// Token: 0x04004AEE RID: 19182
		public const short Fake_HarpyChest = 5952;

		// Token: 0x04004AEF RID: 19183
		public const short HarpyBlock = 5953;

		// Token: 0x04004AF0 RID: 19184
		public const short HarpyBlockWall = 5954;

		// Token: 0x04004AF1 RID: 19185
		public const short CloudBathtub = 5955;

		// Token: 0x04004AF2 RID: 19186
		public const short CloudBed = 5956;

		// Token: 0x04004AF3 RID: 19187
		public const short CloudBookcase = 5957;

		// Token: 0x04004AF4 RID: 19188
		public const short CloudCandelabra = 5958;

		// Token: 0x04004AF5 RID: 19189
		public const short CloudCandle = 5959;

		// Token: 0x04004AF6 RID: 19190
		public const short CloudChair = 5960;

		// Token: 0x04004AF7 RID: 19191
		public const short CloudChandelier = 5961;

		// Token: 0x04004AF8 RID: 19192
		public const short CloudChest = 5962;

		// Token: 0x04004AF9 RID: 19193
		public const short CloudClock = 5963;

		// Token: 0x04004AFA RID: 19194
		public const short CloudDoor = 5964;

		// Token: 0x04004AFB RID: 19195
		public const short CloudDresser = 5965;

		// Token: 0x04004AFC RID: 19196
		public const short CloudLamp = 5966;

		// Token: 0x04004AFD RID: 19197
		public const short CloudLantern = 5967;

		// Token: 0x04004AFE RID: 19198
		public const short CloudPiano = 5968;

		// Token: 0x04004AFF RID: 19199
		public const short CloudSink = 5969;

		// Token: 0x04004B00 RID: 19200
		public const short CloudSofa = 5970;

		// Token: 0x04004B01 RID: 19201
		public const short CloudTable = 5971;

		// Token: 0x04004B02 RID: 19202
		public const short CloudToilet = 5972;

		// Token: 0x04004B03 RID: 19203
		public const short CloudWorkbench = 5973;

		// Token: 0x04004B04 RID: 19204
		public const short Fake_CloudChest = 5974;

		// Token: 0x04004B05 RID: 19205
		public const short MoonplateBathtub = 5975;

		// Token: 0x04004B06 RID: 19206
		public const short MoonplateBed = 5976;

		// Token: 0x04004B07 RID: 19207
		public const short MoonplateBookcase = 5977;

		// Token: 0x04004B08 RID: 19208
		public const short MoonplateCandelabra = 5978;

		// Token: 0x04004B09 RID: 19209
		public const short MoonplateCandle = 5979;

		// Token: 0x04004B0A RID: 19210
		public const short MoonplateChair = 5980;

		// Token: 0x04004B0B RID: 19211
		public const short MoonplateChandelier = 5981;

		// Token: 0x04004B0C RID: 19212
		public const short MoonplateChest = 5982;

		// Token: 0x04004B0D RID: 19213
		public const short MoonplateClock = 5983;

		// Token: 0x04004B0E RID: 19214
		public const short MoonplateDoor = 5984;

		// Token: 0x04004B0F RID: 19215
		public const short MoonplateDresser = 5985;

		// Token: 0x04004B10 RID: 19216
		public const short MoonplateLamp = 5986;

		// Token: 0x04004B11 RID: 19217
		public const short MoonplateLantern = 5987;

		// Token: 0x04004B12 RID: 19218
		public const short MoonplatePiano = 5988;

		// Token: 0x04004B13 RID: 19219
		public const short MoonplatePlatform = 5989;

		// Token: 0x04004B14 RID: 19220
		public const short MoonplateSink = 5990;

		// Token: 0x04004B15 RID: 19221
		public const short MoonplateSofa = 5991;

		// Token: 0x04004B16 RID: 19222
		public const short MoonplateTable = 5992;

		// Token: 0x04004B17 RID: 19223
		public const short MoonplateToilet = 5993;

		// Token: 0x04004B18 RID: 19224
		public const short MoonplateWorkbench = 5994;

		// Token: 0x04004B19 RID: 19225
		public const short Fake_MoonplateChest = 5995;

		// Token: 0x04004B1A RID: 19226
		public const short MoonplateBlock = 5996;

		// Token: 0x04004B1B RID: 19227
		public const short MoonplateBlockWall = 5997;

		// Token: 0x04004B1C RID: 19228
		public const short LibrarianBathtub = 5998;

		// Token: 0x04004B1D RID: 19229
		public const short LibrarianBed = 5999;

		// Token: 0x04004B1E RID: 19230
		public const short LibrarianBookcase = 6000;

		// Token: 0x04004B1F RID: 19231
		public const short LibrarianCandelabra = 6001;

		// Token: 0x04004B20 RID: 19232
		public const short LibrarianCandle = 6002;

		// Token: 0x04004B21 RID: 19233
		public const short LibrarianChair = 6003;

		// Token: 0x04004B22 RID: 19234
		public const short LibrarianChandelier = 6004;

		// Token: 0x04004B23 RID: 19235
		public const short LibrarianChest = 6005;

		// Token: 0x04004B24 RID: 19236
		public const short LibrarianClock = 6006;

		// Token: 0x04004B25 RID: 19237
		public const short LibrarianDoor = 6007;

		// Token: 0x04004B26 RID: 19238
		public const short LibrarianDresser = 6008;

		// Token: 0x04004B27 RID: 19239
		public const short LibrarianLamp = 6009;

		// Token: 0x04004B28 RID: 19240
		public const short LibrarianLantern = 6010;

		// Token: 0x04004B29 RID: 19241
		public const short LibrarianPiano = 6011;

		// Token: 0x04004B2A RID: 19242
		public const short LibrarianPlatform = 6012;

		// Token: 0x04004B2B RID: 19243
		public const short LibrarianSink = 6013;

		// Token: 0x04004B2C RID: 19244
		public const short LibrarianSofa = 6014;

		// Token: 0x04004B2D RID: 19245
		public const short LibrarianTable = 6015;

		// Token: 0x04004B2E RID: 19246
		public const short LibrarianToilet = 6016;

		// Token: 0x04004B2F RID: 19247
		public const short LibrarianWorkbench = 6017;

		// Token: 0x04004B30 RID: 19248
		public const short Fake_LibrarianChest = 6018;

		// Token: 0x04004B31 RID: 19249
		public const short LibrarianBlock = 6019;

		// Token: 0x04004B32 RID: 19250
		public const short LibrarianBlockWall = 6020;

		// Token: 0x04004B33 RID: 19251
		public const short SpikeBathtub = 6021;

		// Token: 0x04004B34 RID: 19252
		public const short SpikeBed = 6022;

		// Token: 0x04004B35 RID: 19253
		public const short SpikeBookcase = 6023;

		// Token: 0x04004B36 RID: 19254
		public const short SpikeCandelabra = 6024;

		// Token: 0x04004B37 RID: 19255
		public const short SpikeCandle = 6025;

		// Token: 0x04004B38 RID: 19256
		public const short SpikeChair = 6026;

		// Token: 0x04004B39 RID: 19257
		public const short SpikeChandelier = 6027;

		// Token: 0x04004B3A RID: 19258
		public const short SpikeChest = 6028;

		// Token: 0x04004B3B RID: 19259
		public const short SpikeClock = 6029;

		// Token: 0x04004B3C RID: 19260
		public const short SpikeDoor = 6030;

		// Token: 0x04004B3D RID: 19261
		public const short SpikeDresser = 6031;

		// Token: 0x04004B3E RID: 19262
		public const short SpikeLamp = 6032;

		// Token: 0x04004B3F RID: 19263
		public const short SpikeLantern = 6033;

		// Token: 0x04004B40 RID: 19264
		public const short SpikePiano = 6034;

		// Token: 0x04004B41 RID: 19265
		public const short SpikePlatform = 6035;

		// Token: 0x04004B42 RID: 19266
		public const short SpikeSink = 6036;

		// Token: 0x04004B43 RID: 19267
		public const short SpikeSofa = 6037;

		// Token: 0x04004B44 RID: 19268
		public const short SpikeTable = 6038;

		// Token: 0x04004B45 RID: 19269
		public const short SpikeToilet = 6039;

		// Token: 0x04004B46 RID: 19270
		public const short SpikeWorkbench = 6040;

		// Token: 0x04004B47 RID: 19271
		public const short Fake_SpikeChest = 6041;

		// Token: 0x04004B48 RID: 19272
		public const short SpikeBlock = 6042;

		// Token: 0x04004B49 RID: 19273
		public const short SpikeBlockWall = 6043;

		// Token: 0x04004B4A RID: 19274
		public const short OfficeBathtub = 6044;

		// Token: 0x04004B4B RID: 19275
		public const short OfficeBed = 6045;

		// Token: 0x04004B4C RID: 19276
		public const short OfficeBookcase = 6046;

		// Token: 0x04004B4D RID: 19277
		public const short OfficeCandelabra = 6047;

		// Token: 0x04004B4E RID: 19278
		public const short OfficeCandle = 6048;

		// Token: 0x04004B4F RID: 19279
		public const short OfficeChair = 6049;

		// Token: 0x04004B50 RID: 19280
		public const short OfficeChandelier = 6050;

		// Token: 0x04004B51 RID: 19281
		public const short OfficeChest = 6051;

		// Token: 0x04004B52 RID: 19282
		public const short OfficeClock = 6052;

		// Token: 0x04004B53 RID: 19283
		public const short OfficeDoor = 6053;

		// Token: 0x04004B54 RID: 19284
		public const short OfficeDresser = 6054;

		// Token: 0x04004B55 RID: 19285
		public const short OfficeLamp = 6055;

		// Token: 0x04004B56 RID: 19286
		public const short OfficeLantern = 6056;

		// Token: 0x04004B57 RID: 19287
		public const short OfficePiano = 6057;

		// Token: 0x04004B58 RID: 19288
		public const short OfficePlatform = 6058;

		// Token: 0x04004B59 RID: 19289
		public const short OfficeSink = 6059;

		// Token: 0x04004B5A RID: 19290
		public const short OfficeSofa = 6060;

		// Token: 0x04004B5B RID: 19291
		public const short OfficeTable = 6061;

		// Token: 0x04004B5C RID: 19292
		public const short OfficeToilet = 6062;

		// Token: 0x04004B5D RID: 19293
		public const short OfficeWorkbench = 6063;

		// Token: 0x04004B5E RID: 19294
		public const short Fake_OfficeChest = 6064;

		// Token: 0x04004B5F RID: 19295
		public const short OfficeBlock = 6065;

		// Token: 0x04004B60 RID: 19296
		public const short OfficeBlockWall = 6066;

		// Token: 0x04004B61 RID: 19297
		public const short ForbiddenBathtub = 6067;

		// Token: 0x04004B62 RID: 19298
		public const short ForbiddenBed = 6068;

		// Token: 0x04004B63 RID: 19299
		public const short ForbiddenBookcase = 6069;

		// Token: 0x04004B64 RID: 19300
		public const short ForbiddenCandelabra = 6070;

		// Token: 0x04004B65 RID: 19301
		public const short ForbiddenCandle = 6071;

		// Token: 0x04004B66 RID: 19302
		public const short ForbiddenChair = 6072;

		// Token: 0x04004B67 RID: 19303
		public const short ForbiddenChandelier = 6073;

		// Token: 0x04004B68 RID: 19304
		public const short ForbiddenChest = 6074;

		// Token: 0x04004B69 RID: 19305
		public const short ForbiddenClock = 6075;

		// Token: 0x04004B6A RID: 19306
		public const short ForbiddenDoor = 6076;

		// Token: 0x04004B6B RID: 19307
		public const short ForbiddenDresser = 6077;

		// Token: 0x04004B6C RID: 19308
		public const short ForbiddenLamp = 6078;

		// Token: 0x04004B6D RID: 19309
		public const short ForbiddenLantern = 6079;

		// Token: 0x04004B6E RID: 19310
		public const short ForbiddenPiano = 6080;

		// Token: 0x04004B6F RID: 19311
		public const short ForbiddenPlatform = 6081;

		// Token: 0x04004B70 RID: 19312
		public const short ForbiddenSink = 6082;

		// Token: 0x04004B71 RID: 19313
		public const short ForbiddenSofa = 6083;

		// Token: 0x04004B72 RID: 19314
		public const short ForbiddenTable = 6084;

		// Token: 0x04004B73 RID: 19315
		public const short ForbiddenToilet = 6085;

		// Token: 0x04004B74 RID: 19316
		public const short ForbiddenWorkbench = 6086;

		// Token: 0x04004B75 RID: 19317
		public const short Fake_ForbiddenChest = 6087;

		// Token: 0x04004B76 RID: 19318
		public const short ForbiddenBlock = 6088;

		// Token: 0x04004B77 RID: 19319
		public const short ForbiddenBlockWall = 6089;

		// Token: 0x04004B78 RID: 19320
		public const short WaterBathtub = 6090;

		// Token: 0x04004B79 RID: 19321
		public const short WaterBed = 6091;

		// Token: 0x04004B7A RID: 19322
		public const short WaterBookcase = 6092;

		// Token: 0x04004B7B RID: 19323
		public const short WaterCandelabra = 6093;

		// Token: 0x04004B7C RID: 19324
		public const short WaterFurnitureCandle = 6094;

		// Token: 0x04004B7D RID: 19325
		public const short WaterChair = 6095;

		// Token: 0x04004B7E RID: 19326
		public const short WaterChandelier = 6096;

		// Token: 0x04004B7F RID: 19327
		public const short WaterClock = 6097;

		// Token: 0x04004B80 RID: 19328
		public const short WaterDoor = 6098;

		// Token: 0x04004B81 RID: 19329
		public const short WaterDresser = 6099;

		// Token: 0x04004B82 RID: 19330
		public const short WaterLamp = 6100;

		// Token: 0x04004B83 RID: 19331
		public const short WaterLantern = 6101;

		// Token: 0x04004B84 RID: 19332
		public const short WaterPiano = 6102;

		// Token: 0x04004B85 RID: 19333
		public const short WaterPlatform = 6103;

		// Token: 0x04004B86 RID: 19334
		public const short WaterSink = 6104;

		// Token: 0x04004B87 RID: 19335
		public const short WaterSofa = 6105;

		// Token: 0x04004B88 RID: 19336
		public const short WaterTable = 6106;

		// Token: 0x04004B89 RID: 19337
		public const short WaterToilet = 6107;

		// Token: 0x04004B8A RID: 19338
		public const short WaterWorkbench = 6108;

		// Token: 0x04004B8B RID: 19339
		public const short WaterBlock = 6109;

		// Token: 0x04004B8C RID: 19340
		public const short WaterBlockWall = 6110;

		// Token: 0x04004B8D RID: 19341
		public const short BoulderBathtub = 6111;

		// Token: 0x04004B8E RID: 19342
		public const short BoulderBed = 6112;

		// Token: 0x04004B8F RID: 19343
		public const short BoulderBookcase = 6113;

		// Token: 0x04004B90 RID: 19344
		public const short BoulderCandelabra = 6114;

		// Token: 0x04004B91 RID: 19345
		public const short BoulderCandle = 6115;

		// Token: 0x04004B92 RID: 19346
		public const short BoulderChair = 6116;

		// Token: 0x04004B93 RID: 19347
		public const short BoulderChandelier = 6117;

		// Token: 0x04004B94 RID: 19348
		public const short BoulderChest = 6118;

		// Token: 0x04004B95 RID: 19349
		public const short BoulderClock = 6119;

		// Token: 0x04004B96 RID: 19350
		public const short BoulderDoor = 6120;

		// Token: 0x04004B97 RID: 19351
		public const short BoulderDresser = 6121;

		// Token: 0x04004B98 RID: 19352
		public const short BoulderLamp = 6122;

		// Token: 0x04004B99 RID: 19353
		public const short BoulderLantern = 6123;

		// Token: 0x04004B9A RID: 19354
		public const short BoulderPiano = 6124;

		// Token: 0x04004B9B RID: 19355
		public const short BoulderPlatform = 6125;

		// Token: 0x04004B9C RID: 19356
		public const short BoulderSink = 6126;

		// Token: 0x04004B9D RID: 19357
		public const short BoulderSofa = 6127;

		// Token: 0x04004B9E RID: 19358
		public const short BoulderTable = 6128;

		// Token: 0x04004B9F RID: 19359
		public const short BoulderToilet = 6129;

		// Token: 0x04004BA0 RID: 19360
		public const short BoulderWorkbench = 6130;

		// Token: 0x04004BA1 RID: 19361
		public const short Fake_BoulderChest = 6131;

		// Token: 0x04004BA2 RID: 19362
		public const short BoulderBlock = 6132;

		// Token: 0x04004BA3 RID: 19363
		public const short BoulderBlockWall = 6133;

		// Token: 0x04004BA4 RID: 19364
		public const short DamagingSpikeBlock = 6134;

		// Token: 0x04004BA5 RID: 19365
		public const short DemonAltarIcon = 6135;

		// Token: 0x04004BA6 RID: 19366
		public const short CrimsonAltarIcon = 6136;

		// Token: 0x04004BA7 RID: 19367
		public const short LunasHead = 6137;

		// Token: 0x04004BA8 RID: 19368
		public const short LunasBody = 6138;

		// Token: 0x04004BA9 RID: 19369
		public const short LunasLegs = 6139;

		// Token: 0x04004BAA RID: 19370
		public const short LunasWings = 6140;

		// Token: 0x04004BAB RID: 19371
		public const short LunasCloak = 6141;

		// Token: 0x04004BAC RID: 19372
		public const short PalworldChilletEgg = 6142;

		// Token: 0x04004BAD RID: 19373
		public const short Deprecated6143 = 6143;

		// Token: 0x04004BAE RID: 19374
		public const short MusicBoxSkeletron = 6144;

		// Token: 0x04004BAF RID: 19375
		public const short MusicBoxRainbowBoulder = 6145;

		// Token: 0x04004BB0 RID: 19376
		public const short MusicBoxSilence = 6146;

		// Token: 0x04004BB1 RID: 19377
		public const short GiantTiki = 6147;

		// Token: 0x04004BB2 RID: 19378
		public const short PalworldMinionTrustyCattiva = 6148;

		// Token: 0x04004BB3 RID: 19379
		public const short PalworldMinionTrustyFoxsparks = 6149;

		// Token: 0x04004BB4 RID: 19380
		public const short PalworldMountTrustyChillet = 6150;

		// Token: 0x04004BB5 RID: 19381
		public const short PalworldMountTrustyChilletIgnis = 6151;

		// Token: 0x04004BB6 RID: 19382
		public const short DaybloomStaff = 6152;

		// Token: 0x04004BB7 RID: 19383
		public const short GlacierFang = 6153;

		// Token: 0x04004BB8 RID: 19384
		public const short Petalstorm = 6154;

		// Token: 0x04004BB9 RID: 19385
		public const short LightningStrike = 6155;

		// Token: 0x04004BBA RID: 19386
		public const short SilverBracer = 6156;

		// Token: 0x04004BBB RID: 19387
		public const short SnakeBand = 6157;

		// Token: 0x04004BBC RID: 19388
		public const short MobiusStrip = 6158;

		// Token: 0x04004BBD RID: 19389
		public const short WickedArmlet = 6159;

		// Token: 0x04004BBE RID: 19390
		public const short SharpBarb = 6160;

		// Token: 0x04004BBF RID: 19391
		public const short ClayPotMinion = 6161;

		// Token: 0x04004BC0 RID: 19392
		public const short OuroborosRing = 6162;

		// Token: 0x04004BC1 RID: 19393
		public const short TwilightGrasp = 6163;

		// Token: 0x04004BC2 RID: 19394
		public const short ForbiddenMinion = 6164;

		// Token: 0x04004BC3 RID: 19395
		public const short PoisonBarb = 6165;

		// Token: 0x04004BC4 RID: 19396
		public const short HarpyCharm = 6166;

		// Token: 0x04004BC5 RID: 19397
		public const short SnappingStone = 6167;

		// Token: 0x04004BC6 RID: 19398
		public const short AmmoCycler4 = 6168;

		// Token: 0x04004BC7 RID: 19399
		public const short AmmoCyclerFullInv = 6169;

		// Token: 0x04004BC8 RID: 19400
		public const short TimerCrit = 6170;

		// Token: 0x04004BC9 RID: 19401
		public const short BejeweledStaff = 6171;

		// Token: 0x04004BCA RID: 19402
		public const short HeavySling = 6172;

		// Token: 0x04004BCB RID: 19403
		public const short ArcSurge = 6173;

		// Token: 0x04004BCC RID: 19404
		public const short PalworldTrustyDigtoise = 6174;

		// Token: 0x04004BCD RID: 19405
		public const short ScoutSling = 6175;

		// Token: 0x04004BCE RID: 19406
		public const short TemplarSling = 6176;

		// Token: 0x04004BCF RID: 19407
		public const short RoyalGuardHarness = 6177;

		// Token: 0x04004BD0 RID: 19408
		public const short Pyroclast = 6178;

		// Token: 0x04004BD1 RID: 19409
		public const short ArmletOfRuin = 6179;

		// Token: 0x04004BD2 RID: 19410
		public const short SeraphNecklace = 6180;

		// Token: 0x04004BD3 RID: 19411
		public const short PhoenixQuiver = 6181;

		// Token: 0x04004BD4 RID: 19412
		public const short WickedClaws = 6182;

		// Token: 0x04004BD5 RID: 19413
		public const short SilverShield = 6183;

		// Token: 0x04004BD6 RID: 19414
		public const short SweetBarb = 6184;

		// Token: 0x04004BD7 RID: 19415
		public const short CatalystBand = 6185;

		// Token: 0x04004BD8 RID: 19416
		public const short DruidicSerpentCloak = 6186;

		// Token: 0x04004BD9 RID: 19417
		public const short CrossedHeartNecklace = 6187;

		// Token: 0x04004BDA RID: 19418
		public const short RestorationShield = 6188;

		// Token: 0x04004BDB RID: 19419
		public const short MysticArtsSash = 6189;

		// Token: 0x04004BDC RID: 19420
		public const short OldStyleParkourBook = 6190;

		// Token: 0x04004BDD RID: 19421
		public const short PalworldLittleKinshipPeach = 6191;

		// Token: 0x04004BDE RID: 19422
		public const short PalworldKinshipPeach = 6192;

		// Token: 0x04004BDF RID: 19423
		public const short AmmoCyclerRandom = 6193;

		// Token: 0x04004BE0 RID: 19424
		public const short AmmoCyclerNoCycle = 6194;

		// Token: 0x04004BE1 RID: 19425
		public const short OldStyleParkourBookInactive = 6195;

		// Token: 0x04004BE2 RID: 19426
		public static readonly short Count = 6196;

		// Token: 0x04004BE3 RID: 19427
		public static readonly IdDictionary Search = IdDictionary.Create<ItemID, short>();

		// Token: 0x02000416 RID: 1046
		public struct BannerEffect
		{
			// Token: 0x06002993 RID: 10643 RVA: 0x0056CA40 File Offset: 0x0056AC40
			public BannerEffect(float strength = 1f)
			{
				float output = 1f + strength * 0.5f;
				float output2 = 1f + strength;
				this.DamageDealt = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
				{
					new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, output),
					new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, output2)
				});
				float num = 1f / (strength + 1f);
				float output3 = (1f + num) / 2f;
				this.DamageReceived = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
				{
					new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, output3),
					new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, num)
				});
				this.Enabled = (strength != 0f);
			}

			// Token: 0x06002994 RID: 10644 RVA: 0x0056CAFA File Offset: 0x0056ACFA
			public BannerEffect(GameDifficultyData.LinearCurve damageDealt, GameDifficultyData.LinearCurve damageReceived)
			{
				this.DamageDealt = damageDealt;
				this.DamageReceived = damageReceived;
				this.Enabled = true;
			}

			// Token: 0x04004BE4 RID: 19428
			public static readonly ItemID.BannerEffect None = new ItemID.BannerEffect(0f);

			// Token: 0x04004BE5 RID: 19429
			public static readonly ItemID.BannerEffect Reduced = new ItemID.BannerEffect(0.2f);

			// Token: 0x04004BE6 RID: 19430
			public readonly GameDifficultyData.LinearCurve DamageDealt;

			// Token: 0x04004BE7 RID: 19431
			public readonly GameDifficultyData.LinearCurve DamageReceived;

			// Token: 0x04004BE8 RID: 19432
			public readonly bool Enabled;
		}

		// Token: 0x02000417 RID: 1047
		public class Sets
		{
			// Token: 0x06002996 RID: 10646 RVA: 0x0056CB34 File Offset: 0x0056AD34
			public static void PostSetupContent()
			{
				for (int i = 0; i < (int)ItemID.Count; i++)
				{
					Item item = ContentSamples.ItemsByType[i];
					int tileType = -1;
					short tileStyle = 0;
					if (item.createTile >= 0)
					{
						tileType = item.createTile;
					}
					if (item.placeStyle >= 0)
					{
						tileStyle = (short)item.placeStyle;
					}
					ItemID.Sets.DerivedPlacementDetails[i] = new PlacementDetails
					{
						tileType = tileType,
						tileStyle = tileStyle
					};
				}
			}

			// Token: 0x04004BE9 RID: 19433
			public static SetFactory Factory = new SetFactory((int)ItemID.Count);

			// Token: 0x04004BEA RID: 19434
			public static PlacementDetails[] DerivedPlacementDetails = ItemID.Sets.Factory.CreateCustomSet<PlacementDetails>(new PlacementDetails
			{
				tileType = -1,
				tileStyle = 0
			}, new object[0]);

			// Token: 0x04004BEB RID: 19435
			public static List<int> ItemsThatAreProcessedAfterNormalContentSample = new List<int>
			{
				1533,
				1534,
				1535,
				1536,
				1537
			};

			// Token: 0x04004BEC RID: 19436
			public static bool[] DualEquipArmor = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				205,
				5004,
				4955
			});

			// Token: 0x04004BED RID: 19437
			public static bool[] ReceivesDiagonalCorrectionAsFakeFish = ItemID.Sets.Factory.CreateBoolSet(true, new int[]
			{
				2342
			});

			// Token: 0x04004BEE RID: 19438
			public static int[] AccessoryIncompatibilityType = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				6168,
				6168,
				6169,
				6168,
				6194,
				6168,
				6193,
				6168
			});

			// Token: 0x04004BEF RID: 19439
			public static bool[] ShootsOnUseRelease = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				198,
				3764,
				200,
				3766,
				4258,
				4259,
				201,
				3767,
				199,
				3765,
				203,
				3769,
				202,
				3768,
				5535,
				5536,
				5670,
				5671,
				671,
				3772,
				3352
			});

			// Token: 0x04004BF0 RID: 19440
			public static bool[] IsLavaImmuneRegardlessOfRarity = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				318,
				312,
				173,
				174,
				175,
				4422,
				2701,
				205,
				206,
				207,
				1128,
				2340,
				2739,
				2492,
				1127,
				85,
				581,
				582
			});

			// Token: 0x04004BF1 RID: 19441
			public static bool[] ItemsThatAllowRepeatedRightClick = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				3384,
				3858,
				3852
			});

			// Token: 0x04004BF2 RID: 19442
			public static bool[] ItemsThatCountAsBombsForDemolitionistToSpawn = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				168,
				2586,
				3116,
				166,
				235,
				3115,
				167,
				2896,
				3547,
				3196,
				4423,
				1130,
				1168,
				4824,
				4825,
				4826,
				4827,
				4908,
				4909,
				5594,
				5595
			});

			// Token: 0x04004BF3 RID: 19443
			public static bool[] RapidAttackBonusDamage = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				2608,
				3349,
				672
			});

			// Token: 0x04004BF4 RID: 19444
			public static bool[] ItemsThatShouldNotBeInInventory = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				58,
				184,
				1734,
				1735,
				1867,
				1868,
				3453,
				3454,
				3455,
				4143,
				5013,
				6135,
				6136
			});

			// Token: 0x04004BF5 RID: 19445
			public static bool[] DrawUnsafeIndicator = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				5363,
				5365,
				5366,
				5367,
				5368,
				5369,
				5370,
				5371,
				5372,
				5373,
				5376,
				5375,
				5374,
				3988,
				5384,
				5532,
				5533,
				5545,
				5546
			});

			// Token: 0x04004BF6 RID: 19446
			public static bool[] CanBeExtractinated = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				424,
				1103,
				2339,
				2338,
				2337,
				1124,
				5395,
				4090,
				173
			});

			// Token: 0x04004BF7 RID: 19447
			public static bool[] UsesBetterMeleeItemLocation = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				426
			});

			// Token: 0x04004BF8 RID: 19448
			public static bool[] UsesHandPositionForItemLocationOnDisplayDolls = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				65,
				724,
				1827,
				3352
			});

			// Token: 0x04004BF9 RID: 19449
			public static bool[] WorksInVoidBag = ItemID.Sets.Factory.CreateBoolSet(true, new int[]
			{
				4346,
				5095
			});

			// Token: 0x04004BFA RID: 19450
			public static bool[] GrassSeeds = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				62,
				59,
				2171,
				369,
				195,
				194,
				5214
			});

			// Token: 0x04004BFB RID: 19451
			public static bool[] Moss = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				4349,
				4350,
				4351,
				4352,
				4353,
				4354,
				4377,
				4378,
				4389,
				5127,
				5128
			});

			// Token: 0x04004BFC RID: 19452
			public static int[] ShimmerTransformToItem = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				3460,
				947,
				947,
				1106,
				1106,
				366,
				366,
				1105,
				1105,
				365,
				365,
				1104,
				1104,
				364,
				364,
				702,
				702,
				13,
				13,
				701,
				701,
				14,
				14,
				700,
				700,
				11,
				11,
				699,
				699,
				12,
				12,
				133,
				133,
				3,
				3,
				2,
				5574,
				5575,
				182,
				178,
				178,
				179,
				179,
				177,
				177,
				180,
				180,
				181,
				181,
				133,
				4843,
				182,
				4836,
				182,
				4842,
				178,
				4835,
				178,
				4841,
				179,
				4834,
				179,
				4840,
				177,
				4833,
				177,
				4832,
				180,
				4839,
				180,
				4838,
				181,
				4831,
				181,
				4844,
				999,
				4837,
				999,
				620,
				9,
				619,
				9,
				911,
				9,
				621,
				9,
				2503,
				9,
				2504,
				9,
				2260,
				9,
				1729,
				9,
				5215,
				9,
				9,
				2,
				3271,
				169,
				3272,
				169,
				3276,
				370,
				3274,
				370,
				3339,
				408,
				3338,
				408,
				3277,
				1246,
				3275,
				1246,
				1127,
				1124,
				1125,
				1124,
				4503,
				5363,
				30,
				5546,
				1723,
				5545,
				134,
				5417,
				137,
				5419,
				139,
				5421,
				141,
				5423,
				143,
				5425,
				145,
				5427,
				415,
				5429,
				416,
				5431,
				192,
				5433,
				214,
				5435,
				135,
				5365,
				1379,
				5367,
				1378,
				5366,
				140,
				5368,
				1381,
				5370,
				1380,
				5369,
				138,
				5371,
				1383,
				5373,
				1382,
				5372,
				1102,
				5376,
				3340,
				5375,
				3273,
				5374,
				664,
				593,
				593,
				5349,
				724,
				670,
				670,
				1319,
				1319,
				6153,
				6153,
				724,
				3982,
				3203,
				3983,
				3204,
				3984,
				3205,
				3985,
				3206,
				4406,
				4405,
				3981,
				2336,
				3986,
				3207,
				3980,
				2335,
				3987,
				3208,
				4878,
				4877,
				4408,
				4407,
				5003,
				5002,
				3979,
				2334,
				3064,
				5381,
				3086,
				3081,
				3081,
				3086,
				1534,
				1529,
				1535,
				1530,
				1536,
				1531,
				1537,
				1532,
				4714,
				4712,
				1533,
				1528,
				206,
				207,
				207,
				1128,
				1128,
				206,
				832,
				4281,
				5295,
				5519,
				5519,
				5295,
				5438,
				5518,
				3818,
				3824,
				3824,
				3832,
				3832,
				3829,
				3829,
				3818,
				3819,
				3825,
				3825,
				3833,
				3833,
				3830,
				3830,
				3819,
				3820,
				3826,
				3826,
				3834,
				3834,
				3831,
				3831,
				3820,
				960,
				228,
				961,
				229,
				962,
				230,
				228,
				960,
				229,
				961,
				230,
				962,
				956,
				102,
				957,
				101,
				958,
				100,
				102,
				956,
				101,
				957,
				100,
				958,
				959,
				151,
				151,
				959,
				955,
				92,
				92,
				955,
				954,
				90,
				90,
				954,
				3093,
				4345,
				4345,
				3093,
				215,
				5346,
				5356,
				5346,
				3000,
				5482,
				5482,
				2999,
				2999,
				3000,
				332,
				2196,
				411,
				410,
				410,
				411,
				1725,
				276,
				276,
				1725,
				2886,
				66,
				67,
				66,
				195,
				194,
				194,
				195,
				4389,
				5128,
				4377,
				5128,
				4378,
				5128,
				4354,
				5128,
				5127,
				5128,
				8,
				5353,
				427,
				5353,
				3004,
				5353,
				523,
				5353,
				433,
				5353,
				429,
				5353,
				974,
				5353,
				1333,
				5353,
				1245,
				5353,
				3114,
				5353,
				430,
				5353,
				3045,
				5353,
				428,
				5353,
				2274,
				5353,
				431,
				5353,
				432,
				5353,
				4383,
				5353,
				4384,
				5353,
				4385,
				5353,
				4386,
				5353,
				4387,
				5353,
				4388,
				5353,
				5293,
				5353,
				966,
				5357,
				52,
				5347,
				280,
				277,
				1304,
				215,
				40,
				5348,
				265,
				5348,
				931,
				5380,
				1614,
				5380,
				848,
				857,
				857,
				848,
				866,
				934,
				934,
				866,
				532,
				5355,
				3225,
				159,
				3120,
				3096,
				3096,
				3037,
				3037,
				3120,
				2373,
				2374,
				2374,
				2375,
				2375,
				2373,
				855,
				3033,
				854,
				855,
				3033,
				854,
				490,
				491,
				491,
				489,
				489,
				2998,
				2998,
				490,
				892,
				886,
				886,
				892,
				885,
				887,
				887,
				885,
				891,
				890,
				890,
				891,
				893,
				889,
				889,
				893,
				888,
				3781,
				3781,
				888,
				1322,
				906,
				906,
				1322,
				351,
				353,
				3187,
				3188,
				3188,
				3189,
				3189,
				3187,
				531,
				5336,
				29,
				5337,
				1291,
				5338,
				109,
				5339,
				4414,
				5340,
				2895,
				5341,
				2222,
				5343,
				4009,
				5342,
				4282,
				5342,
				4290,
				5342,
				4291,
				5342,
				4293,
				5342,
				4286,
				5342,
				4295,
				5342,
				4284,
				5342,
				4289,
				5342,
				4285,
				5342,
				4296,
				5342,
				4292,
				5342,
				4294,
				5342,
				4283,
				5342,
				4287,
				5342,
				4288,
				5342,
				4297,
				5342,
				5278,
				5342,
				5277,
				5342,
				3186,
				5492,
				2693,
				5493,
				60,
				5,
				2887,
				5,
				1326,
				5335,
				779,
				5134,
				3031,
				5364,
				5364,
				3031,
				2610,
				5495,
				782,
				784,
				784,
				782,
				1146,
				1147,
				1147,
				1148,
				1148,
				1149,
				1149,
				1146,
				2261,
				2262,
				2262,
				2261,
				4907,
				4871,
				4871,
				4907,
				3015,
				3016,
				3016,
				3015,
				953,
				975,
				975,
				953,
				4919,
				5653,
				4916,
				5653,
				4875,
				5653,
				4921,
				5653,
				4918,
				5653,
				4876,
				5653,
				4920,
				5653,
				4917,
				5653,
				4951,
				5653,
				5652,
				5653,
				5523,
				5654,
				5654,
				5523,
				4956,
				5669,
				136,
				1390,
				1390,
				1391,
				1391,
				1392,
				1392,
				1393,
				1393,
				1394,
				1394,
				1395,
				1395,
				136,
				3621,
				5674,
				3633,
				5675,
				3634,
				5676,
				3635,
				5677,
				3636,
				5678,
				3637,
				5679,
				824,
				5996,
				5996,
				824,
				576,
				6146,
				825,
				5997,
				5997,
				825
			});

			// Token: 0x04004BFD RID: 19453
			public static int[] ShimmerCountsAsItem = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				5358,
				5437,
				5361,
				5437,
				5360,
				5437,
				5359,
				5437,
				5455,
				5323,
				6195,
				6190
			});

			// Token: 0x04004BFE RID: 19454
			public static int[] ShimmerCountsAsItemForDecraft = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				5669,
				4956
			});

			// Token: 0x04004BFF RID: 19455
			public static bool[] ShimmerPostMoonlord = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				1326,
				779,
				3031,
				5364,
				784,
				782
			});

			// Token: 0x04004C00 RID: 19456
			public static int[] OverflowProtectionTimeOffset = ItemID.Sets.Factory.CreateIntSet(0, new int[]
			{
				2,
				200,
				3,
				150,
				61,
				150,
				836,
				150,
				409,
				150,
				593,
				200,
				664,
				100,
				834,
				100,
				833,
				100,
				835,
				100,
				169,
				100,
				370,
				100,
				1246,
				100,
				408,
				100,
				3271,
				150,
				3277,
				150,
				3339,
				150,
				3276,
				150,
				3272,
				150,
				3274,
				150,
				3275,
				150,
				3338,
				150,
				176,
				100,
				172,
				200,
				424,
				50,
				1103,
				50,
				3087,
				100,
				3066,
				100
			});

			// Token: 0x04004C01 RID: 19457
			public static int[] ItemsForStuffCannon = new int[]
			{
				2,
				3,
				61,
				836,
				409,
				593,
				664,
				169,
				370,
				1246,
				408,
				3271,
				3277,
				3339,
				3276,
				3272,
				3274,
				3275,
				3338,
				176,
				172,
				424,
				1103,
				3087,
				3066,
				9,
				2503,
				2504,
				619,
				911,
				621,
				620,
				1727,
				276,
				4564,
				751,
				1124,
				1125,
				824,
				129,
				131,
				607,
				594,
				883,
				414,
				413,
				609,
				4050,
				192,
				412
			};

			// Token: 0x04004C02 RID: 19458
			public static bool?[] CanBeQuickusedOnGamepad = ItemID.Sets.Factory.CreateCustomSet<bool?>(null, new object[]
			{
				50,
				true,
				3199,
				true,
				3124,
				true,
				2350,
				true,
				2351,
				true,
				29,
				true,
				109,
				true,
				1291,
				true,
				4870,
				true,
				5358,
				true,
				5359,
				true,
				5360,
				true,
				5361,
				true,
				4263,
				true,
				4819,
				true
			});

			// Token: 0x04004C03 RID: 19459
			public static bool?[] ForcesBreaksSleeping = ItemID.Sets.Factory.CreateCustomSet<bool?>(null, new object[]
			{
				1991,
				true,
				4821,
				true,
				3183,
				true
			});

			// Token: 0x04004C04 RID: 19460
			public static bool[] SkipsInitialUseSound = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				2350,
				4870
			});

			// Token: 0x04004C05 RID: 19461
			public static bool?[] NetUseSoundSync = ItemID.Sets.Factory.CreateCustomSet<bool?>(null, new object[0]);

			// Token: 0x04004C06 RID: 19462
			public static bool[] UsesCursedByPlanteraTooltip = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				1533,
				1534,
				1535,
				1536,
				1537,
				4714
			});

			// Token: 0x04004C07 RID: 19463
			public static bool[] IsAKite = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				4367,
				4368,
				4369,
				4370,
				4371,
				4379,
				4610,
				4611,
				4612,
				4613,
				4648,
				4649,
				4650,
				4651,
				4669,
				4670,
				4671,
				4674,
				4675,
				4676,
				4677,
				4681,
				4683,
				4684
			});

			// Token: 0x04004C08 RID: 19464
			public static bool[] PlaceTileOnAltUse = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				4367,
				4368,
				4369,
				4370,
				4371,
				4379,
				4610,
				4611,
				4612,
				4613,
				4648,
				4649,
				4650,
				4651,
				4669,
				4670,
				4671,
				4674,
				4675,
				4676,
				4677,
				4681,
				4683,
				4684,
				261,
				1338,
				1992,
				1994,
				1995,
				1996,
				1997,
				1998,
				1999,
				2000,
				2001,
				2002,
				2003,
				2004,
				2006,
				2007,
				2015,
				2016,
				2017,
				2018,
				2019,
				2121,
				2122,
				2123,
				2156,
				2157,
				2205,
				2673,
				2740,
				2889,
				2890,
				2891,
				2892,
				2893,
				2894,
				2895,
				3191,
				3192,
				3193,
				3194,
				3563,
				3564,
				4068,
				4069,
				4070,
				4274,
				4334,
				4335,
				4336,
				4337,
				4338,
				4339,
				4340,
				4359,
				4361,
				4362,
				4363,
				4373,
				4374,
				4375,
				4395,
				4418,
				4419,
				4464,
				4465,
				4480,
				4482,
				4831,
				4832,
				4833,
				4834,
				4835,
				4836,
				4837,
				4838,
				4839,
				4840,
				4841,
				4842,
				4843,
				4844,
				4845,
				4847,
				4849,
				4961,
				5132,
				5212,
				5300,
				5311,
				5312,
				5313,
				5350,
				5511
			});

			// Token: 0x04004C09 RID: 19465
			public static bool?[] ForceConsumption = ItemID.Sets.Factory.CreateCustomSet<bool?>(null, new object[]
			{
				2350,
				false,
				4870,
				false,
				2351,
				false,
				2756,
				false,
				4343,
				true,
				4344,
				true
			});

			// Token: 0x04004C0A RID: 19466
			public static bool[] HasAProjectileThatHasAUsabilityCheck = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				4367,
				4368,
				4369,
				4370,
				4371,
				4379,
				4610,
				4611,
				4612,
				4613,
				4648,
				4649,
				4650,
				4651,
				4669,
				4670,
				4671,
				4674,
				4675,
				4676,
				4677,
				4681,
				4683,
				4684
			});

			// Token: 0x04004C0B RID: 19467
			public static bool[] CanGetPrefixes = ItemID.Sets.Factory.CreateBoolSet(true, new int[]
			{
				267,
				1307,
				562,
				563,
				564,
				565,
				566,
				567,
				568,
				569,
				570,
				571,
				572,
				573,
				574,
				576,
				1596,
				1597,
				1598,
				1599,
				1600,
				1601,
				1602,
				1603,
				1604,
				1605,
				1606,
				1607,
				1608,
				1609,
				1610,
				1963,
				1964,
				1965,
				2742,
				3044,
				3235,
				3236,
				3237,
				3370,
				3371,
				3796,
				3869,
				4077,
				4078,
				4079,
				4080,
				4081,
				4082,
				4237,
				4356,
				4357,
				4358,
				4421,
				4606,
				4979,
				4985,
				4990,
				4991,
				4992,
				5006,
				5014,
				5015,
				5016,
				5017,
				5018,
				5019,
				5020,
				5021,
				5022,
				5023,
				5024,
				5025,
				5026,
				5027,
				5028,
				5029,
				5030,
				5031,
				5032,
				5033,
				5034,
				5035,
				5036,
				5037,
				5038,
				5039,
				5040,
				5044,
				5112,
				5362,
				5538,
				5578,
				5579,
				5580,
				5581,
				5582,
				5637,
				5638,
				5639,
				6144,
				6145,
				6146
			});

			// Token: 0x04004C0C RID: 19468
			public static bool[] DropWithGrabDelayForAllPlayers = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				267
			});

			// Token: 0x04004C0D RID: 19469
			public static List<int> NonColorfulDyeItems = new List<int>
			{
				3599,
				3530,
				3534
			};

			// Token: 0x04004C0E RID: 19470
			public static bool[] ColorfulDyeValues = new bool[0];

			// Token: 0x04004C0F RID: 19471
			public static FlowerPacketInfo[] flowerPacketInfo = ItemID.Sets.Factory.CreateCustomSet<FlowerPacketInfo>(null, new object[]
			{
				4041,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						9,
						16,
						20
					}
				},
				4042,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						6,
						30,
						31,
						32
					}
				},
				4043,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						7,
						17,
						33,
						34,
						35
					}
				},
				4044,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						19,
						21,
						22,
						23,
						39,
						40,
						41
					}
				},
				4045,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						10,
						11,
						13,
						18,
						24,
						25,
						26
					}
				},
				4046,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						12,
						42,
						43,
						44
					}
				},
				4047,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						14,
						15,
						27,
						28,
						29,
						36,
						37,
						38
					}
				},
				4241,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						6,
						7,
						9,
						10,
						11,
						12,
						13,
						14,
						15,
						16,
						17,
						18,
						19,
						20,
						21,
						22,
						23,
						24,
						25,
						26,
						27,
						28,
						29,
						30,
						31,
						32,
						33,
						34,
						35,
						36,
						37,
						38,
						39,
						40,
						41,
						42,
						43,
						44
					}
				},
				4048,
				new FlowerPacketInfo
				{
					stylesOnPurity = 
					{
						0,
						1,
						2,
						3,
						4,
						5
					}
				}
			});

			// Token: 0x04004C10 RID: 19472
			public static bool[] IsAMaterial = ItemID.Sets.Factory.CreateBoolSet(new int[0]);

			// Token: 0x04004C11 RID: 19473
			public static int[] IsCrafted = ItemID.Sets.Factory.CreateIntSet(new int[0]);

			// Token: 0x04004C12 RID: 19474
			public static int[] IsCraftedCrimson = ItemID.Sets.Factory.CreateIntSet(new int[0]);

			// Token: 0x04004C13 RID: 19475
			public static int[] IsCraftedCorruption = ItemID.Sets.Factory.CreateIntSet(new int[0]);

			// Token: 0x04004C14 RID: 19476
			public static bool[] IgnoresEncumberingStone = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				58,
				184,
				1734,
				1735,
				1867,
				1868,
				3453,
				3454,
				3455,
				4143
			});

			// Token: 0x04004C15 RID: 19477
			public static float[] ToolTipDamageMultiplier = ItemID.Sets.Factory.CreateFloatSet(1f, new float[]
			{
				162f,
				2f,
				801f,
				2f,
				163f,
				2f,
				220f,
				2f,
				389f,
				2f,
				1259f,
				2f,
				4272f,
				2f,
				5011f,
				2f,
				5012f,
				2f,
				5526f,
				2f
			});

			// Token: 0x04004C16 RID: 19478
			public static bool[] IsAPickup = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				58,
				184,
				1734,
				1735,
				1867,
				1868,
				3453,
				3454,
				3455,
				4143
			});

			// Token: 0x04004C17 RID: 19479
			public static bool[] IsDrill = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				388,
				1231,
				385,
				386,
				2779,
				1196,
				1189,
				2784,
				3464,
				1203,
				2774,
				579
			});

			// Token: 0x04004C18 RID: 19480
			public static bool[] IsChainsaw = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				387,
				3098,
				1232,
				383,
				384,
				2778,
				1197,
				1190,
				2783,
				3463,
				1204,
				2773,
				2342,
				579
			});

			// Token: 0x04004C19 RID: 19481
			public static bool[] IsPaintScraper = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				1100,
				1545
			});

			// Token: 0x04004C1A RID: 19482
			public static bool[] SummonerWeaponThatScalesWithAttackSpeed = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				4672,
				4679,
				4680,
				4678,
				4913,
				4912,
				4911,
				4914,
				5074,
				5473,
				5474,
				5475,
				5476,
				5477,
				5478,
				5479,
				5480,
				5688
			});

			// Token: 0x04004C1B RID: 19483
			public static bool[] IsFood = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				353,
				357,
				1787,
				1911,
				1912,
				1919,
				1920,
				2266,
				2267,
				2268,
				2425,
				2426,
				2427,
				3195,
				3532,
				4009,
				4010,
				4011,
				4012,
				4013,
				4014,
				4015,
				4016,
				4017,
				4018,
				4019,
				4020,
				4021,
				4022,
				4023,
				4024,
				4025,
				4026,
				4027,
				4028,
				4029,
				4030,
				4031,
				4032,
				4033,
				4034,
				4035,
				4036,
				4037,
				967,
				969,
				4282,
				4283,
				4284,
				4285,
				4286,
				4287,
				4288,
				4289,
				4290,
				4291,
				4292,
				4293,
				4294,
				4295,
				4296,
				4297,
				4403,
				4411,
				4614,
				4615,
				4616,
				4617,
				4618,
				4619,
				4620,
				4621,
				4622,
				4623,
				4624,
				4625,
				5009,
				5042,
				5041,
				5092,
				5093,
				5275,
				5277,
				5278,
				5537,
				5645
			});

			// Token: 0x04004C1C RID: 19484
			public static Color[][] FoodParticleColors = ItemID.Sets.Factory.CreateCustomSet<Color[]>(new Color[0], new object[]
			{
				357,
				new Color[]
				{
					new Color(253, 209, 77),
					new Color(253, 178, 78)
				},
				1787,
				new Color[]
				{
					new Color(215, 146, 96),
					new Color(250, 160, 15),
					new Color(226, 130, 33)
				},
				1911,
				new Color[]
				{
					new Color(219, 219, 213),
					new Color(255, 228, 133),
					new Color(237, 159, 85),
					new Color(207, 32, 51)
				},
				1919,
				new Color[]
				{
					new Color(206, 168, 119),
					new Color(73, 182, 126),
					new Color(230, 89, 92),
					new Color(228, 238, 241)
				},
				1920,
				new Color[]
				{
					new Color(218, 167, 69),
					new Color(204, 209, 219),
					new Color(204, 22, 40),
					new Color(0, 212, 47)
				},
				2267,
				new Color[]
				{
					new Color(229, 129, 82),
					new Color(255, 223, 126),
					new Color(190, 226, 65)
				},
				2268,
				new Color[]
				{
					new Color(250, 232, 220),
					new Color(216, 189, 157),
					new Color(190, 226, 65)
				},
				2425,
				new Color[]
				{
					new Color(199, 166, 129),
					new Color(127, 105, 81),
					new Color(128, 151, 43),
					new Color(193, 14, 7)
				},
				2426,
				new Color[]
				{
					new Color(246, 187, 165),
					new Color(255, 134, 86)
				},
				2427,
				new Color[]
				{
					new Color(235, 122, 128),
					new Color(216, 193, 186),
					new Color(252, 108, 40)
				},
				3195,
				new Color[]
				{
					new Color(139, 86, 218),
					new Color(218, 86, 104),
					new Color(218, 182, 86),
					new Color(36, 203, 185)
				},
				3532,
				new Color[]
				{
					new Color(218, 113, 90),
					new Color(183, 65, 68)
				},
				4009,
				new Color[]
				{
					new Color(221, 67, 87),
					new Color(255, 252, 217)
				},
				4011,
				new Color[]
				{
					new Color(224, 143, 91),
					new Color(214, 170, 105)
				},
				4012,
				new Color[]
				{
					new Color(255, 236, 184),
					new Color(242, 183, 236),
					new Color(215, 137, 122),
					new Color(242, 70, 88)
				},
				4013,
				new Color[]
				{
					new Color(216, 93, 61),
					new Color(159, 48, 28)
				},
				4014,
				new Color[]
				{
					new Color(216, 93, 61),
					new Color(205, 150, 71),
					new Color(123, 72, 27)
				},
				4015,
				new Color[]
				{
					new Color(197, 136, 85),
					new Color(143, 86, 59),
					new Color(100, 156, 58),
					new Color(216, 93, 61)
				},
				4016,
				new Color[]
				{
					new Color(241, 167, 70),
					new Color(215, 121, 64)
				},
				4017,
				new Color[]
				{
					new Color(200, 133, 84),
					new Color(141, 71, 19),
					new Color(103, 54, 18)
				},
				4019,
				new Color[]
				{
					new Color(248, 234, 196),
					new Color(121, 92, 18),
					new Color(128, 151, 43)
				},
				4020,
				new Color[]
				{
					new Color(237, 243, 248),
					new Color(255, 200, 82)
				},
				4021,
				new Color[]
				{
					new Color(255, 221, 119),
					new Color(241, 167, 70),
					new Color(215, 121, 64)
				},
				4022,
				new Color[]
				{
					new Color(255, 249, 181),
					new Color(203, 179, 73),
					new Color(216, 93, 61)
				},
				4023,
				new Color[]
				{
					new Color(189, 0, 107) * 0.5f,
					new Color(123, 0, 57) * 0.5f
				},
				4024,
				new Color[]
				{
					new Color(217, 134, 83),
					new Color(179, 80, 54)
				},
				4025,
				new Color[]
				{
					new Color(229, 114, 63),
					new Color(255, 184, 51),
					new Color(197, 136, 85)
				},
				4026,
				new Color[]
				{
					new Color(245, 247, 250),
					new Color(142, 96, 60),
					new Color(204, 209, 219),
					new Color(234, 85, 79)
				},
				4028,
				new Color[]
				{
					new Color(255, 250, 184),
					new Color(217, 123, 0),
					new Color(209, 146, 33)
				},
				4029,
				new Color[]
				{
					new Color(255, 250, 184),
					new Color(167, 57, 68),
					new Color(209, 146, 33),
					new Color(220, 185, 152)
				},
				4030,
				new Color[]
				{
					new Color(247, 237, 127),
					new Color(215, 187, 59),
					new Color(174, 139, 43)
				},
				4031,
				new Color[]
				{
					new Color(255, 198, 134),
					new Color(219, 109, 68),
					new Color(160, 83, 63)
				},
				4032,
				new Color[]
				{
					new Color(228, 152, 107),
					new Color(170, 81, 57),
					new Color(128, 49, 49)
				},
				4033,
				new Color[]
				{
					new Color(190, 226, 65),
					new Color(63, 69, 15),
					new Color(173, 50, 37)
				},
				4034,
				new Color[]
				{
					new Color(255, 134, 86),
					new Color(193, 57, 37),
					new Color(186, 155, 130),
					new Color(178, 206, 46)
				},
				4035,
				new Color[]
				{
					new Color(234, 244, 82),
					new Color(255, 182, 121),
					new Color(205, 89, 0),
					new Color(240, 157, 81)
				},
				4036,
				new Color[]
				{
					new Color(223, 207, 74),
					new Color(189, 158, 36),
					new Color(226, 45, 38),
					new Color(131, 9, 0)
				},
				4037,
				new Color[]
				{
					new Color(195, 109, 68),
					new Color(162, 69, 59),
					new Color(209, 194, 189)
				},
				4282,
				new Color[]
				{
					new Color(237, 169, 78),
					new Color(211, 106, 62)
				},
				4283,
				new Color[]
				{
					new Color(242, 235, 172),
					new Color(254, 247, 177),
					new Color(255, 230, 122)
				},
				4284,
				new Color[]
				{
					new Color(59, 81, 114),
					new Color(105, 62, 118),
					new Color(35, 22, 57)
				},
				4285,
				new Color[]
				{
					new Color(231, 115, 68),
					new Color(212, 42, 55),
					new Color(168, 16, 37)
				},
				4286,
				new Color[]
				{
					new Color(185, 27, 68),
					new Color(124, 17, 53)
				},
				4287,
				new Color[]
				{
					new Color(199, 163, 121),
					new Color(250, 245, 218),
					new Color(252, 250, 235)
				},
				4288,
				new Color[]
				{
					new Color(209, 44, 90),
					new Color(83, 83, 83),
					new Color(245, 245, 245),
					new Color(250, 250, 250)
				},
				4289,
				new Color[]
				{
					new Color(59, 81, 114),
					new Color(105, 62, 118),
					new Color(35, 22, 57)
				},
				4290,
				new Color[]
				{
					new Color(247, 178, 52),
					new Color(221, 60, 96),
					new Color(225, 83, 115)
				},
				4291,
				new Color[]
				{
					new Color(254, 231, 67),
					new Color(253, 239, 117)
				},
				4292,
				new Color[]
				{
					new Color(231, 121, 68),
					new Color(216, 139, 33),
					new Color(251, 220, 77)
				},
				4293,
				new Color[]
				{
					new Color(242, 153, 80),
					new Color(248, 208, 52)
				},
				4294,
				new Color[]
				{
					new Color(253, 208, 17),
					new Color(253, 239, 117)
				},
				4295,
				new Color[]
				{
					new Color(192, 47, 129),
					new Color(247, 178, 52),
					new Color(251, 220, 77)
				},
				4296,
				new Color[]
				{
					new Color(212, 42, 55),
					new Color(250, 245, 218),
					new Color(252, 250, 235)
				},
				4297,
				new Color[]
				{
					new Color(253, 239, 117),
					new Color(254, 247, 177)
				},
				4403,
				new Color[]
				{
					new Color(255, 134, 86),
					new Color(193, 57, 37),
					new Color(242, 202, 174),
					new Color(128, 151, 43)
				},
				4411,
				new Color[]
				{
					new Color(191, 157, 174),
					new Color(222, 196, 197)
				},
				4625,
				new Color[]
				{
					new Color(255, 230, 122),
					new Color(216, 69, 33),
					new Color(128, 151, 43)
				},
				5092,
				new Color[]
				{
					new Color(247, 178, 52),
					new Color(221, 60, 96),
					new Color(225, 83, 115)
				},
				5093,
				new Color[]
				{
					new Color(197, 136, 85),
					new Color(143, 86, 59),
					new Color(100, 156, 58),
					new Color(216, 93, 61),
					new Color(255, 200, 40),
					new Color(50, 160, 30)
				},
				5277,
				new Color[]
				{
					new Color(255, 204, 130),
					new Color(238, 102, 70),
					new Color(206, 47, 47)
				},
				5278,
				new Color[]
				{
					new Color(255, 204, 130),
					new Color(215, 67, 51),
					new Color(150, 30, 84)
				},
				5537,
				new Color[]
				{
					new Color(241, 163, 120),
					new Color(166, 87, 48),
					new Color(72, 28, 23)
				},
				5645,
				new Color[]
				{
					new Color(255, 255, 255),
					new Color(120, 207, 238),
					new Color(33, 184, 115),
					new Color(238, 200, 75),
					new Color(233, 115, 255),
					new Color(245, 46, 48)
				}
			});

			// Token: 0x04004C1D RID: 19485
			public static Color[][] DrinkParticleColors = ItemID.Sets.Factory.CreateCustomSet<Color[]>(new Color[0], new object[]
			{
				28,
				new Color[]
				{
					new Color(164, 16, 47),
					new Color(246, 34, 79),
					new Color(255, 95, 129)
				},
				110,
				new Color[]
				{
					new Color(16, 45, 152),
					new Color(11, 61, 245),
					new Color(93, 127, 255)
				},
				126,
				new Color[]
				{
					new Color(9, 61, 191),
					new Color(30, 84, 220),
					new Color(51, 107, 249)
				},
				188,
				new Color[]
				{
					new Color(164, 16, 47),
					new Color(246, 34, 79),
					new Color(255, 95, 129)
				},
				189,
				new Color[]
				{
					new Color(16, 45, 152),
					new Color(11, 61, 245),
					new Color(93, 127, 255)
				},
				226,
				new Color[]
				{
					new Color(200, 25, 116),
					new Color(229, 30, 202),
					new Color(254, 149, 210)
				},
				227,
				new Color[]
				{
					new Color(200, 25, 116),
					new Color(229, 30, 202),
					new Color(254, 149, 210)
				},
				288,
				new Color[]
				{
					new Color(58, 48, 102),
					new Color(90, 72, 168),
					new Color(132, 116, 199)
				},
				289,
				new Color[]
				{
					new Color(174, 13, 97),
					new Color(255, 156, 209),
					new Color(255, 56, 162)
				},
				290,
				new Color[]
				{
					new Color(83, 137, 13),
					new Color(100, 164, 16),
					new Color(134, 230, 10)
				},
				291,
				new Color[]
				{
					new Color(13, 74, 137),
					new Color(16, 89, 164),
					new Color(10, 119, 230)
				},
				292,
				new Color[]
				{
					new Color(164, 159, 16),
					new Color(230, 222, 10),
					new Color(255, 252, 159)
				},
				293,
				new Color[]
				{
					new Color(137, 13, 86),
					new Color(230, 10, 139),
					new Color(255, 144, 210)
				},
				294,
				new Color[]
				{
					new Color(66, 13, 137),
					new Color(103, 10, 230),
					new Color(163, 95, 255)
				},
				295,
				new Color[]
				{
					new Color(13, 106, 137),
					new Color(10, 176, 230),
					new Color(146, 229, 255)
				},
				296,
				new Color[]
				{
					new Color(146, 102, 14),
					new Color(225, 185, 22),
					new Color(250, 213, 64)
				},
				297,
				new Color[]
				{
					new Color(9, 101, 110),
					new Color(15, 164, 177),
					new Color(34, 229, 246)
				},
				298,
				new Color[]
				{
					new Color(133, 137, 13),
					new Color(222, 230, 10),
					new Color(252, 254, 161)
				},
				299,
				new Color[]
				{
					new Color(92, 137, 13),
					new Color(121, 184, 11),
					new Color(189, 255, 73)
				},
				300,
				new Color[]
				{
					new Color(81, 60, 120),
					new Color(127, 96, 184),
					new Color(165, 142, 208)
				},
				301,
				new Color[]
				{
					new Color(112, 137, 13),
					new Color(163, 202, 7),
					new Color(204, 246, 34)
				},
				302,
				new Color[]
				{
					new Color(12, 63, 131),
					new Color(16, 79, 164),
					new Color(34, 124, 246)
				},
				303,
				new Color[]
				{
					new Color(164, 96, 16),
					new Color(230, 129, 10),
					new Color(255, 200, 134)
				},
				304,
				new Color[]
				{
					new Color(137, 63, 13),
					new Color(197, 87, 13),
					new Color(230, 98, 10)
				},
				305,
				new Color[]
				{
					new Color(69, 13, 131),
					new Color(134, 34, 246),
					new Color(170, 95, 255)
				},
				499,
				new Color[]
				{
					new Color(164, 16, 47),
					new Color(246, 34, 79),
					new Color(255, 95, 129)
				},
				500,
				new Color[]
				{
					new Color(16, 45, 152),
					new Color(11, 61, 245),
					new Color(93, 127, 255)
				},
				678,
				new Color[]
				{
					new Color(254, 0, 38),
					new Color(199, 29, 15)
				},
				967,
				new Color[]
				{
					new Color(221, 226, 229),
					new Color(180, 189, 194)
				},
				969,
				new Color[]
				{
					new Color(150, 99, 69),
					new Color(219, 170, 132),
					new Color(251, 244, 240)
				},
				1134,
				new Color[]
				{
					new Color(235, 144, 10),
					new Color(254, 194, 20),
					new Color(254, 246, 37)
				},
				1340,
				new Color[]
				{
					new Color(151, 79, 162),
					new Color(185, 128, 193),
					new Color(240, 185, 217)
				},
				1353,
				new Color[]
				{
					new Color(77, 227, 45),
					new Color(218, 253, 9),
					new Color(96, 248, 2)
				},
				1354,
				new Color[]
				{
					new Color(235, 36, 1),
					new Color(255, 127, 39),
					new Color(255, 203, 83)
				},
				1355,
				new Color[]
				{
					new Color(148, 126, 24),
					new Color(233, 207, 137),
					new Color(255, 249, 183)
				},
				1356,
				new Color[]
				{
					new Color(253, 152, 0),
					new Color(254, 202, 80),
					new Color(255, 251, 166)
				},
				1357,
				new Color[]
				{
					new Color(106, 107, 134),
					new Color(118, 134, 207),
					new Color(120, 200, 226)
				},
				1358,
				new Color[]
				{
					new Color(202, 0, 147),
					new Color(255, 66, 222),
					new Color(255, 170, 253)
				},
				1359,
				new Color[]
				{
					new Color(45, 174, 76),
					new Color(112, 218, 138),
					new Color(182, 236, 195)
				},
				1977,
				new Color[]
				{
					new Color(221, 0, 0),
					new Color(146, 17, 17),
					new Color(51, 21, 21)
				},
				1978,
				new Color[]
				{
					new Color(24, 92, 248),
					new Color(97, 112, 169),
					new Color(228, 228, 228)
				},
				1979,
				new Color[]
				{
					new Color(128, 128, 128),
					new Color(151, 107, 75),
					new Color(13, 101, 36),
					new Color(28, 216, 94)
				},
				1980,
				new Color[]
				{
					new Color(122, 92, 10),
					new Color(185, 164, 23),
					new Color(241, 227, 75)
				},
				1981,
				new Color[]
				{
					new Color(255, 186, 0),
					new Color(87, 20, 170)
				},
				1982,
				new Color[]
				{
					new Color(218, 183, 59),
					new Color(59, 218, 85),
					new Color(59, 149, 218),
					new Color(218, 59, 59)
				},
				1983,
				new Color[]
				{
					new Color(208, 80, 80),
					new Color(109, 106, 174),
					new Color(143, 215, 29),
					new Color(30, 150, 72)
				},
				1984,
				new Color[]
				{
					new Color(255, 9, 172),
					new Color(219, 4, 121),
					new Color(111, 218, 171),
					new Color(72, 175, 130)
				},
				1985,
				new Color[]
				{
					new Color(176, 101, 239),
					new Color(101, 238, 239),
					new Color(221, 0, 0),
					new Color(62, 235, 137)
				},
				1986,
				new Color[]
				{
					new Color(55, 246, 211),
					new Color(20, 223, 168),
					new Color(0, 181, 128)
				},
				1990,
				new Color[]
				{
					new Color(254, 254, 254),
					new Color(214, 232, 240),
					new Color(234, 242, 246)
				},
				2209,
				new Color[]
				{
					new Color(16, 45, 152),
					new Color(11, 61, 245),
					new Color(93, 127, 255)
				},
				2322,
				new Color[]
				{
					new Color(55, 92, 95),
					new Color(84, 149, 154),
					new Color(149, 196, 200)
				},
				2323,
				new Color[]
				{
					new Color(91, 8, 106),
					new Color(184, 9, 131),
					new Color(250, 64, 188)
				},
				2324,
				new Color[]
				{
					new Color(21, 40, 138),
					new Color(102, 101, 201),
					new Color(122, 147, 196)
				},
				2325,
				new Color[]
				{
					new Color(100, 67, 50),
					new Color(141, 93, 68),
					new Color(182, 126, 97)
				},
				2326,
				new Color[]
				{
					new Color(159, 224, 124),
					new Color(92, 175, 46),
					new Color(51, 95, 27)
				},
				2327,
				new Color[]
				{
					new Color(95, 194, 255),
					new Color(12, 109, 167),
					new Color(13, 76, 115)
				},
				2328,
				new Color[]
				{
					new Color(215, 241, 109),
					new Color(150, 178, 31),
					new Color(105, 124, 25)
				},
				2329,
				new Color[]
				{
					new Color(251, 105, 29),
					new Color(220, 73, 4),
					new Color(140, 33, 10)
				},
				2344,
				new Color[]
				{
					new Color(166, 166, 166),
					new Color(255, 186, 0),
					new Color(165, 58, 0)
				},
				2345,
				new Color[]
				{
					new Color(239, 17, 0),
					new Color(209, 15, 0),
					new Color(136, 9, 0)
				},
				2346,
				new Color[]
				{
					new Color(156, 157, 153),
					new Color(99, 99, 99),
					new Color(63, 62, 58)
				},
				2347,
				new Color[]
				{
					new Color(243, 11, 11),
					new Color(255, 188, 55),
					new Color(252, 136, 58)
				},
				2348,
				new Color[]
				{
					new Color(255, 227, 0),
					new Color(255, 135, 0),
					new Color(226, 56, 0)
				},
				2349,
				new Color[]
				{
					new Color(120, 36, 30),
					new Color(216, 73, 63),
					new Color(233, 125, 117)
				},
				2351,
				new Color[]
				{
					new Color(255, 95, 252),
					new Color(147, 0, 240),
					new Color(67, 0, 150)
				},
				2354,
				new Color[]
				{
					new Color(117, 233, 164),
					new Color(40, 199, 103),
					new Color(30, 120, 66)
				},
				2355,
				new Color[]
				{
					new Color(217, 254, 161),
					new Color(69, 110, 9),
					new Color(135, 219, 11)
				},
				2356,
				new Color[]
				{
					new Color(233, 175, 117),
					new Color(199, 120, 40),
					new Color(143, 89, 36)
				},
				2359,
				new Color[]
				{
					new Color(255, 51, 0),
					new Color(248, 184, 0),
					new Color(255, 215, 0)
				},
				2756,
				new Color[]
				{
					new Color(178, 236, 255),
					new Color(92, 214, 255),
					new Color(184, 96, 163),
					new Color(255, 78, 178)
				},
				2863,
				new Color[]
				{
					new Color(97, 199, 224),
					new Color(98, 152, 177),
					new Color(26, 232, 249)
				},
				3001,
				new Color[]
				{
					new Color(104, 25, 103),
					new Color(155, 32, 154),
					new Color(190, 138, 223)
				},
				3259,
				new Color[]
				{
					new Color(40, 20, 66),
					new Color(186, 68, 255),
					new Color(26, 8, 49),
					new Color(255, 122, 255)
				},
				3544,
				new Color[]
				{
					new Color(164, 16, 47),
					new Color(246, 34, 79),
					new Color(255, 95, 129)
				},
				353,
				new Color[]
				{
					new Color(205, 152, 2) * 0.5f,
					new Color(240, 208, 88) * 0.5f,
					new Color(251, 243, 215) * 0.5f
				},
				1912,
				new Color[]
				{
					new Color(237, 159, 85),
					new Color(255, 228, 133),
					new Color(149, 97, 45)
				},
				2266,
				new Color[]
				{
					new Color(233, 233, 218) * 0.3f
				},
				4018,
				new Color[]
				{
					new Color(214, 170, 105) * 0.5f,
					new Color(180, 132, 73) * 0.5f
				},
				4027,
				new Color[]
				{
					new Color(242, 183, 236),
					new Color(245, 242, 193),
					new Color(226, 133, 217),
					new Color(242, 70, 88)
				},
				4477,
				new Color[]
				{
					new Color(161, 192, 220),
					new Color(143, 154, 201)
				},
				4478,
				new Color[]
				{
					new Color(40, 60, 70),
					new Color(26, 27, 36)
				},
				4479,
				new Color[]
				{
					new Color(224, 0, 152),
					new Color(137, 13, 126)
				},
				4614,
				new Color[]
				{
					new Color(153, 62, 2),
					new Color(208, 166, 59)
				},
				4615,
				new Color[]
				{
					new Color(164, 88, 178),
					new Color(124, 64, 152)
				},
				4616,
				new Color[]
				{
					new Color(255, 245, 109),
					new Color(235, 210, 89)
				},
				4617,
				new Color[]
				{
					new Color(245, 247, 250),
					new Color(255, 250, 133)
				},
				4618,
				new Color[]
				{
					new Color(255, 175, 133),
					new Color(237, 93, 85)
				},
				4619,
				new Color[]
				{
					new Color(247, 245, 224),
					new Color(232, 214, 179)
				},
				4620,
				new Color[]
				{
					new Color(181, 215, 0),
					new Color(255, 112, 4)
				},
				4621,
				new Color[]
				{
					new Color(242, 134, 81),
					new Color(153, 2, 42)
				},
				4622,
				new Color[]
				{
					new Color(90, 62, 123),
					new Color(59, 49, 104)
				},
				4623,
				new Color[]
				{
					new Color(255, 175, 152),
					new Color(147, 255, 228),
					new Color(231, 247, 150)
				},
				4624,
				new Color[]
				{
					new Color(155, 0, 67),
					new Color(208, 124, 59)
				},
				5009,
				new Color[]
				{
					new Color(210, 130, 10),
					new Color(255, 195, 20)
				},
				5041,
				new Color[]
				{
					new Color(221, 226, 229),
					new Color(180, 189, 194)
				},
				5042,
				new Color[]
				{
					new Color(70, 43, 21),
					new Color(142, 96, 60)
				},
				5275,
				new Color[]
				{
					new Color(70, 43, 21),
					new Color(142, 96, 60)
				},
				5496,
				new Color[]
				{
					new Color(164, 16, 47),
					new Color(246, 34, 79),
					new Color(255, 95, 129)
				},
				5211,
				new Color[]
				{
					new Color(255, 206, 237),
					new Color(253, 160, 197),
					new Color(251, 126, 73)
				}
			});

			// Token: 0x04004C1E RID: 19486
			private static ItemID.BannerEffect DD2BannerEffect = ItemID.BannerEffect.Reduced;

			// Token: 0x04004C1F RID: 19487
			public static ItemID.BannerEffect[] BannerStrength = ItemID.Sets.Factory.CreateCustomSet<ItemID.BannerEffect>(new ItemID.BannerEffect(1f), new object[]
			{
				3838,
				ItemID.Sets.DD2BannerEffect,
				3845,
				ItemID.Sets.DD2BannerEffect,
				3837,
				ItemID.Sets.DD2BannerEffect,
				3844,
				ItemID.Sets.DD2BannerEffect,
				3843,
				ItemID.Sets.DD2BannerEffect,
				3839,
				ItemID.Sets.DD2BannerEffect,
				3840,
				ItemID.Sets.DD2BannerEffect,
				3842,
				ItemID.Sets.DD2BannerEffect,
				3841,
				ItemID.Sets.DD2BannerEffect,
				3846,
				ItemID.Sets.DD2BannerEffect
			});

			// Token: 0x04004C20 RID: 19488
			public static int DefaultKillsForBannerNeeded = 50;

			// Token: 0x04004C21 RID: 19489
			public static int[] KillsToBanner = ItemID.Sets.Factory.CreateIntSet(ItemID.Sets.DefaultKillsForBannerNeeded, new int[]
			{
				3838,
				1000,
				3845,
				200,
				3837,
				500,
				3844,
				200,
				3843,
				50,
				3839,
				150,
				3840,
				100,
				3842,
				200,
				3841,
				100,
				3846,
				50,
				2971,
				150,
				2982,
				150,
				2931,
				100,
				2961,
				100,
				2994,
				100,
				2985,
				10,
				4541,
				10,
				2969,
				10,
				2986,
				10,
				2915,
				10,
				4602,
				10,
				4542,
				25,
				4543,
				25,
				4546,
				25,
				4545,
				25,
				2901,
				25,
				2902,
				25,
				1631,
				25,
				2913,
				25,
				4688,
				25,
				3390,
				25,
				4973,
				25,
				4974,
				25,
				4975,
				25,
				2934,
				25,
				1670,
				25,
				1694,
				25,
				2958,
				25,
				2960,
				25,
				3441,
				25,
				3780,
				25,
				3397,
				25,
				3403,
				25
			});

			// Token: 0x04004C22 RID: 19490
			public static bool[] CanFishInLava = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				2422
			});

			// Token: 0x04004C23 RID: 19491
			public static bool[] IsLavaBait = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				4849,
				4845,
				4847
			});

			// Token: 0x04004C24 RID: 19492
			public static bool[] FakeFishInanimate = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				2423
			});

			// Token: 0x04004C25 RID: 19493
			public static bool[] IsBasicFish = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				2303,
				2299,
				2290,
				2436,
				2317,
				2305,
				2304,
				2313,
				2318,
				2312,
				4401,
				2306,
				2308,
				2437,
				2319,
				2314,
				2302,
				2315,
				2438,
				2307,
				2310,
				2301,
				4402,
				2298,
				2316,
				2309,
				2321,
				2297,
				2300,
				2311
			});

			// Token: 0x04004C26 RID: 19494
			public static bool[] IsFishingCrate = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				2334,
				2335,
				2336,
				3203,
				3204,
				3205,
				3206,
				3207,
				3208,
				4405,
				4407,
				4877,
				5002,
				3979,
				3980,
				3981,
				3982,
				3983,
				3984,
				3985,
				3986,
				3987,
				4406,
				4408,
				4878,
				5003
			});

			// Token: 0x04004C27 RID: 19495
			public static bool[] IsFishingCrateHardmode = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3979,
				3980,
				3981,
				3982,
				3983,
				3984,
				3985,
				3986,
				3987,
				4406,
				4408,
				4878,
				5003
			});

			// Token: 0x04004C28 RID: 19496
			public static bool[] IsAVoiceChangeItem = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				5507,
				5502,
				5485,
				5484,
				5506,
				5503,
				5534,
				5499,
				5500,
				5505,
				5501,
				5504,
				5508,
				5509,
				215
			});

			// Token: 0x04004C29 RID: 19497
			public static bool[] CanBePlacedOnWeaponRacks = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3196,
				166,
				235,
				3115,
				167,
				2896,
				3547,
				580,
				937,
				4423,
				4824,
				4825,
				4826,
				4827,
				4908,
				4909,
				5594,
				5595,
				5542,
				4094,
				4039,
				4092,
				4093,
				4587,
				4588,
				4589,
				4590,
				4591,
				4592,
				4593,
				4594,
				4595,
				4596,
				4597,
				4598,
				905,
				1326,
				5335,
				2272,
				2610,
				5495,
				3384,
				3225,
				2303,
				2299,
				2290,
				2317,
				2305,
				2304,
				2313,
				2318,
				2312,
				2306,
				2308,
				2319,
				2314,
				2302,
				2315,
				2307,
				2310,
				2301,
				2298,
				2316,
				2309,
				2321,
				2297,
				2300,
				2311,
				2420,
				2438,
				2437,
				2436,
				4401,
				4402,
				2475,
				2476,
				2450,
				2477,
				2478,
				2451,
				2479,
				2480,
				2452,
				2453,
				2481,
				2454,
				2482,
				2483,
				2455,
				2456,
				2457,
				2458,
				2459,
				2460,
				2484,
				2472,
				2461,
				2462,
				2463,
				2485,
				2464,
				2465,
				2486,
				2466,
				2467,
				2468,
				2487,
				2469,
				2488,
				2470,
				2471,
				2473,
				2474,
				4393,
				4394
			});

			// Token: 0x04004C2A RID: 19498
			public static bool[] IsQuestFish = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				2475,
				2476,
				2450,
				2477,
				2478,
				2451,
				2479,
				2480,
				2452,
				2453,
				2481,
				2454,
				2482,
				2483,
				2455,
				2456,
				2457,
				2458,
				2459,
				2460,
				2484,
				2472,
				2461,
				2462,
				2463,
				2485,
				2464,
				2465,
				2486,
				2466,
				2467,
				2468,
				2487,
				2469,
				2488,
				2470,
				2471,
				2473,
				2474,
				4393,
				4394
			});

			// Token: 0x04004C2B RID: 19499
			public static int[] TextureCopyLoad = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				3665,
				48,
				3666,
				306,
				3667,
				328,
				3668,
				625,
				3669,
				626,
				3670,
				627,
				3671,
				680,
				3672,
				681,
				3673,
				831,
				3674,
				838,
				3675,
				914,
				3676,
				952,
				3677,
				1142,
				3678,
				1298,
				3679,
				1528,
				3680,
				1529,
				3681,
				1530,
				3682,
				1531,
				3683,
				1532,
				3684,
				2230,
				3685,
				2249,
				3686,
				2250,
				3687,
				2526,
				3688,
				2544,
				3689,
				2559,
				3690,
				2574,
				3691,
				2612,
				3692,
				2613,
				3693,
				2614,
				3694,
				2615,
				3695,
				2616,
				3696,
				2617,
				3697,
				2618,
				3698,
				2619,
				3699,
				2620,
				3700,
				2748,
				3701,
				2814,
				3703,
				3125,
				3702,
				3180,
				3704,
				3181,
				3705,
				3665,
				3706,
				3665,
				4713,
				4712,
				5167,
				5156,
				5188,
				5177,
				5209,
				5198,
				5567,
				5556,
				5620,
				5609,
				5708,
				5697,
				5731,
				5720,
				5754,
				5745,
				5776,
				5763,
				5797,
				5784,
				5818,
				5805,
				5839,
				5826,
				5857,
				5846,
				5878,
				5865,
				5897,
				5886,
				5918,
				5905,
				5952,
				5939,
				5974,
				5962,
				5995,
				5982,
				6018,
				6005,
				6041,
				6028,
				6064,
				6051,
				6087,
				6074,
				6131,
				6118
			});

			// Token: 0x04004C2C RID: 19500
			public static bool[] TrapSigned = ItemID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				3665,
				3666,
				3667,
				3668,
				3669,
				3670,
				3671,
				3672,
				3673,
				3674,
				3675,
				3676,
				3677,
				3678,
				3679,
				3680,
				3681,
				3682,
				3683,
				3684,
				3685,
				3686,
				3687,
				3688,
				3689,
				3690,
				3691,
				3692,
				3693,
				3694,
				3695,
				3696,
				3697,
				3698,
				3699,
				3700,
				3701,
				3703,
				3702,
				3704,
				3705,
				3706,
				3886,
				3887,
				3950,
				3976,
				4164,
				4185,
				4206,
				4227,
				4266,
				4268,
				4585,
				4713,
				5167,
				5188,
				5209,
				5567,
				5620,
				5708,
				5731,
				5754,
				5776,
				5797,
				5818,
				5839,
				5857,
				5878,
				5897,
				5918,
				5952,
				5974,
				5995,
				6018,
				6041,
				6064,
				6087,
				6131
			});

			// Token: 0x04004C2D RID: 19501
			public static bool[] Deprecated = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				2783,
				2785,
				2782,
				2773,
				2775,
				2772,
				2778,
				2780,
				2777,
				3463,
				3465,
				3462,
				2881,
				3847,
				3848,
				3849,
				3850,
				3851,
				3850,
				3861,
				3862,
				4010,
				4058,
				4722,
				3978,
				6143,
				6171,
				6160,
				6170
			});

			// Token: 0x04004C2E RID: 19502
			public static bool[] NeverAppearsAsNewInInventory = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				71,
				72,
				73,
				74
			});

			// Token: 0x04004C2F RID: 19503
			public static bool[] CommonCoin = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				71,
				72,
				73,
				74
			});

			// Token: 0x04004C30 RID: 19504
			public static bool[] ItemIconPulse = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				520,
				521,
				575,
				549,
				548,
				547,
				3456,
				3457,
				3458,
				3459,
				3580,
				3581
			});

			// Token: 0x04004C31 RID: 19505
			public static bool[] ItemNoGravity = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				520,
				521,
				575,
				549,
				548,
				547,
				3453,
				3454,
				3455,
				3456,
				3457,
				3458,
				3459,
				3580,
				3581,
				4143
			});

			// Token: 0x04004C32 RID: 19506
			public static int[] ExtractinatorMode = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				424,
				0,
				1103,
				0,
				3347,
				1,
				2339,
				2,
				2338,
				2,
				2337,
				2,
				4354,
				3,
				4389,
				3,
				4377,
				3,
				4378,
				3,
				5127,
				3,
				5128,
				3,
				5395,
				4,
				1124,
				5,
				4090,
				6,
				173,
				6
			});

			// Token: 0x04004C33 RID: 19507
			public static int[] StaffMinionSlotsRequired = ItemID.Sets.Factory.CreateIntSet(1, new int[0]);

			// Token: 0x04004C34 RID: 19508
			public static bool[] ExoticPlantsForDyeTrade = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3385,
				3386,
				3387,
				3388
			});

			// Token: 0x04004C35 RID: 19509
			public static bool[] NebulaPickup = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3453,
				3454,
				3455
			});

			// Token: 0x04004C36 RID: 19510
			public static bool[] AnimatesAsSoul = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				575,
				547,
				520,
				548,
				521,
				549,
				3580,
				3581
			});

			// Token: 0x04004C37 RID: 19511
			public static bool[] ErrorWorldChestSwapImmunity = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				0,
				1156,
				1571,
				1569,
				1260,
				1572,
				4607
			});

			// Token: 0x04004C38 RID: 19512
			public static bool[] gunProj = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3475,
				3540,
				3854,
				3930
			});

			// Token: 0x04004C39 RID: 19513
			public static int[] SortingPriorityMiscAcorns = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				5518,
				1,
				5438,
				2,
				4857,
				3,
				4856,
				4,
				4855,
				5,
				4854,
				6,
				4853,
				7,
				4851,
				8,
				4852,
				9,
				4907,
				10,
				4871,
				11,
				27,
				12
			});

			// Token: 0x04004C3A RID: 19514
			public static int[] SortingPriorityMiscGems = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				999,
				1,
				182,
				2,
				178,
				3,
				179,
				4,
				177,
				5,
				180,
				6,
				181,
				7
			});

			// Token: 0x04004C3B RID: 19515
			public static int[] SortingPriorityMiscHerbsAndSeeds = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				276,
				1,
				318,
				2,
				312,
				3,
				316,
				4,
				310,
				5,
				2358,
				6,
				2357,
				7,
				314,
				8,
				308,
				9,
				313,
				10,
				307,
				11,
				317,
				12,
				311,
				13,
				315,
				14,
				309,
				15
			});

			// Token: 0x04004C3C RID: 19516
			public static int[] SortingPriorityMiscBossBags = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				3318,
				1,
				3319,
				2,
				3320,
				3,
				3321,
				4,
				3323,
				5,
				3322,
				6,
				5111,
				7,
				3324,
				8,
				4957,
				9,
				3325,
				10,
				3326,
				11,
				3327,
				12,
				3328,
				13,
				3329,
				14,
				3330,
				15,
				4782,
				16,
				3331,
				17,
				3332,
				18,
				3861,
				19,
				3862,
				20,
				3860,
				21
			});

			// Token: 0x04004C3D RID: 19517
			public static int[] SortingPriorityToolsInstruments = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				508,
				1,
				494,
				2,
				507,
				3,
				1305,
				4,
				4057,
				5,
				4372,
				6,
				4715,
				7,
				4673,
				8,
				4063,
				9
			});

			// Token: 0x04004C3E RID: 19518
			public static int[] SortingPriorityToolsFishing = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				4608,
				1
			});

			// Token: 0x04004C3F RID: 19519
			public static int[] SortingPriorityToolsGolf = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				4595,
				1,
				4598,
				2,
				4597,
				3,
				4596,
				4,
				4591,
				5,
				4594,
				6,
				4593,
				7,
				4592,
				8,
				4039,
				9,
				4094,
				10,
				4093,
				11,
				4092,
				12,
				4587,
				13,
				4590,
				14,
				4589,
				15,
				4588,
				16,
				4095,
				17
			});

			// Token: 0x04004C40 RID: 19520
			public static int[] SortingPriorityToolsKites = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				4367,
				1,
				4368,
				2,
				4369,
				3,
				4370,
				4,
				4371,
				5,
				4379,
				6,
				4610,
				7,
				4611,
				8,
				4612,
				9,
				4613,
				10,
				4648,
				11,
				4649,
				12,
				4650,
				13,
				4651,
				14,
				4669,
				15,
				4670,
				16,
				4671,
				17,
				4674,
				18,
				4675,
				19,
				4676,
				20,
				4677,
				21,
				4681,
				22,
				4683,
				23,
				4684,
				24
			});

			// Token: 0x04004C41 RID: 19521
			public static int[] SortingPriorityToolsKeys = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				327,
				1,
				329,
				2,
				3092,
				3,
				3091,
				4,
				1141,
				5,
				1533,
				6,
				4714,
				7,
				1537,
				8,
				1534,
				9,
				1535,
				10,
				1536,
				11
			});

			// Token: 0x04004C42 RID: 19522
			public static int[] SortingPriorityToolsMisc = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				1326,
				1,
				5335,
				2,
				3384,
				3,
				1299,
				4,
				2272,
				5,
				2610,
				6,
				5495,
				7,
				1000,
				8,
				1450,
				9,
				114,
				10,
				5451,
				11,
				5738,
				12,
				5644,
				13,
				3213,
				20,
				4131,
				21,
				5325,
				22,
				4767,
				23,
				5453,
				24,
				5309,
				25,
				5454,
				26,
				5323,
				27,
				5455,
				28,
				6190,
				29,
				6195,
				30,
				4346,
				31,
				5391,
				32,
				282,
				40,
				286,
				41,
				3112,
				42,
				3002,
				43,
				4776,
				44,
				5643,
				45,
				5574,
				51,
				5575,
				52,
				5576,
				53
			});

			// Token: 0x04004C43 RID: 19523
			public static int[] SortingPriorityWeaponsRanged = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				905,
				1
			});

			// Token: 0x04004C44 RID: 19524
			public static int[] SortingPriorityPotionsBuffs = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				678,
				1,
				2350,
				2,
				2997,
				3,
				4870,
				4,
				2351,
				5,
				2756,
				6,
				2352,
				7,
				2353,
				8
			});

			// Token: 0x04004C45 RID: 19525
			public static int[] SortingPriorityPotionsDyeMaterial = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				1115,
				1,
				1114,
				2,
				1110,
				3,
				1112,
				4,
				1108,
				5,
				1107,
				6,
				1116,
				7,
				1109,
				8,
				1111,
				9,
				1118,
				10,
				1117,
				11,
				1113,
				12,
				1119,
				13
			});

			// Token: 0x04004C46 RID: 19526
			public static int[] SortingPriorityMiscImportants = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				43,
				1,
				560,
				2,
				70,
				3,
				1331,
				3,
				361,
				4,
				5120,
				5,
				1133,
				5,
				4988,
				6,
				5334,
				7,
				544,
				8,
				556,
				9,
				557,
				10,
				1315,
				11,
				2673,
				12,
				602,
				13,
				1844,
				14,
				1958,
				15,
				1293,
				16,
				2767,
				17,
				4271,
				18,
				3601,
				19,
				1291,
				20,
				109,
				21,
				29,
				22,
				50,
				23,
				3199,
				24,
				3124,
				25,
				5437,
				26,
				5358,
				27,
				5359,
				28,
				5360,
				29,
				5361,
				30,
				4263,
				31,
				4819,
				32,
				5342,
				50,
				5341,
				51,
				5340,
				52,
				5339,
				53,
				5338,
				54,
				5337,
				55,
				4910,
				56,
				4830,
				57,
				4829,
				58,
				5343,
				59,
				5336,
				60,
				4382,
				61,
				5326,
				62,
				5043,
				63,
				5289,
				64,
				3335,
				65
			});

			// Token: 0x04004C47 RID: 19527
			public static int[] SortingPriorityWiring = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				510,
				103,
				3625,
				102,
				509,
				101,
				851,
				100,
				850,
				99,
				3612,
				98,
				849,
				97,
				4485,
				96,
				4484,
				95,
				583,
				94,
				584,
				93,
				585,
				92,
				538,
				91,
				513,
				90,
				3545,
				90,
				853,
				89,
				541,
				88,
				529,
				88,
				1151,
				87,
				852,
				87,
				543,
				87,
				542,
				87,
				3707,
				87,
				2492,
				86,
				530,
				85,
				581,
				84,
				582,
				84,
				1263,
				83
			});

			// Token: 0x04004C48 RID: 19528
			public static int[] SortingPriorityMaterials = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				3467,
				101,
				3460,
				100,
				3458,
				99,
				3456,
				98,
				3457,
				97,
				3459,
				96,
				3261,
				95,
				1508,
				94,
				1552,
				93,
				1006,
				92,
				947,
				91,
				1225,
				90,
				1198,
				89,
				1106,
				88,
				391,
				87,
				366,
				86,
				1191,
				85,
				1105,
				84,
				382,
				83,
				365,
				82,
				1184,
				81,
				1104,
				80,
				381,
				79,
				364,
				78,
				548,
				77,
				547,
				76,
				549,
				75,
				575,
				74,
				521,
				73,
				520,
				72,
				175,
				71,
				173,
				70,
				174,
				69,
				3380,
				68,
				1329,
				67,
				1257,
				66,
				880,
				65,
				86,
				64,
				57,
				63,
				56,
				62,
				117,
				61,
				116,
				60,
				706,
				59,
				702,
				58,
				19,
				57,
				13,
				56,
				705,
				55,
				701,
				54,
				21,
				53,
				14,
				52,
				704,
				51,
				700,
				50,
				22,
				49,
				11,
				48,
				703,
				47,
				699,
				46,
				20,
				45,
				12,
				44
			});

			// Token: 0x04004C49 RID: 19529
			public static int[] SortingPriorityExtractibles = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				997,
				4,
				3347,
				3,
				1103,
				2,
				424,
				1
			});

			// Token: 0x04004C4A RID: 19530
			public static int[] SortingPriorityRopes = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				965,
				1,
				85,
				1,
				2996,
				1,
				3077,
				1,
				3078,
				1
			});

			// Token: 0x04004C4B RID: 19531
			public static int[] SortingPriorityPainting = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				1543,
				100,
				1544,
				99,
				1545,
				98,
				1071,
				97,
				1072,
				96,
				1100,
				95
			});

			// Token: 0x04004C4C RID: 19532
			public static int[] SortingPriorityTerraforming = ItemID.Sets.Factory.CreateIntSet(-1, new int[]
			{
				5134,
				100,
				779,
				99,
				780,
				98,
				783,
				97,
				781,
				96,
				782,
				95,
				784,
				94,
				5392,
				93,
				5393,
				92,
				5394,
				91,
				422,
				90,
				423,
				89,
				3477,
				88,
				66,
				67,
				67,
				86,
				2886,
				85,
				5304,
				84,
				5303,
				83,
				4872,
				82,
				3032,
				81,
				5364,
				80,
				5302,
				79,
				1128,
				78,
				4820,
				77,
				207,
				76,
				3031,
				75,
				206,
				74,
				205,
				73,
				5542,
				72,
				4909,
				71,
				4908,
				70,
				4827,
				69,
				4826,
				68,
				4825,
				67,
				4824,
				66,
				580,
				64,
				5595,
				63,
				5594,
				62,
				3547,
				61,
				2896,
				60,
				167,
				59,
				4423,
				58,
				3196,
				57,
				3115,
				56,
				235,
				55,
				166,
				54
			});

			// Token: 0x04004C4D RID: 19533
			public static int[] GamepadExtraRange = ItemID.Sets.Factory.CreateIntSet(0, new int[]
			{
				3278,
				4,
				3285,
				6,
				3279,
				8,
				3280,
				8,
				3281,
				9,
				3262,
				10,
				3317,
				10,
				5294,
				10,
				3282,
				10,
				3315,
				10,
				3316,
				11,
				3283,
				12,
				3290,
				13,
				3289,
				11,
				3284,
				13,
				3286,
				13,
				3287,
				18,
				3288,
				18,
				3291,
				17,
				3292,
				18,
				3389,
				21
			});

			// Token: 0x04004C4E RID: 19534
			public static bool[] GamepadWholeScreenUseRange = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				1326,
				5335,
				1256,
				1244,
				3014,
				113,
				218,
				495,
				114,
				496,
				65,
				1931,
				3570,
				2750,
				3065,
				3029,
				3030,
				4381,
				4956,
				5669,
				5065,
				2796,
				494,
				3006,
				4715,
				2797,
				3787,
				4270,
				6155,
				6173,
				1309,
				2364,
				2365,
				2551,
				2535,
				2584,
				1157,
				2749,
				1802,
				2621,
				3249,
				3531,
				3474,
				2366,
				1572,
				3569,
				3571,
				4269,
				4273,
				4281,
				5119,
				5456,
				5463,
				5663,
				5664,
				6148,
				6149,
				6164,
				3611,
				1299,
				1254
			});

			// Token: 0x04004C4F RID: 19535
			public static float[] BonusMeleeSpeedMultiplier = ItemID.Sets.Factory.CreateFloatSet(1f, new float[]
			{
				1827f,
				0.5f,
				3013f,
				0.25f,
				3106f,
				0.33f,
				757f,
				0.75f
			});

			// Token: 0x04004C50 RID: 19536
			public static bool[] GamepadSmartQuickReach = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				2798,
				2797,
				3030,
				3262,
				3278,
				3279,
				3280,
				3281,
				3282,
				3283,
				3284,
				3285,
				3286,
				3287,
				3288,
				3289,
				3290,
				3291,
				3292,
				3315,
				3316,
				3317,
				5294,
				3389,
				2798,
				65,
				1931,
				3570,
				2750,
				3065,
				3029,
				4956,
				5669,
				5065,
				1256,
				1244,
				3014,
				113,
				218,
				495
			});

			// Token: 0x04004C51 RID: 19537
			public static bool[] Yoyo = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3262,
				3278,
				3279,
				3280,
				3281,
				3282,
				3283,
				3284,
				3285,
				3286,
				3287,
				3288,
				3289,
				3290,
				3291,
				3292,
				3315,
				3316,
				3317,
				3389,
				5294
			});

			// Token: 0x04004C52 RID: 19538
			public static bool[] AlsoABuildingItem = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3031,
				205,
				1128,
				207,
				206,
				3032,
				849,
				3620,
				509,
				851,
				850,
				3625,
				510,
				1071,
				1543,
				1072,
				1544,
				1100,
				1545,
				4820,
				4872,
				5303,
				5304,
				5302,
				5364
			});

			// Token: 0x04004C53 RID: 19539
			public static bool[] NeverLocksOn = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				496,
				1326,
				5335
			});

			// Token: 0x04004C54 RID: 19540
			public static bool[] LockOnIgnoresCollision = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				64,
				3570,
				1327,
				3006,
				1227,
				788,
				756,
				1228,
				65,
				3065,
				3473,
				3051,
				5065,
				1309,
				2364,
				2365,
				2551,
				2535,
				2584,
				1157,
				2749,
				1802,
				2621,
				3249,
				3531,
				3474,
				2366,
				1572,
				4269,
				4273,
				4281,
				4607,
				5069,
				5114,
				5119,
				5456,
				5463,
				5663,
				5664,
				6148,
				6149,
				6161,
				6164,
				3014,
				3569,
				3571
			});

			// Token: 0x04004C55 RID: 19541
			public static int[] LockOnAimAbove = ItemID.Sets.Factory.CreateIntSet(0, new int[]
			{
				1256,
				15,
				1244,
				15,
				3014,
				15,
				3569,
				15,
				3571,
				15
			});

			// Token: 0x04004C56 RID: 19542
			public static float?[] LockOnAimCompensation = ItemID.Sets.Factory.CreateCustomSet<float?>(null, new object[]
			{
				1336,
				0.2f,
				157,
				0.29f,
				2590,
				0.4f,
				3821,
				0.4f,
				160,
				0.4f
			});

			// Token: 0x04004C57 RID: 19543
			public static bool[] SingleUseInGamepad = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				8,
				427,
				3004,
				523,
				433,
				429,
				974,
				1333,
				1245,
				3114,
				430,
				3045,
				428,
				2274,
				431,
				432,
				4383,
				4384,
				4385,
				4386,
				4387,
				4388,
				5293,
				5353
			});

			// Token: 0x04004C58 RID: 19544
			public static bool[] Torches = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				8,
				427,
				3004,
				523,
				433,
				429,
				974,
				1333,
				1245,
				3114,
				430,
				3045,
				428,
				2274,
				431,
				432,
				4383,
				4384,
				4385,
				4386,
				4387,
				4388,
				5293,
				5353
			});

			// Token: 0x04004C59 RID: 19545
			public static bool[] WaterTorches = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				523,
				1333,
				4384
			});

			// Token: 0x04004C5A RID: 19546
			public static bool[] Campfires = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				966,
				3724,
				4690,
				4691,
				4692,
				3046,
				3047,
				4689,
				3048,
				4693,
				3049,
				4694,
				5299,
				3050,
				5357,
				3723
			});

			// Token: 0x04004C5B RID: 19547
			public static bool[] Glowsticks = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				282,
				286,
				3112,
				3002,
				4776,
				5643
			});

			// Token: 0x04004C5C RID: 19548
			public static short[] Workbenches = new short[]
			{
				36,
				635,
				636,
				637,
				673,
				811,
				812,
				813,
				814,
				815,
				916,
				1145,
				1398,
				1401,
				1404,
				1461,
				1511,
				1795,
				1817,
				2229,
				2251,
				2252,
				2253,
				2534,
				2631,
				2632,
				2633,
				2826,
				3156,
				3157,
				3158,
				3909,
				3910,
				3949,
				3975,
				4163,
				4184,
				4205,
				4226,
				4315,
				4584,
				5166,
				5187,
				5208
			};

			// Token: 0x04004C5D RID: 19549
			public static bool[] BossBag = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3318,
				3319,
				3320,
				3321,
				3322,
				3323,
				3324,
				3325,
				3326,
				3327,
				3328,
				3329,
				3330,
				3331,
				3332,
				3860,
				3861,
				3862,
				4782,
				4957,
				5111
			});

			// Token: 0x04004C5E RID: 19550
			public static bool[] OpenableBag = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3318,
				3319,
				3320,
				3321,
				3322,
				3323,
				3324,
				3325,
				3326,
				3327,
				3328,
				3329,
				3330,
				3331,
				3332,
				3860,
				3861,
				3862,
				4782,
				4957,
				5111,
				2334,
				2335,
				2336,
				3203,
				3204,
				3205,
				3206,
				3207,
				3208,
				4405,
				4407,
				4877,
				5002,
				3979,
				3980,
				3981,
				3982,
				3983,
				3984,
				3985,
				3986,
				3987,
				4406,
				4408,
				4878,
				5003,
				3093,
				4345,
				4410,
				1774,
				6142,
				3085,
				4879,
				1869,
				599,
				600,
				601
			});

			// Token: 0x04004C5F RID: 19551
			public static bool[] HasItemSwap = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				5325,
				4131,
				5060,
				5059,
				5324,
				5329,
				5330,
				4346,
				5391,
				5323,
				5455,
				4767,
				5453,
				5309,
				5454,
				6190,
				6195,
				5358,
				5360,
				5361,
				5359,
				5437,
				6168,
				6169,
				6193,
				6194,
				2611,
				5526
			});

			// Token: 0x04004C60 RID: 19552
			public static bool[] RecoverableImportantItem = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				3318,
				3319,
				3320,
				3321,
				3322,
				3323,
				3324,
				3325,
				3326,
				3327,
				3328,
				3329,
				3330,
				3331,
				3332,
				3860,
				3861,
				3862,
				4782,
				4957,
				5111
			});

			// Token: 0x04004C61 RID: 19553
			public static bool?[] OnlyNeedOneInInventoryOverride = ItemID.Sets.Factory.CreateCustomSet<bool?>(null, new object[]
			{
				1522,
				true,
				1523,
				true,
				1524,
				true,
				1525,
				true,
				1526,
				true,
				1527,
				true,
				3643,
				true,
				3103,
				true,
				3104,
				true,
				856,
				true,
				1299,
				true,
				329,
				true,
				4346,
				true,
				5391,
				true,
				4767,
				true,
				5453,
				true,
				5309,
				true,
				5454,
				true,
				5323,
				true,
				5455,
				true,
				6190,
				true,
				6195,
				true,
				205,
				false,
				206,
				false,
				207,
				false,
				1128,
				false,
				267,
				false,
				849,
				false
			});

			// Token: 0x04004C62 RID: 19554
			public static bool[] HasRightFire = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				4346,
				5391,
				5323,
				5455,
				4767,
				5453,
				5309,
				5454,
				6190,
				6195,
				4131,
				5325,
				5358,
				5359,
				5360,
				5361,
				3384,
				3823,
				3858,
				4760,
				3852,
				4367,
				4368,
				4369,
				4370,
				4371,
				4379,
				4610,
				4611,
				4612,
				4613,
				4648,
				4649,
				4650,
				4651,
				4669,
				4670,
				4671,
				4673,
				4674,
				4675,
				4676,
				4677,
				4681,
				4683,
				4684,
				2611,
				5526
			});

			// Token: 0x04004C63 RID: 19555
			public static bool?[] CanPassivelyStackInWorldOverride = ItemID.Sets.Factory.CreateCustomSet<bool?>(null, new object[]
			{
				71,
				false,
				72,
				false,
				73,
				false,
				74,
				false,
				3817,
				true,
				75,
				false,
				205,
				true,
				206,
				true,
				207,
				true,
				1128,
				true,
				530,
				true
			});

			// Token: 0x04004C64 RID: 19556
			public static bool[] IsRangedSpecialistWeapon = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				1156,
				3350,
				3210,
				160,
				266,
				5629,
				3821,
				5460
			});

			// Token: 0x04004C65 RID: 19557
			public static UniqueTagEffect[] UniqueTagEffects = ItemID.Sets.Factory.CreateCustomSet<UniqueTagEffect>(null, new object[]
			{
				5688,
				new WhipTagEffect
				{
					TagDamage = 3
				},
				5473,
				new WhipTagEffect
				{
					TagDamage = 3,
					PlayerBuffId = 365,
					PlayerBuffTime = 180,
					PlayerBuffAppliedManually = true
				},
				4672,
				new WhipTagEffect
				{
					TagDamage = 4
				},
				5474,
				new WhipTagEffect
				{
					TagDamage = 5
				},
				5475,
				new WhipTagEffect
				{
					TagDamage = 5
				},
				5476,
				new WhipTagEffect_Starcrash
				{
					TagDamage = 2
				},
				4913,
				new WhipTagEffect
				{
					TagDamage = 6,
					PlayerBuffId = 314,
					PlayerBuffTime = 180
				},
				5074,
				new WhipTagEffect
				{
					TagDamage = 7
				},
				4911,
				new WhipTagEffect
				{
					TagDamage = 6,
					PlayerBuffId = 312,
					PlayerBuffTime = 180,
					PlayerBuffAppliedManually = true
				},
				4678,
				new WhipTagEffect_SwordWhip
				{
					TagDamage = 9,
					PlayerBuffId = 308,
					PlayerBuffTime = 180
				},
				5477,
				new WhipTagEffect_ViolentDisplayOfFlower
				{
					TagDamage = 9
				},
				4680,
				new WhipTagEffect_DarkHarvest
				{
					TagDamage = 15,
					PlayerBuffId = 311,
					PlayerBuffTime = 180
				},
				4679,
				new WhipTagEffect
				{
					TagDamage = 8,
					CritChance = 10
				},
				5478,
				new WhipTagEffect_ElectricEel
				{
					TagDamage = 12,
					CritChance = 5
				},
				5479,
				new WhipTagEffect_Constellation
				{
					TagDuration = 480,
					TagDamage = 15,
					CritChance = 15
				},
				4914,
				new WhipTagEffect_Kaleidoscope
				{
					TagDamage = 20,
					CritChance = 10
				},
				5480,
				new WhipTagEffect_Possession
				{
					TagDamage = 25,
					CritChance = 10
				},
				4912,
				new WhipTagEffect_Firecracker()
			});

			// Token: 0x04004C66 RID: 19558
			public static bool[] IsWireableStatue = ItemID.Sets.Factory.CreateBoolSet(new int[]
			{
				441,
				449,
				466,
				471,
				3651,
				3652,
				3653,
				3654,
				3655,
				3656,
				3657,
				3658,
				3659,
				3660,
				3661,
				3662,
				3708,
				3709,
				3710,
				3711,
				3712,
				3713,
				3714,
				3715,
				3716,
				3717,
				3718,
				3719,
				3720,
				4397,
				4360,
				4342,
				4466,
				5317,
				5318,
				5319,
				440,
				443,
				444,
				445,
				446,
				452,
				454,
				459,
				463,
				464,
				478,
				473,
				2672,
				438,
				453,
				476,
				477,
				470,
				4355,
				4276
			});
		}
	}
}
