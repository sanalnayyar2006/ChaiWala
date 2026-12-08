using System;
using ChaiWala.Core.Randomness;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Game;
using ChaiWala.UI.Hud;
using ChaiWala.UI.Rush;
using ChaiWala.UI.Summary;
using UnityEngine;

namespace ChaiWala.App.Scenes
{
    /// <summary>Builds the Game scene's day loop from app services and drives it every frame.</summary>
    [DisallowMultipleComponent]
    public sealed class GameInstaller : MonoBehaviour, ISceneInstaller
    {
        [SerializeField] private RushView _rushView;
        [SerializeField] private HudView _hudView;
        [SerializeField] private DaySummaryView _summaryView;

        private GamePresenter _presenter;

        public void Install(AppServices services)
        {
            // Until save/resume exists, play starts at the first stage.
            var stageNumber = FirstStageNumber(services);
            var customers = services.Content.GetAll<CustomerDefinition>();
            var random = new SystemRandomSource();
            var layout = _rushView.CreateLayout();

            var hud = new HudPresenter(_hudView, services.Wallet, services.GameClock);
            _presenter = new GamePresenter(
                _rushView,
                hud,
                _summaryView,
                () => new RushSession(
                    services.RushConfig,
                    services.GameClock,
                    services.Wallet,
                    random,
                    customers,
                    stageNumber,
                    layout));
            _presenter.StartDay();
        }

        private void Update()
        {
            _presenter?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
            _presenter = null;
        }

        private static int FirstStageNumber(AppServices services)
        {
            var stages = services.Content.GetAll<StageDefinition>();
            if (stages.Count == 0)
            {
                throw new InvalidOperationException("Content has no stages.");
            }

            var first = int.MaxValue;
            foreach (var stage in stages)
            {
                first = Math.Min(first, stage.Number);
            }

            return first;
        }
    }
}
