using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>A roster with a set number of hired staff, for tests that only count them.</summary>
    public sealed class FakeStaffRoster : IStaffRoster
    {
        private readonly List<OwnedStaff> _staff = new();

        public FakeStaffRoster(ContentTestUtility content, int hired)
        {
            for (var index = 0; index < hired; index++)
            {
                var member = new OwnedStaff(content.Create<EmployeeDefinition>($"staff_{index}"));
                member.Set(1);
                _staff.Add(member);
            }
        }

        public IReadOnlyList<OwnedStaff> Staff => _staff;

        public event Action<OwnedStaff> Changed
        {
            add { }
            remove { }
        }

        public UpgradeOffer GetOffer(OwnedStaff staff) => throw new NotSupportedException();

        public bool TryBuy(OwnedStaff staff) => throw new NotSupportedException();
    }
}
