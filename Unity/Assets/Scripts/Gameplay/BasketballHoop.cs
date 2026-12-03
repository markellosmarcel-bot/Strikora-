using UnityEngine;
using System;

namespace Strikora.Gameplay
{
    /// <summary>Simple trigger-based scoring volume. Place trigger below the rim.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class BasketballHoop : MonoBehaviour
    {
        public event Action<int> OnScore;
        [SerializeField] private int points = 2;
        private void Reset() { GetComponent<Collider>().isTrigger = true; }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<SportsBall>() == null) return;
            OnScore?.Invoke(points);
        }
    }
}