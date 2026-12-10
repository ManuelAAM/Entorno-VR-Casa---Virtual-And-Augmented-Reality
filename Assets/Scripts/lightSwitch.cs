using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class lightSwitch : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] List<GameObject> light = new List<GameObject>();
    [SerializeField] InputAction lightSwitchAction;
    [SerializeField] Canvas interCanvas;
    [SerializeField] bool startOn = true;

    [Header("AudiosFX")]
    [SerializeField] AudioSource switchAudio;
    [SerializeField] AudioClip fxAudioClip;

    private bool playerInRange = false;
    private bool lightsOn;

    private void Start()
    {
        lightsOn = startOn;
        ApplyLightState();

        if (interCanvas != null)
            interCanvas.gameObject.SetActive(false);

        if (switchAudio == null)
            switchAudio = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (lightSwitchAction == null || lightSwitchAction.bindings.Count == 0)
        {
            lightSwitchAction = new InputAction("ToggleLight", InputActionType.Button, "<Keyboard>/e");
        }
        lightSwitchAction.Enable();
    }

    private void OnDisable()
    {
        if (lightSwitchAction != null)
            lightSwitchAction.Disable();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (interCanvas != null)
                interCanvas.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interCanvas != null)
                interCanvas.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInRange && lightSwitchAction != null && lightSwitchAction.WasPressedThisFrame())
        {
            lightsOn = !lightsOn;
            ApplyLightState();

            if (fxAudioClip != null && switchAudio != null)
            {
                switchAudio.PlayOneShot(fxAudioClip);
            }
        }
    }

    private void ApplyLightState()
    {
        foreach (GameObject l in light)
        {
            if (l != null)
                l.SetActive(lightsOn);
        }
    }
}
