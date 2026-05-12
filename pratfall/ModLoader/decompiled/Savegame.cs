using System.Collections.Generic;
using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;

[MemoryPackable(GenerateType.Object)]
public class Savegame : IMemoryPackable<Savegame>, IMemoryPackFormatterRegister
{
	[MemoryPackOrder(0)]
	public ulong Playtime { get; set; }

	[MemoryPackOrder(1)]
	public bool DebugPerformanceMonitorLimitSamples { get; set; } = true;

	[MemoryPackOrder(2)]
	public int DebugPerformanceMonitorMaxSamples { get; set; } = 600;

	[MemoryPackOrder(3)]
	public List<PerformanceMonitorType> DebugPerformanceMonitorEnabledTypes { get; set; } = new List<PerformanceMonitorType>();

	[MemoryPackOrder(4)]
	public int PlayerColorIndex { get; set; }

	[MemoryPackOrder(5)]
	public int NoseColorIndex { get; set; }

	[MemoryPackOrder(6)]
	public int ShirtColorIndex { get; set; }

	[MemoryPackOrder(7)]
	public List<string> EquippedCosmeticConfigs { get; set; } = new List<string>();

	[MemoryPackOrder(8)]
	public List<string> UnlockedCreatorCodes { get; set; } = new List<string>();

	[MemoryPackOrder(9)]
	public List<string> NewlyUnlockedStats { get; set; } = new List<string>();

	[MemoryPackOrder(10)]
	public uint RunCount { get; set; }

	[MemoryPackOrder(11)]
	public uint SuccessfulRunCount { get; set; }

	[MemoryPackOrder(12)]
	public uint FailedRunCount => RunCount - SuccessfulRunCount;

	[MemoryPackOrder(13)]
	public int FlareThrowCount { get; set; }

	[MemoryPackOrder(14)]
	public int PlayerCatchCount { get; set; }

	[MemoryPackOrder(15)]
	public int DeathByExplosionCount { get; set; }

	[MemoryPackOrder(16)]
	public int DirectPlayerRevivesCount { get; set; }

	[MemoryPackOrder(17)]
	public int IndirectRevivesCount { get; set; }

	[MemoryPackOrder(18)]
	public int DepthDescendedAmount { get; set; }

	[MemoryPackOrder(19)]
	public int TotalDeaths { get; set; }

	[MemoryPackOrder(20)]
	public int TotalWins { get; set; }

	[MemoryPackOrder(21)]
	public List<string> UnlockedStatConfigs { get; set; } = new List<string>();

	[MemoryPackOrder(22)]
	public Dictionary<string, float> SavedVoiceGainLevels { get; set; } = new Dictionary<string, float>();

	public void ValidateSavegame()
	{
		if (EquippedCosmeticConfigs == null)
		{
			EquippedCosmeticConfigs = new List<string>();
		}
		if (UnlockedCreatorCodes == null)
		{
			UnlockedCreatorCodes = new List<string>();
		}
		if (NewlyUnlockedStats == null)
		{
			NewlyUnlockedStats = new List<string>();
		}
		if (UnlockedStatConfigs == null)
		{
			UnlockedStatConfigs = new List<string>();
		}
		if (SavedVoiceGainLevels == null)
		{
			SavedVoiceGainLevels = new Dictionary<string, float>();
		}
	}

	static Savegame()
	{
		MemoryPackFormatterProvider.Register<Savegame>();
	}

	[Preserve]
	static void IMemoryPackFormatterRegister.RegisterFormatter()
	{
		if (!MemoryPackFormatterProvider.IsRegistered<Savegame>())
		{
			MemoryPackFormatterProvider.Register(new MemoryPackableFormatter<Savegame>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<Savegame[]>())
		{
			MemoryPackFormatterProvider.Register(new ArrayFormatter<Savegame>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<List<PerformanceMonitorType>>())
		{
			MemoryPackFormatterProvider.Register(new ListFormatter<PerformanceMonitorType>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<PerformanceMonitorType>())
		{
			MemoryPackFormatterProvider.Register(new UnmanagedFormatter<PerformanceMonitorType>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
		{
			MemoryPackFormatterProvider.Register(new ListFormatter<string>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, float>>())
		{
			MemoryPackFormatterProvider.Register(new DictionaryFormatter<string, float>());
		}
	}

	[Preserve]
	static void IMemoryPackable<Savegame>.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Savegame? value)
	{
		if (value == null)
		{
			writer.WriteNullObjectHeader();
			return;
		}
		writer.WriteUnmanagedWithObjectHeader<ulong, bool, int>(23, value.Playtime, value.DebugPerformanceMonitorLimitSamples, value.DebugPerformanceMonitorMaxSamples);
		writer.WriteValue<List<PerformanceMonitorType>>(value.DebugPerformanceMonitorEnabledTypes);
		writer.WriteUnmanaged<int, int, int>(value.PlayerColorIndex, value.NoseColorIndex, value.ShirtColorIndex);
		writer.WriteValue<List<string>>(value.EquippedCosmeticConfigs);
		writer.WriteValue<List<string>>(value.UnlockedCreatorCodes);
		writer.WriteValue<List<string>>(value.NewlyUnlockedStats);
		writer.WriteUnmanaged<uint, uint, uint, int, int, int, int, int, int, int, int>(value.RunCount, value.SuccessfulRunCount, value.FailedRunCount, value.FlareThrowCount, value.PlayerCatchCount, value.DeathByExplosionCount, value.DirectPlayerRevivesCount, value.IndirectRevivesCount, value.DepthDescendedAmount, value.TotalDeaths, value.TotalWins);
		writer.WriteValue<List<string>>(value.UnlockedStatConfigs);
		writer.WriteValue<Dictionary<string, float>>(value.SavedVoiceGainLevels);
	}

	[Preserve]
	static void IMemoryPackable<Savegame>.Deserialize(ref MemoryPackReader reader, scoped ref Savegame? value)
	{
		if (!reader.TryReadObjectHeader(out var memberCount))
		{
			value = null;
			return;
		}
		ulong value2;
		bool value3;
		int value4;
		List<PerformanceMonitorType> value5;
		int value6;
		int value7;
		int value8;
		List<string> value9;
		List<string> value10;
		List<string> value11;
		uint value12;
		uint value13;
		int value15;
		int value16;
		int value17;
		int value18;
		int value19;
		int value20;
		int value21;
		int value22;
		List<string> value23;
		Dictionary<string, float> value24;
		if (memberCount == 23)
		{
			uint value14;
			if (value != null)
			{
				value2 = value.Playtime;
				value3 = value.DebugPerformanceMonitorLimitSamples;
				value4 = value.DebugPerformanceMonitorMaxSamples;
				value5 = value.DebugPerformanceMonitorEnabledTypes;
				value6 = value.PlayerColorIndex;
				value7 = value.NoseColorIndex;
				value8 = value.ShirtColorIndex;
				value9 = value.EquippedCosmeticConfigs;
				value10 = value.UnlockedCreatorCodes;
				value11 = value.NewlyUnlockedStats;
				value12 = value.RunCount;
				value13 = value.SuccessfulRunCount;
				value14 = value.FailedRunCount;
				value15 = value.FlareThrowCount;
				value16 = value.PlayerCatchCount;
				value17 = value.DeathByExplosionCount;
				value18 = value.DirectPlayerRevivesCount;
				value19 = value.IndirectRevivesCount;
				value20 = value.DepthDescendedAmount;
				value21 = value.TotalDeaths;
				value22 = value.TotalWins;
				value23 = value.UnlockedStatConfigs;
				value24 = value.SavedVoiceGainLevels;
				reader.ReadUnmanaged<ulong>(out value2);
				reader.ReadUnmanaged<bool>(out value3);
				reader.ReadUnmanaged<int>(out value4);
				reader.ReadValue(ref value5);
				reader.ReadUnmanaged<int>(out value6);
				reader.ReadUnmanaged<int>(out value7);
				reader.ReadUnmanaged<int>(out value8);
				reader.ReadValue(ref value9);
				reader.ReadValue(ref value10);
				reader.ReadValue(ref value11);
				reader.ReadUnmanaged<uint>(out value12);
				reader.ReadUnmanaged<uint>(out value13);
				reader.ReadUnmanaged<uint>(out value14);
				reader.ReadUnmanaged<int>(out value15);
				reader.ReadUnmanaged<int>(out value16);
				reader.ReadUnmanaged<int>(out value17);
				reader.ReadUnmanaged<int>(out value18);
				reader.ReadUnmanaged<int>(out value19);
				reader.ReadUnmanaged<int>(out value20);
				reader.ReadUnmanaged<int>(out value21);
				reader.ReadUnmanaged<int>(out value22);
				reader.ReadValue(ref value23);
				reader.ReadValue(ref value24);
				goto IL_0493;
			}
			reader.ReadUnmanaged<ulong, bool, int>(out value2, out value3, out value4);
			value5 = reader.ReadValue<List<PerformanceMonitorType>>();
			reader.ReadUnmanaged<int, int, int>(out value6, out value7, out value8);
			value9 = reader.ReadValue<List<string>>();
			value10 = reader.ReadValue<List<string>>();
			value11 = reader.ReadValue<List<string>>();
			reader.ReadUnmanaged<uint, uint, uint, int, int, int, int, int, int, int, int>(out value12, out value13, out value14, out value15, out value16, out value17, out value18, out value19, out value20, out value21, out value22);
			value23 = reader.ReadValue<List<string>>();
			value24 = reader.ReadValue<Dictionary<string, float>>();
		}
		else
		{
			if (memberCount > 23)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(Savegame), 23, memberCount);
				return;
			}
			uint value14;
			if (value == null)
			{
				value2 = 0uL;
				value3 = false;
				value4 = 0;
				value5 = null;
				value6 = 0;
				value7 = 0;
				value8 = 0;
				value9 = null;
				value10 = null;
				value11 = null;
				value12 = 0u;
				value13 = 0u;
				value14 = 0u;
				value15 = 0;
				value16 = 0;
				value17 = 0;
				value18 = 0;
				value19 = 0;
				value20 = 0;
				value21 = 0;
				value22 = 0;
				value23 = null;
				value24 = null;
			}
			else
			{
				value2 = value.Playtime;
				value3 = value.DebugPerformanceMonitorLimitSamples;
				value4 = value.DebugPerformanceMonitorMaxSamples;
				value5 = value.DebugPerformanceMonitorEnabledTypes;
				value6 = value.PlayerColorIndex;
				value7 = value.NoseColorIndex;
				value8 = value.ShirtColorIndex;
				value9 = value.EquippedCosmeticConfigs;
				value10 = value.UnlockedCreatorCodes;
				value11 = value.NewlyUnlockedStats;
				value12 = value.RunCount;
				value13 = value.SuccessfulRunCount;
				value14 = value.FailedRunCount;
				value15 = value.FlareThrowCount;
				value16 = value.PlayerCatchCount;
				value17 = value.DeathByExplosionCount;
				value18 = value.DirectPlayerRevivesCount;
				value19 = value.IndirectRevivesCount;
				value20 = value.DepthDescendedAmount;
				value21 = value.TotalDeaths;
				value22 = value.TotalWins;
				value23 = value.UnlockedStatConfigs;
				value24 = value.SavedVoiceGainLevels;
			}
			if (memberCount != 0)
			{
				reader.ReadUnmanaged<ulong>(out value2);
				if (memberCount != 1)
				{
					reader.ReadUnmanaged<bool>(out value3);
					if (memberCount != 2)
					{
						reader.ReadUnmanaged<int>(out value4);
						if (memberCount != 3)
						{
							reader.ReadValue(ref value5);
							if (memberCount != 4)
							{
								reader.ReadUnmanaged<int>(out value6);
								if (memberCount != 5)
								{
									reader.ReadUnmanaged<int>(out value7);
									if (memberCount != 6)
									{
										reader.ReadUnmanaged<int>(out value8);
										if (memberCount != 7)
										{
											reader.ReadValue(ref value9);
											if (memberCount != 8)
											{
												reader.ReadValue(ref value10);
												if (memberCount != 9)
												{
													reader.ReadValue(ref value11);
													if (memberCount != 10)
													{
														reader.ReadUnmanaged<uint>(out value12);
														if (memberCount != 11)
														{
															reader.ReadUnmanaged<uint>(out value13);
															if (memberCount != 12)
															{
																reader.ReadUnmanaged<uint>(out value14);
																if (memberCount != 13)
																{
																	reader.ReadUnmanaged<int>(out value15);
																	if (memberCount != 14)
																	{
																		reader.ReadUnmanaged<int>(out value16);
																		if (memberCount != 15)
																		{
																			reader.ReadUnmanaged<int>(out value17);
																			if (memberCount != 16)
																			{
																				reader.ReadUnmanaged<int>(out value18);
																				if (memberCount != 17)
																				{
																					reader.ReadUnmanaged<int>(out value19);
																					if (memberCount != 18)
																					{
																						reader.ReadUnmanaged<int>(out value20);
																						if (memberCount != 19)
																						{
																							reader.ReadUnmanaged<int>(out value21);
																							if (memberCount != 20)
																							{
																								reader.ReadUnmanaged<int>(out value22);
																								if (memberCount != 21)
																								{
																									reader.ReadValue(ref value23);
																									if (memberCount != 22)
																									{
																										reader.ReadValue(ref value24);
																										_ = 23;
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			if (value != null)
			{
				goto IL_0493;
			}
		}
		value = new Savegame
		{
			Playtime = value2,
			DebugPerformanceMonitorLimitSamples = value3,
			DebugPerformanceMonitorMaxSamples = value4,
			DebugPerformanceMonitorEnabledTypes = value5,
			PlayerColorIndex = value6,
			NoseColorIndex = value7,
			ShirtColorIndex = value8,
			EquippedCosmeticConfigs = value9,
			UnlockedCreatorCodes = value10,
			NewlyUnlockedStats = value11,
			RunCount = value12,
			SuccessfulRunCount = value13,
			FlareThrowCount = value15,
			PlayerCatchCount = value16,
			DeathByExplosionCount = value17,
			DirectPlayerRevivesCount = value18,
			IndirectRevivesCount = value19,
			DepthDescendedAmount = value20,
			TotalDeaths = value21,
			TotalWins = value22,
			UnlockedStatConfigs = value23,
			SavedVoiceGainLevels = value24
		};
		return;
		IL_0493:
		value.Playtime = value2;
		value.DebugPerformanceMonitorLimitSamples = value3;
		value.DebugPerformanceMonitorMaxSamples = value4;
		value.DebugPerformanceMonitorEnabledTypes = value5;
		value.PlayerColorIndex = value6;
		value.NoseColorIndex = value7;
		value.ShirtColorIndex = value8;
		value.EquippedCosmeticConfigs = value9;
		value.UnlockedCreatorCodes = value10;
		value.NewlyUnlockedStats = value11;
		value.RunCount = value12;
		value.SuccessfulRunCount = value13;
		value.FlareThrowCount = value15;
		value.PlayerCatchCount = value16;
		value.DeathByExplosionCount = value17;
		value.DirectPlayerRevivesCount = value18;
		value.IndirectRevivesCount = value19;
		value.DepthDescendedAmount = value20;
		value.TotalDeaths = value21;
		value.TotalWins = value22;
		value.UnlockedStatConfigs = value23;
		value.SavedVoiceGainLevels = value24;
	}
}
