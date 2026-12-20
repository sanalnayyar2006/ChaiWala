using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Tutorial
{
    /// <summary>The words the tutorial shows: a prompt per guided step and a card per topic.</summary>
    [CreateAssetMenu(fileName = "TutorialConfig", menuName = "ChaiWala/Gameplay/Tutorial Config")]
    public sealed class TutorialConfig : ScriptableObject
    {
        [SerializeField, TextArea] private string _takeOrderPrompt;
        [SerializeField, TextArea] private string _brewPrompt;
        [SerializeField, TextArea] private string _servePrompt;
        [SerializeField] private List<TopicText> _cards = new();

        public string PromptFor(GuidedStep step)
        {
            return step switch
            {
                GuidedStep.TakeOrder => _takeOrderPrompt,
                GuidedStep.Brew => _brewPrompt,
                GuidedStep.Serve => _servePrompt,
                _ => string.Empty,
            };
        }

        /// <returns>The card message, or an empty string if the topic has none.</returns>
        public string CardFor(TutorialTopic topic)
        {
            foreach (var card in _cards)
            {
                if (card.Topic == topic)
                {
                    return card.Message;
                }
            }

            return string.Empty;
        }

        public void CollectErrors(ICollection<string> errors)
        {
            foreach (var step in new[] { GuidedStep.TakeOrder, GuidedStep.Brew, GuidedStep.Serve })
            {
                if (string.IsNullOrWhiteSpace(PromptFor(step)))
                {
                    errors.Add($"prompt for {step} is empty.");
                }
            }

            foreach (TutorialTopic topic in Enum.GetValues(typeof(TutorialTopic)))
            {
                if (string.IsNullOrWhiteSpace(CardFor(topic)))
                {
                    errors.Add($"card for {topic} is missing or empty.");
                }
            }
        }

        [Serializable]
        private struct TopicText
        {
            [SerializeField] private TutorialTopic _topic;
            [SerializeField, TextArea] private string _message;

            public TutorialTopic Topic => _topic;

            public string Message => _message;
        }
    }
}
