using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>
    /// Holds the player's equipment. A new game owns each line's first tier at level 1 when that tier
    /// is free (unlock cost 0); other lines start unowned.
    /// </summary>
    public sealed class EquipmentInventory : IEquipmentInventory
    {
        private readonly List<OwnedEquipment> _lines = new();

        public EquipmentInventory(IContentDatabase content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            foreach (var definition in content.GetAll<EquipmentDefinition>())
            {
                var startsOwned = definition.Tiers.Count > 0 && definition.Tiers[0].UnlockCost == 0;
                _lines.Add(new OwnedEquipment(
                    definition,
                    startsOwned ? 0 : OwnedEquipment.NotOwned,
                    UpgradeCurve.FirstLevel));
            }
        }

        public IReadOnlyList<OwnedEquipment> Lines => _lines;

        public event Action<OwnedEquipment> Changed;

        /// <summary>Applies saved entries. Unknown ids are ignored; tiers and levels are clamped to content.</summary>
        public void Restore(IEnumerable<EquipmentSaveEntry> saved)
        {
            if (saved == null)
            {
                return;
            }

            foreach (var entry in saved)
            {
                var line = entry == null ? null : Find(entry.EquipmentId);
                if (line == null)
                {
                    continue;
                }

                var tiers = line.Definition.Tiers;
                if (entry.TierIndex < 0 || tiers.Count == 0)
                {
                    line.Set(OwnedEquipment.NotOwned, 0);
                    continue;
                }

                var tierIndex = Math.Min(entry.TierIndex, tiers.Count - 1);
                var maxLevel = tiers[tierIndex].Progression.Levels.MaxLevel;
                line.Set(tierIndex, Math.Clamp(entry.Level, UpgradeCurve.FirstLevel, maxLevel));
            }
        }

        public List<EquipmentSaveEntry> Capture()
        {
            var entries = new List<EquipmentSaveEntry>(_lines.Count);
            foreach (var line in _lines)
            {
                entries.Add(new EquipmentSaveEntry
                {
                    EquipmentId = line.Definition.Id,
                    TierIndex = line.TierIndex,
                    Level = line.Level,
                });
            }

            return entries;
        }

        internal void Set(OwnedEquipment line, int tierIndex, int level)
        {
            if (!_lines.Contains(line))
            {
                throw new ArgumentException("Equipment line is not in this inventory.", nameof(line));
            }

            line.Set(tierIndex, level);
            Changed?.Invoke(line);
        }

        private OwnedEquipment Find(string id)
        {
            foreach (var line in _lines)
            {
                if (line.Definition.Id == id)
                {
                    return line;
                }
            }

            return null;
        }
    }
}
