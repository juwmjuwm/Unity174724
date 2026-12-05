using UnityEngine;

public class LevitatingRotatingCube : MonoBehaviour
{
    [Min(0f)] public float levitationHeight = 0.25f;
    [Min(0f)] public float levitationFrequency = 1f;
    public float rotationSpeed = 45f;

    [Header("Audio")]
    [SerializeField] private AudioClip collectSound;
    [Range(0f, 1f)] [SerializeField] private float collectSoundVolume = 1f;

    private Vector3 startingLocalPosition;
    private float elapsedTime;
    private bool collected;

    private void Awake()
    {
        startingLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        float offset = Mathf.Sin(elapsedTime * levitationFrequency * Mathf.PI * 2f) * levitationHeight;
        transform.localPosition = startingLocalPosition + Vector3.up * offset;
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;
        PlayCollectSound();

        CorridorEncounter corridor = GetComponentInParent<CorridorEncounter>();
        if (corridor != null)
            corridor.MarkCollected(other.transform);

        Destroy(gameObject);
    }

    private void PlayCollectSound()
    {
        if (collectSound == null)
            return;

        GameObject audioObject = new GameObject("CollectCubeSound");
        audioObject.transform.position = transform.position;

        AudioSource audioSource = audioObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.clip = collectSound;
        audioSource.volume = Mathf.Clamp01(collectSoundVolume) * MainMenu.SoundVolume;
        audioSource.Play();

        Destroy(audioObject, collectSound.length + 0.1f);
    }
}
