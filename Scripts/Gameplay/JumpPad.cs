using UnityEngine;
using Unity.FPS.Gameplay;

public class JumpPad : MonoBehaviour
{
    public float JumpForce = 20f;
    public AudioSource LaunchAudioSource;

    private void OnTriggerEnter(Collider other)
    {
        PlayerCharacterController player = other.GetComponent<PlayerCharacterController>();

        if (player != null)
        {
            Vector3 newVelocity = player.CharacterVelocity;
            newVelocity.y = JumpForce;
            player.CharacterVelocity = newVelocity;
            
            if (LaunchAudioSource != null)
            {
                LaunchAudioSource.Play();
            }
        }

    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
