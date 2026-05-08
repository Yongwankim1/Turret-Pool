using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TurretDemo
{
    /// <summary>
    /// Turret가 인식할 수 있는 범용 Enemy 표식 컴포넌트입니다.
    /// 활성 Enemy 목록을 static registry로 관리합니다.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyTarget : MonoBehaviour
    {
        private static readonly List<EnemyTarget> ActiveTargetsInternal = new List<EnemyTarget>(64);
        [SerializeField]
        EnemySpawner spawner;
        [SerializeField]
        [Tooltip("향후 진영 분리 확장을 위한 팀 식별자입니다.")]
        private int teamId;

        [SerializeField]
        [Tooltip("최대 체력입니다.")]
        private float maxHealth = 10f;

        [SerializeField]
        [Tooltip("사망 위치 표시용 marker를 잠깐 남길지 여부입니다.")]
        private bool showDeathMarker = true;

        [SerializeField]
        [Tooltip("사망 marker 유지 시간(초).")]
        private float deathMarkerLifeTimeSeconds = 0.35f;

        [SerializeField]
        [Tooltip("비워두면 transform.position을 조준점으로 사용합니다.")]
        private Transform aimPoint;

        private float currentHealth;

        public static IReadOnlyList<EnemyTarget> ActiveTargets => ActiveTargetsInternal;

        public int TeamId => teamId;

        public float CurrentHealth => currentHealth;

        public Transform CachedTransform => transform;

        public Vector3 AimWorldPosition => aimPoint != null ? aimPoint.position : transform.position;

        [SerializeField]
        private float spawn_Effect_Time = 0.25f;
        [SerializeField]
        private float spawn_Start_Scale = 0.2f;
        [SerializeField]
        private float spawn_Rise_Height = 0.5f;

        private Coroutine spawn_Coroutine;
        private Vector3 origin_Scale;
        private Color origin_Color;
        bool is_Spawning;
        private void Awake()
        {
            origin_Scale = transform.localScale;
        }
        private void OnEnable()
        {
            currentHealth = maxHealth;

            if (!ActiveTargetsInternal.Contains(this))
            {
                ActiveTargetsInternal.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveTargetsInternal.Remove(this);
        }
        public void Initialize(EnemySpawner spawner)
        {
            this.spawner = spawner;
            spawn_Coroutine = StartCoroutine(Spawn_Effect_Coroutine());
        }
        private IEnumerator Spawn_Effect_Coroutine()
        {
            is_Spawning = true;

            Vector3 start_Pos = transform.position - Vector3.up * spawn_Rise_Height;
            Vector3 end_Pos = transform.position;

            Vector3 start_Scale = origin_Scale * spawn_Start_Scale;
            Vector3 end_Scale = origin_Scale;

            transform.position = start_Pos;
            transform.localScale = start_Scale;

            float time = 0f;

            while (time < spawn_Effect_Time)
            {
                time += Time.deltaTime;

                float t = time / spawn_Effect_Time;

                transform.position = Vector3.Lerp(start_Pos, end_Pos, t);
                transform.localScale = Vector3.Lerp(start_Scale, end_Scale, t);

                yield return null;
            }

            transform.position = end_Pos;
            transform.localScale = end_Scale;

            is_Spawning = false;
            spawn_Coroutine = null;
        }
        /// <summary>
        /// 피격 데미지를 적용하고 체력이 0 이하가 되면 Enemy를 제거합니다.
        /// </summary>
        /// <param name="damageAmount">적용할 데미지량.</param>
        /// <returns>데미지가 적용되면 true를 반환합니다.</returns>
        public bool ApplyDamage(float damageAmount)
        {
            if (damageAmount <= 0f)
            {
                return false;
            }

            currentHealth -= damageAmount;
            if (currentHealth <= 0f)
            {
                Die();
            }

            return true;
        }

        private void Die()
        {
            if (showDeathMarker)
            {
                CreateDeathMarker();
            }

            spawner.ReturnToPool(gameObject);
        }

        private void CreateDeathMarker()
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "EnemyDeathMarker";
            marker.transform.position = AimWorldPosition;
            marker.transform.localScale = Vector3.one * 0.45f;

            Collider markerCollider = marker.GetComponent<Collider>();
            if (markerCollider != null)
            {
                Destroy(markerCollider);
            }

            Renderer markerRenderer = marker.GetComponent<Renderer>();
            if (markerRenderer != null)
            {
                // 사망 지점을 눈에 띄게 보여주기 위한 임시 색상입니다.
                markerRenderer.material.color = new Color(1f, 0.2f, 0.2f, 1f);
            }

            Destroy(marker, deathMarkerLifeTimeSeconds);
        }
    }
}
