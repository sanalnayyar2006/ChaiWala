using ChaiWala.UI.Common;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.Tests.EditMode
{
    public sealed class CupPipsViewTests
    {
        private static readonly Color Full = Color.red;
        private static readonly Color Empty = Color.gray;
        private GameObject _root;
        private CupPipsView _view;
        private Image _icon;
        private Image[] _pips;
        private TMP_Text _count;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Pips");
            _icon = new GameObject("Icon").AddComponent<Image>();
            _count = new GameObject("Count").AddComponent<TextMeshProUGUI>();
            _pips = new Image[3];
            for (var i = 0; i < _pips.Length; i++)
            {
                _pips[i] = new GameObject($"Pip{i}").AddComponent<Image>();
                _pips[i].transform.SetParent(_root.transform);
            }

            _icon.transform.SetParent(_root.transform);
            _count.transform.SetParent(_root.transform);
            _view = _root.AddComponent<CupPipsView>();
            SerializedTestUtility.Set(_view, "_icon", p => p.objectReferenceValue = _icon);
            SerializedTestUtility.Set(_view, "_countText", p => p.objectReferenceValue = _count);
            SerializedTestUtility.Set(_view, "_fullColor", p => p.colorValue = Full);
            SerializedTestUtility.Set(_view, "_emptyColor", p => p.colorValue = Empty);
            SerializedTestUtility.Set(_view, "_pips", p =>
            {
                p.arraySize = _pips.Length;
                for (var i = 0; i < _pips.Length; i++)
                {
                    p.GetArrayElementAtIndex(i).objectReferenceValue = _pips[i];
                }
            });
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        [Test]
        public void Show_WithinPipCount_ShowsOnePipPerCupOfCapacity()
        {
            _view.Show(1, 2, null);

            Assert.IsTrue(_pips[0].gameObject.activeSelf);
            Assert.IsTrue(_pips[1].gameObject.activeSelf);
            Assert.IsFalse(_pips[2].gameObject.activeSelf);
            Assert.AreEqual(Full, _pips[0].color);
            Assert.AreEqual(Empty, _pips[1].color);
            Assert.IsFalse(_count.gameObject.activeSelf);
            Assert.IsFalse(_icon.gameObject.activeSelf, "No recipe, no icon.");
        }

        [Test]
        public void Show_AbovePipCount_ShowsTheCountInstead()
        {
            var sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.zero);
            _view.Show(4, 5, sprite);

            foreach (var pip in _pips)
            {
                Assert.IsFalse(pip.gameObject.activeSelf);
            }

            Assert.IsTrue(_count.gameObject.activeSelf);
            Assert.AreEqual("4/5", _count.text);
            Assert.IsTrue(_icon.gameObject.activeSelf);
            Object.DestroyImmediate(sprite);
        }
    }
}
