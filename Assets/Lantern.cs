using UnityEngine;
using Unity.FPS.Game;

public class DoorLight : MonoBehaviour
{
    public Transform Door;
    public GameObject GreenLight;
    public GameObject RedLightPrefab;

    public Vector3 OpenOffset = new Vector3(0, -6, 0);
    public float OpenSpeed = 5f;

    private Health health;
    private Vector3 doorTarget;
    private bool activated = false;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (health != null)
            health.OnDie += Activate;
    }

    private void Start()
    {
        if (Door != null)
            doorTarget = Door.localPosition;
    }

    private void Activate()
    {
        if (activated)
            return;

        activated = true;

        // Destroy green light
        if (GreenLight != null)
            Destroy(GreenLight);

        // Spawn red light
        if (RedLightPrefab != null && Door != null)
        {
            GameObject redLight = Instantiate(
                RedLightPrefab,
                GreenLight.transform.position,
                GreenLight.transform.rotation
            );

            redLight.transform.SetParent(Door, true);
        }

        // Move the door down
        if (Door != null)
            doorTarget += OpenOffset;
    }

    private void Update()
    {
        if (activated && Door != null)
        {
            Door.localPosition = Vector3.Lerp(
                Door.localPosition,
                doorTarget,
                OpenSpeed * Time.deltaTime
            );
        }
    }

    private void OnDestroy()
    {
        if (health != null)
            health.OnDie -= Activate;
    }
}