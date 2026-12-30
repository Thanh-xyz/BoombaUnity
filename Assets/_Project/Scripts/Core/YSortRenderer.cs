using UnityEngine;
using UnityEngine.Rendering;

namespace BoomBa.Core
{
    public class YSortRenderer : MonoBehaviour
    {
        public SortingGroup targetSortingGroup;
        public SpriteRenderer targetRenderer;
        public Renderer genericRenderer;
        public Transform referenceTransform;
        public int orderOffset = 0;
        public bool useOverrideOrder = false;
        public int overrideOrder = 5000;

        private void Awake()
        {
            if (targetSortingGroup == null)
                targetSortingGroup = GetComponent<SortingGroup>();
            if (targetSortingGroup == null && targetRenderer == null)
                targetRenderer = GetComponent<SpriteRenderer>();
            if (targetSortingGroup == null && targetRenderer == null && genericRenderer == null)
                genericRenderer = GetComponentInChildren<Renderer>();
            if (referenceTransform == null)
                referenceTransform = transform;
        }

        private void LateUpdate()
        {
            int computedOrder;
            if (useOverrideOrder)
            {
                computedOrder = overrideOrder;
            }
            else
            {
                float y = referenceTransform != null ? referenceTransform.position.y : transform.position.y;
                computedOrder = Mathf.RoundToInt(-y * 100f) + orderOffset;
            }

            if (targetSortingGroup != null)
            {
                targetSortingGroup.sortingOrder = computedOrder;
            }
            else if (targetRenderer != null)
            {
                targetRenderer.sortingOrder = computedOrder;
            }
            else if (genericRenderer != null)
            {
                genericRenderer.sortingOrder = computedOrder;
            }
        }
    }
}
