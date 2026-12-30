using System;
using UnityEngine;

public class CraftingStationDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private LayerMask stationLayers;

    public CraftingStationType CurrentStationType { get; private set; } = CraftingStationType.None;

    public event Action<CraftingStationType> OnStationChanged;

    private void Update()
    {
        UpdateNearbyStation();
    }

    private void UpdateNearbyStation()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, stationLayers);

        CraftingStation closestStation = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            CraftingStation station = hit.GetComponentInParent<CraftingStation>();

            if (station == null) continue;

            float distance = Vector2.Distance(transform.position, station.transform.position);

            if (distance >= closestDistance) continue;

            closestDistance = distance;
            closestStation = station;
        }

        CraftingStationType newStationType = closestStation != null
            ? closestStation.StationType
            : CraftingStationType.None;

        if (newStationType == CurrentStationType) return;

        CurrentStationType = newStationType;
        OnStationChanged?.Invoke(CurrentStationType);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}