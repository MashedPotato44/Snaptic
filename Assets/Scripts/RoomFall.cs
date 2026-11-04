using UnityEngine;
using System.Collections;
using static UnityEngine.Rendering.DebugUI.Table;

public class RoomFall : MonoBehaviour
{
    [SerializeField] RoomManager roomManager;
    [SerializeField] RoomShift roomInfo;

    private Vector3 startingPoint;
    private Vector3 landingPoint;
    private float gravityRatio = 0f;
    private float timePassed = 0f;
    private float gravity = 10f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    /*
        // Update is called once per frame
        void Update()
        {
            if (roomInfo.roomFallFlag)
                if (roomInfo.roomFallStart)
                {
                    roomInfo.roomFallStart = false;
                    roomManager.roomGrid[roomInfo.currentRoomCol, roomInfo.currentRoomRow] = roomInfo;
                    roomManager.roomGrid[roomInfo.fallOldCol, roomInfo.fallOldRow] = null;
                }

            if (roomInfo.roomFallFlag)
            {
                roomInfo.roomFallFlag = false;

                Debug.Log("Room landing in " + roomInfo.currentRoomCol + " " + roomInfo.currentRoomRow + " by falling " + roomInfo.fallDist);
            }

        }
    */
    private void Update()
    {
        if (roomInfo.roomFallStart)
        {
            roomInfo.roomFallStart = false;
            roomManager.roomGrid[roomInfo.currentRoomCol, roomInfo.currentRoomRow] = roomInfo;
            roomManager.roomGrid[roomInfo.fallOldCol, roomInfo.fallOldRow] = null;
            startingPoint = transform.position;
            landingPoint = new Vector3(roomInfo.currentRoomCol * roomManager.roomSize, roomInfo.currentRoomRow * roomManager.roomSize, transform.position.z);
            StartCoroutine(FallRoom(landingPoint));
        }
    }

    IEnumerator FallRoom(Vector3 target)
    {
        while (gravityRatio < 1)
        {
            timePassed += Time.deltaTime;
            gravityRatio = GravityMove(timePassed);
            target = new Vector3(roomInfo.currentRoomCol * roomManager.roomSize, roomInfo.currentRoomRow * roomManager.roomSize, transform.position.z);
            transform.position = Vector3.Lerp(startingPoint, target, gravityRatio);
            yield return null;
        }


        roomInfo.roomFallFlag = false;
        transform.position = target;
        timePassed = 0f;
        startingPoint = landingPoint;
        roomInfo.currentRoomCol = Mathf.RoundToInt(transform.position.x / roomManager.roomSize);
        roomInfo.currentRoomRow = Mathf.RoundToInt(transform.position.y / roomManager.roomSize);
    }
    private float GravityMove(float x)
    {
        float y = gravity * x * x;
        return y;
    }
}
