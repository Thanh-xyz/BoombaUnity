using System.Collections;
using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Player
{
    public class PetFollower : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;
        public float followDistance = 0.85f;
        public float stopDistance = 0.62f;
        public float moveSpeed = 4.6f;
        public float teleportDistance = 6f;

        [Header("Spine")]
        public SkeletonAnimation skeletonAnimation;
        public string sortingLayerName = "Characters";
        public PetData currentPetData;

        private SpineFacingDir _facing = SpineFacingDir.Down;
        private string _currentAnim;
        private bool _isMoving;
        private bool _isPlayingSkillAnim;
        private bool _isRidingMode;
        private bool _isFlyMode;
        private int _activeVisualId;
        private Vector3 _baseVisualPos;
        private Coroutine _jumpRoutine;
        private YSortRenderer _ySort;
        private MeshRenderer _petMr;

        public SpineFacingDir Facing => _facing;
        public bool IsRidingMode => _isRidingMode;
        public bool IsFlyMode => _isFlyMode;
        public int ActiveVisualId => _activeVisualId;

        public static int ResolveActivePetVisualId(int basePetId, int petLevel)
        {
            if (basePetId <= 0) return 0;
            // Authentic APK pet.txt: evolutionStar = [5] (evolves at 5 stars, NOT level 30)
            int star = PlayerPrefs.GetInt($"BoomBa_PetStar_{basePetId}", 1);
            if (star < 5 || PlayerPrefs.GetInt($"BoomBa_PetEvolved_{basePetId}", 0) != 1) return basePetId;
            return basePetId switch
            {
                3 => 300,   // Mái Mơ tiến hóa (lstFly)
                4 => 400,   // Gấu Tồ tiến hóa (lstBike — Gấu Bắc Cực)
                6 => 600,   // Ngựa Bảnh tiến hóa (lstFly)
                11 => 1100, // Rồng HP tiến hóa (lstBike)
                _ => basePetId
            };
        }

        public static bool IsBikeVisualId(int visualId)
        {
            return visualId == 6 || visualId == 7 || visualId == 8 || visualId == 10 || visualId == 11
                   || visualId == 400 || visualId == 1100;
        }

        public static bool IsFlyVisualId(int visualId)
        {
            return visualId == 300 || visualId == 600;
        }

        public static bool IsBaseBikePetId(int petId)
        {
            return petId == 6 || petId == 7 || petId == 8 || petId == 10 || petId == 11;
        }

        private void Awake()
        {
            if (skeletonAnimation == null)
                skeletonAnimation = GetComponentInChildren<SkeletonAnimation>();

            if (skeletonAnimation != null)
            {
                _baseVisualPos = skeletonAnimation.transform.localPosition;
                skeletonAnimation.pmaVertexColors = false;
                skeletonAnimation.Initialize(false);
                _petMr = skeletonAnimation.GetComponent<MeshRenderer>();
                if (_petMr != null && !string.IsNullOrEmpty(sortingLayerName))
                    _petMr.sortingLayerName = sortingLayerName;

                // Ensure YSortRenderer exists without duplicating existing SortingGroup/YSortRenderer
                _ySort = GetComponent<YSortRenderer>();
                if (_ySort == null)
                {
                    _ySort = gameObject.AddComponent<YSortRenderer>();
                    _ySort.genericRenderer = _petMr;
                    _ySort.referenceTransform = transform;
                }
            }
        }

        private void Start()
        {
            if (target == null)
            {
                var player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                    target = player.transform;
            }

            if (target != null)
            {
                transform.position = target.position + new Vector3(-0.7f, -0.15f, 0f);
            }

            if (currentPetData != null)
                ApplyPetData(currentPetData);
            else
                PlayAnim("Idle_Down", true);

            SyncHeroRidingAnim();
        }

        public void ApplyPetData(PetData data)
        {
            if (data == null || data.id <= 0)
            {
                HidePetVisual();
                return;
            }
            ApplyPetData(data, null, data.id);
        }

        public void ApplyPetData(PetData data, SkeletonDataAsset overrideSkeleton, int visualId)
        {
            if (data == null || data.id <= 0 || visualId <= 0)
            {
                HidePetVisual();
                return;
            }
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
            if (_jumpRoutine != null)
            {
                StopCoroutine(_jumpRoutine);
                _jumpRoutine = null;
            }
            if (skeletonAnimation != null)
                skeletonAnimation.transform.localPosition = _baseVisualPos;

            currentPetData = data;
            if (_petMr == null && skeletonAnimation != null)
                _petMr = skeletonAnimation.GetComponent<MeshRenderer>();
            if (_petMr != null)
                _petMr.enabled = true;
            _activeVisualId = visualId > 0 ? visualId : data.id;
            _isRidingMode = _activeVisualId > 0 ? IsBikeVisualId(_activeVisualId) : data.isBike;
            _isFlyMode = IsFlyVisualId(_activeVisualId);

            if (_ySort == null) _ySort = GetComponent<YSortRenderer>();
            if (_ySort != null) _ySort.enabled = !_isRidingMode;

            SkeletonDataAsset skelToUse = overrideSkeleton != null ? overrideSkeleton : data.skeletonDataAsset;
            if (skeletonAnimation != null && skelToUse != null)
            {
                skeletonAnimation.skeletonDataAsset = skelToUse;
                skeletonAnimation.pmaVertexColors = false;
                skeletonAnimation.Initialize(true);
                _currentAnim = null;

                _petMr = skeletonAnimation.GetComponent<MeshRenderer>();
                if (_petMr != null && !string.IsNullOrEmpty(sortingLayerName))
                    _petMr.sortingLayerName = sortingLayerName;

                if (skeletonAnimation.state != null) skeletonAnimation.state.ClearTracks();
                if (skeletonAnimation.skeleton != null) skeletonAnimation.skeleton.SetToSetupPose();

                PlayAnim("Idle_Down", true);
            }

            SyncHeroRidingAnim();
        }

        private void HidePetVisual()
        {
            currentPetData = null;
            _activeVisualId = 0;
            _isRidingMode = false;
            _isFlyMode = false;
            _isMoving = false;
            _isPlayingSkillAnim = false;

            if (_jumpRoutine != null)
            {
                StopCoroutine(_jumpRoutine);
                _jumpRoutine = null;
            }
            if (skeletonAnimation != null)
                skeletonAnimation.transform.localPosition = _baseVisualPos;
            if (_petMr == null && skeletonAnimation != null)
                _petMr = skeletonAnimation.GetComponent<MeshRenderer>();
            if (_petMr != null)
                _petMr.enabled = false;
            if (_ySort == null)
                _ySort = GetComponent<YSortRenderer>();
            if (_ySort != null)
                _ySort.enabled = false;
            SyncHeroRidingAnim();
        }

        private void SyncHeroRidingAnim()
        {
            if (target == null) return;
            var heroSpine = target.GetComponent<SpineCharacterController>();
            if (heroSpine != null)
                heroSpine.SetRidingPet(_isRidingMode);
        }

        public void TriggerDelayedJump(Vector3 targetGroundPos, float jumpDuration, float arcHeight)
        {
            if (_jumpRoutine != null)
                StopCoroutine(_jumpRoutine);
            _jumpRoutine = StartCoroutine(DelayedJumpRoutine(targetGroundPos, jumpDuration, arcHeight));
        }

        private IEnumerator DelayedJumpRoutine(Vector3 targetGroundPos, float jumpDuration, float arcHeight)
        {
            yield return new WaitForSeconds(0.16f);
            Vector3 startPos = transform.position;
            Vector3 endPos = targetGroundPos + new Vector3(-0.55f, -0.1f, 0f);
            float elapsed = 0f;
            while (elapsed < jumpDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / jumpDuration);
                transform.position = Vector3.Lerp(startPos, endPos, t);
                if (skeletonAnimation != null)
                {
                    float yArc = Mathf.Sin(t * Mathf.PI) * arcHeight;
                    skeletonAnimation.transform.localPosition = _baseVisualPos + new Vector3(0f, yArc, 0f);
                }
                yield return null;
            }
            if (skeletonAnimation != null)
                skeletonAnimation.transform.localPosition = _baseVisualPos;
            _jumpRoutine = null;
        }

        public void PlayPetSkillAnim()
        {
            if (skeletonAnimation == null || skeletonAnimation.skeleton == null) return;
            string skillAnim;
            switch (_facing)
            {
                case SpineFacingDir.Up: skillAnim = "Skill_Top"; break;
                case SpineFacingDir.Right:
                case SpineFacingDir.Left: skillAnim = "Skill_Right"; break;
                default: skillAnim = "Skill_Down"; break;
            }

            var anim = skeletonAnimation.skeleton.Data.FindAnimation(skillAnim);
            if (anim != null)
            {
                StartCoroutine(PlaySkillAnimRoutine(anim));
            }
        }

        private IEnumerator PlaySkillAnimRoutine(Spine.Animation anim)
        {
            _isPlayingSkillAnim = true;
            var mr = skeletonAnimation.GetComponent<MeshRenderer>();
            string prevLayer = mr != null ? mr.sortingLayerName : sortingLayerName;
            if (mr != null) mr.sortingLayerName = "VFX";

            _currentAnim = anim.Name;
            skeletonAnimation.state.SetAnimation(0, anim, false);
            yield return new WaitForSeconds(Mathf.Clamp(anim.Duration, 0.35f, 1.5f));

            if (mr != null) mr.sortingLayerName = prevLayer;
            _isPlayingSkillAnim = false;
            _currentAnim = null;
        }

        private void Update()
        {
            if (target == null) return;

            if (_isRidingMode)
            {
                // Mounted directly under hero feet; hero always renders on top (heroOrder - 2)
                transform.position = target.position + new Vector3(0f, -0.10f, 0f);
                var heroSpine = target.GetComponent<SpineCharacterController>();
                if (heroSpine != null) _facing = heroSpine.Facing;

                if (_petMr == null && skeletonAnimation != null)
                    _petMr = skeletonAnimation.GetComponent<MeshRenderer>();
                if (_petMr != null)
                {
                    var heroMr = heroSpine != null && heroSpine.skeletonAnimation != null
                        ? heroSpine.skeletonAnimation.GetComponent<MeshRenderer>()
                        : target.GetComponentInChildren<MeshRenderer>();
                    if (heroMr != null)
                    {
                        _petMr.sortingLayerName = heroMr.sortingLayerName;
                        _petMr.sortingOrder = heroMr.sortingOrder - 2;
                    }
                }

                var rb = target.GetComponent<Rigidbody2D>();
                Vector2 vel = rb != null ? rb.linearVelocity : Vector2.zero;
                UpdateAnimation(vel);
                return;
            }

            Vector3 diff = target.position - transform.position;
            diff.z = 0f;
            float dist = diff.magnitude;

            if (dist > teleportDistance)
            {
                transform.position = target.position + new Vector3(-0.7f, -0.15f, 0f);
                _isMoving = false;
                UpdateAnimation(Vector2.zero);
                return;
            }

            if (!_isMoving && dist > followDistance)
                _isMoving = true;
            else if (_isMoving && dist <= stopDistance)
                _isMoving = false;

            if (_isMoving && dist > 0.001f)
            {
                Vector3 dir = diff / dist;
                float step = Mathf.Min(moveSpeed * Time.deltaTime, Mathf.Max(0f, dist - stopDistance * 0.8f));
                transform.position += dir * step;
                UpdateAnimation(new Vector2(dir.x, dir.y));
            }
            else
            {
                UpdateAnimation(Vector2.zero);
            }

            if (skeletonAnimation != null)
            {
                if (_isFlyMode)
                {
                    float bobY = Mathf.Sin(Time.time * 4f) * 0.08f;
                    skeletonAnimation.transform.localPosition = _baseVisualPos + new Vector3(0f, 0.18f + bobY, 0f);
                }
                else
                {
                    skeletonAnimation.transform.localPosition = _baseVisualPos;
                }
            }
        }

        private void UpdateAnimation(Vector2 moveDir)
        {
            if (_isPlayingSkillAnim || skeletonAnimation == null || !skeletonAnimation.valid) return;

            bool moving = moveDir.sqrMagnitude > 0.01f;
            if (moving)
            {
                if (Mathf.Abs(moveDir.x) >= Mathf.Abs(moveDir.y))
                    _facing = moveDir.x >= 0f ? SpineFacingDir.Right : SpineFacingDir.Left;
                else
                    _facing = moveDir.y >= 0f ? SpineFacingDir.Up : SpineFacingDir.Down;
            }

            if (skeletonAnimation.skeleton != null)
                skeletonAnimation.skeleton.FlipX = (_facing == SpineFacingDir.Left);

            string animName;
            switch (_facing)
            {
                case SpineFacingDir.Up:
                    animName = moving ? "Run_Top" : "Idle_Top";
                    break;
                case SpineFacingDir.Right:
                case SpineFacingDir.Left:
                    animName = moving ? "Run_Right" : "Idle_Right";
                    break;
                case SpineFacingDir.Down:
                default:
                    animName = moving ? "Run_Down" : "Idle_Down";
                    break;
            }

            PlayAnim(animName, true);
        }

        public string CurrentAnimationName => _currentAnim;

        private void PlayAnim(string animName, bool loop)
        {
            if (skeletonAnimation == null || skeletonAnimation.state == null || skeletonAnimation.skeleton == null)
                return;

            var data = skeletonAnimation.skeleton.Data;
            Spine.Animation anim = data.FindAnimation(animName + "_Pet")
                ?? data.FindAnimation(animName)
                ?? data.FindAnimation("Idle_Down_Pet")
                ?? data.FindAnimation("Idle_Down")
                ?? data.FindAnimation("Idle");
            if (anim == null && data.Animations.Count > 0)
                anim = data.Animations.Items[0];
            if (anim == null) return;

            if (_currentAnim == anim.Name) return;
            _currentAnim = anim.Name;
            skeletonAnimation.state.SetAnimation(0, anim, loop);
        }
    }
}
