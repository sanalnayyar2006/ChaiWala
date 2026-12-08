using System;
using ChaiWala.Core.Save;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Rush;
using UnityEngine;

namespace ChaiWala.Gameplay.Progress
{
    /// <summary>Reads and writes <see cref="ProgressData"/>, repairing values a stored file could get wrong.</summary>
    public sealed class ProgressStore
    {
        private static readonly SaveKey SaveKey = new("progress");

        private readonly ISaveService _saveService;
        private readonly IContentDatabase _content;
        private readonly EconomyConfig _economy;

        public ProgressStore(ISaveService saveService, IContentDatabase content, EconomyConfig economy)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _economy = economy != null ? economy : throw new ArgumentNullException(nameof(economy));
        }

        /// <summary>The saved progress, or a new game if nothing readable is stored.</summary>
        public ProgressData Load()
        {
            if (!_saveService.TryLoad<ProgressData>(SaveKey, out var data) || data == null)
            {
                return CreateNew();
            }

            data.Coins = Math.Max(0L, data.Coins);
            data.Day = Math.Max(0, data.Day);
            if (data.Day == 0 || (data.Rush != null && data.Rush.Phase is not (RushPhase.Open or RushPhase.Closing)))
            {
                data.Rush = null;
            }

            return data;
        }

        public void Write(ProgressData data)
        {
            _saveService.Save(SaveKey, data ?? throw new ArgumentNullException(nameof(data)));
        }

        /// <summary>The saved stage, or the first stage if the id is missing or no longer in content.</summary>
        public StageDefinition ResolveStage(string stageId)
        {
            if (!string.IsNullOrEmpty(stageId) && _content.TryGet(stageId, out StageDefinition saved))
            {
                return saved;
            }

            if (!string.IsNullOrEmpty(stageId))
            {
                Debug.LogWarning($"Saved stage '{stageId}' is not in content; starting from the first stage.");
            }

            return FirstStage();
        }

        private ProgressData CreateNew()
        {
            return new ProgressData
            {
                Coins = _economy.StartingCoins,
                Day = 0,
                StageId = FirstStage().Id,
            };
        }

        private StageDefinition FirstStage()
        {
            StageDefinition first = null;
            foreach (var stage in _content.GetAll<StageDefinition>())
            {
                if (first == null || stage.Number < first.Number)
                {
                    first = stage;
                }
            }

            return first != null ? first : throw new InvalidOperationException("Content has no stages.");
        }
    }
}
