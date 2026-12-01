using System.Net;
using System.Text.RegularExpressions;
using UnityEditor.EditorTools;
using UnityEngine;
using System.Collections;

public class RoomShiftObjectCast : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private SnapOrbit snapMarker;
    [SerializeField] private BoxCollider2D capsule;
    [SerializeField] private RoomManager roomManager;
    [SerializeField] private RoomShift thisRoom;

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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        filter = new ContactFilter2D();
        filter.SetLayerMask(obstacles);
        filter.useTriggers = false;
        player.SnapStart += OnSnapStart;
    }

    void OnSnapStart()
    {
        StartCoroutine(ObjectCast());
    }

    IEnumerator ObjectCast()
    {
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
        }
        transform.parent = null;
        t = 0f;
    }
}
