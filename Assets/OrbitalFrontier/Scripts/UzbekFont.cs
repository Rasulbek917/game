using TMPro;
using UnityEngine;

namespace OrbitalFrontier
{
    public static class UzbekFont
    {
        static TMP_FontAsset cached;

        public static TMP_FontAsset Get()
        {
            if (cached != null) return cached;
            Font systemFont = Resources.Load<Font>("UzbekRoboto");
            if (systemFont == null) return null;
            cached = TMP_FontAsset.CreateFontAsset(systemFont);
            return cached;
        }
    }
}
