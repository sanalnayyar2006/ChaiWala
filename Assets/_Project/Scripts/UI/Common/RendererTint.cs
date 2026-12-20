using UnityEngine;

namespace ChaiWala.UI.Common
{
    /// <summary>Tints a 3D renderer without creating a material copy, so placeholder blocks can show state by colour.</summary>
    public static class RendererTint
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly MaterialPropertyBlock Block = new();

        public static void Set(Renderer renderer, Color color)
        {
            renderer.GetPropertyBlock(Block);
            Block.SetColor(BaseColor, color);
            renderer.SetPropertyBlock(Block);
        }
    }
}
