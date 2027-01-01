using UnityEngine;

namespace IslandSurvival.Player
{
    /// <summary>Drives the Animator from how fast the character actually moves.</summary>
    public class PlayerAnimation : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");

        [SerializeField] private Animator _animator;
        [SerializeField] private float _dampTime = 0.1f;

        private Vector3 _lastPosition;

        private void OnEnable() => _lastPosition = transform.position;

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;

            Vector3 delta = transform.position - _lastPosition;
            delta.y = 0f;
            _lastPosition = transform.position;

            _animator.SetFloat(SpeedId, delta.magnitude / Time.deltaTime, _dampTime, Time.deltaTime);
        }
    }
}