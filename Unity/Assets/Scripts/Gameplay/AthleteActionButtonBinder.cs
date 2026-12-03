using UnityEngine;
using UnityEngine.UI;

namespace Strikora.Gameplay
{
    /// <summary>Connects Unity UI buttons to the currently controlled athlete's ball actions.</summary>
    public sealed class AthleteActionButtonBinder : MonoBehaviour
    {
        [SerializeField] private Button passButton;
        [SerializeField] private Button shootButton;
        [SerializeField] private Button footballModeButton;
        [SerializeField] private Button basketballModeButton;

        private AthleteBallActions target;

        private void OnEnable()
        {
            if (passButton != null) passButton.onClick.AddListener(HandlePass);
            if (shootButton != null) shootButton.onClick.AddListener(HandleShoot);
            if (footballModeButton != null) footballModeButton.onClick.AddListener(SelectFootball);
            if (basketballModeButton != null) basketballModeButton.onClick.AddListener(SelectBasketball);
        }

        private void OnDisable()
        {
            if (passButton != null) passButton.onClick.RemoveListener(HandlePass);
            if (shootButton != null) shootButton.onClick.RemoveListener(HandleShoot);
            if (footballModeButton != null) footballModeButton.onClick.RemoveListener(SelectFootball);
            if (basketballModeButton != null) basketballModeButton.onClick.RemoveListener(SelectBasketball);
        }

        public void Bind(AthleteBallActions athleteActions)
        {
            target = athleteActions;
        }

        public void HandlePass()
        {
            if (target != null) target.Pass();
        }

        public void HandleShoot()
        {
            if (target != null) target.Shoot();
        }

        public void SelectFootball()
        {
            if (target != null) target.SetBasketballMode(false);
        }

        public void SelectBasketball()
        {
            if (target != null) target.SetBasketballMode(true);
        }
    }
}
