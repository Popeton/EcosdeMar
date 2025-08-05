using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference pauseAction;

    [Header("UI References")]
    [SerializeField] private Transform head;
    [SerializeField] private float spawnDistance = 4f;
    [SerializeField] private GameObject menuUI;

    private bool isMenuActive = false;

    private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed += OnPausePerformed;
            pauseAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed -= OnPausePerformed;
            pauseAction.action.Disable();
        }
    }

    private void Start()
    {
        SetMenuVisibility(false); // Oculta el menú al iniciar
    }

    private void LateUpdate()
    {
        if (isMenuActive)
        {
            UiFollowPlayer.FollowCamera(menuUI, head, spawnDistance);
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        ToggleMenu();
    }

    private void ToggleMenu()
    {
        SetMenuVisibility(!isMenuActive);
    }

    private void SetMenuVisibility(bool visible)
    {
        isMenuActive = visible;
        menuUI.SetActive(visible);
        Time.timeScale = visible ? 0f : 1f;

        if (visible)
            AudioManager.instance.PauseAllAudio();
        else
            AudioManager.instance.ResumeAllAudio();
    }

    // Botón de seguir jugando
    public void KeepPlaying()
    {
        SetMenuVisibility(false);
    }

    // Botón de ir al menú principal
    public void MenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    // Botón de reiniciar escena
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Botón de salir del juego
    public void ExitGame()
    {
        Application.Quit();
    }
}

