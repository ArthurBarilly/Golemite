using System.Collections;
using UnityEngine;
public class ActiveWall : MonoBehaviour
{
    private PlayerController owner;
    private float moveSpeed;
    private float lifetime;
    private float wallHeight;
    private Transform visualChild;
    private Vector3 visualTargetLocalPos;
    private Vector3 visualStartLocalPos;
    private bool isRising = true;
    private bool isDestroying = false;
    public void Initialize(PlayerController playerOwner, float height, float width, float riseSpeed, float duration)
    {
        owner = playerOwner;
        moveSpeed = riseSpeed;
        lifetime = duration;
        wallHeight = height;
        transform.localScale = new Vector3(width, transform.localScale.y, transform.localScale.z);
        if (transform.childCount > 0)
        {
            visualChild = transform.GetChild(0);
        }
        else
        {
            visualChild = transform;
        }
        visualTargetLocalPos = visualChild.localPosition;
        visualChild.localPosition -= Vector3.up * wallHeight;
        visualStartLocalPos = visualChild.localPosition;
        StartCoroutine(LifetimeRoutine());
    }
    private void Update()
    {
        if (isRising && visualChild != null)
        {
            visualChild.localPosition = Vector3.MoveTowards(visualChild.localPosition, visualTargetLocalPos, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(visualChild.localPosition, visualTargetLocalPos) < 0.01f)
            {
                isRising = false;
            }
        }
    }
    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);
        TriggerDestruction();
    }
    public void TriggerDestruction()
    {
        if (isDestroying) return;
        isDestroying = true;
        if (owner != null && owner.dernierMurInvoque == gameObject)
        {
            owner.dernierMurInvoque = null;
        }
        StopAllCoroutines();
        StartCoroutine(SinkAndDestroyRoutine());
    }
    private IEnumerator SinkAndDestroyRoutine()
    {
        isRising = false;
        while (visualChild != null && Vector3.Distance(visualChild.localPosition, visualStartLocalPos) > 0.05f)
        {
            visualChild.localPosition = Vector3.MoveTowards(visualChild.localPosition, visualStartLocalPos, moveSpeed * 1.5f * Time.deltaTime);
            yield return null;
        }
        Destroy(gameObject);
    }
}