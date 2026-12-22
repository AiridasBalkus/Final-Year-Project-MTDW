using UnityEngine;
using UnityEngine.AI;

// Slides up to open; while shut its obstacle blocks the doorway, which is left out of the NavMesh bake.
[RequireComponent(typeof(NavMeshObstacle))]
public class BossDoor : Interactable
{
    public float openHeight = 4f; // metres
    public float openTime = 1.5f; // seconds, also for closing

    public override string Prompt => "Open";
    public override bool CanInteract => !IsOpen;

    public bool IsOpen { get; private set; }

    Vector3 closedPosition;
    float openAmount; // 0 shut, 1 open
    NavMeshObstacle obstacle;

    void Awake()
    {
        closedPosition = transform.position;
        obstacle = GetComponent<NavMeshObstacle>();
        obstacle.carving = true;
        obstacle.enabled = true;
    }

    public override void Interact()
    {
        Open();
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        obstacle.enabled = false;
        Debug.Log("[Level] boss door opened");
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        obstacle.enabled = true;
        Debug.Log("[Level] boss door closed");
    }

    void Update()
    {
        openAmount = Mathf.MoveTowards(openAmount, IsOpen ? 1f : 0f, Time.deltaTime / openTime);
        transform.position = closedPosition + Vector3.up * openHeight * Mathf.SmoothStep(0f, 1f, openAmount);
    }
}
