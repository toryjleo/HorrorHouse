using UnityEngine;

namespace AdventurePuzzleKit.FlashlightSystem
{
    // Makes the flashlight follow the main camera's position and rotation with smoothing
    public class FlashlightMovement : MonoBehaviour
    {
        private Vector3 v3Offset; // Initial position offset from camera
        private Transform followTransform; // Camera to follow
        private Transform myTransform; // Cached flashlight transform
        private float initialScaleY = 1f; // Player's vertical scale when offset was captured

        [SerializeField] private float _speed = 3.0f; // Rotation follow speed

        // Public property to get/set follow speed
        public float speed
        {
            get { return _speed; }
            set { _speed = value; }
        }

        void Awake()
        {
            myTransform = transform;
            followTransform = Camera.main.transform;
            v3Offset = myTransform.position - followTransform.position; // Calculate initial offset
            initialScaleY = Mathf.Max(0.01f, GetPlayerScaleY());
        }

        private float GetPlayerScaleY()
        {
            return followTransform.parent != null ? followTransform.parent.lossyScale.y : 1f;
        }

        void Update()
        {
            // Maintain offset position relative to camera
            // Shrink the vertical offset with the player's crouch squash so the flashlight doesn't sink into the ground
            Vector3 offset = v3Offset;
            offset.y *= GetPlayerScaleY() / initialScaleY;
            transform.position = followTransform.position + offset;

            // Smoothly rotate to match camera
            transform.rotation = Quaternion.Slerp(myTransform.rotation, followTransform.rotation, speed * Time.deltaTime);
        }
    }
}
