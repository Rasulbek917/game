using UnityEngine;

namespace OrbitalFrontier
{
    public sealed class CosmodromeRadar : MonoBehaviour
    {
        void Update() { transform.Rotate(0, 12f * Time.deltaTime, 0, Space.World); }
    }
}
