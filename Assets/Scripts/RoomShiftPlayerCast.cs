using System.Collections;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using static UnityEngine.UI.Image;

public class RoomShiftCast : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private SnapOrbit snapMarker;
    [SerializeField] private CapsuleCollider2D capsule;
    [SerializeField] private RoomManager roomManager;

    private RaycastHit2D[] hits = new RaycastHit2D[8];
    private ContactFilter2D filter;
    [SerializeField] private LayerMask obstacles;
    private float castDist = 32f;
    private float maxTravel = 40f;
    public bool playerLocked = false;
    private float t = 0f;

    private Vector3 startPoint;
    private Vector3 endPoint;
    private float speed = 1f;
    private float skinMult = -0.1f;

    void Start()
    {
        filter = new ContactFilter2D();
        filter.SetLayerMask(obstacles);
        filter.useTriggers = false;
        player.SnapStart += OnSnapStart;
    }

    void OnSnapStart()
    {
        StartCoroutine(PlayerCast());
    }

    IEnumerator PlayerCast()
    {
        LockControls(true);
        RoomShift targetRoom = roomManager.roomGrid[Mathf.RoundToInt(roomManager.playerPos.x / roomManager.roomSize), Mathf.RoundToInt(roomManager.playerPos.y / roomManager.roomSize)];
        transform.SetParent(targetRoom.transform);
        int count = capsule.Cast(-snapMarker.wallSide, filter, hits, castDist);
        if (hits[0].distance == 0)
        {
            hits[0].distance = maxTravel;
        }

        startPoint = transform.localPosition;
        endPoint = transform.localPosition + new Vector3((-snapMarker.wallSide.x * hits[0].distance) + (snapMarker.wallSide.x * skinMult), (-snapMarker.wallSide.y * hits[0].distance) + (snapMarker.wallSide.y * skinMult), transform.localPosition.z);

        while (t < 1)
        {
            Debug.DrawRay(transform.position, (endPoint - transform.localPosition), Color.red, 1f);
            Debug.Log(startPoint + " " + endPoint);
            transform.localPosition = Vector3.Lerp(startPoint, endPoint, t);
            t += speed * Time.deltaTime;
            t = Mathf.Min(t, 1f);
            yield return null;
            LockControls(false);
        }
        transform.parent = null;
        t = 0f;
    }

    public void LockControls(bool locked)
    {
        playerLocked = locked;

        if (playerLocked)
        {
            player.rb.linearVelocity = Vector2.zero;
        }

        else
        {
            player.rb.linearVelocity = Vector2.down;
        }
    }
}
