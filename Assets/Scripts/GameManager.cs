using Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Sprite buttonSprite;
    public CinemachineVirtualCamera virtualCamera;
    public PlayerController currentPlayer;
    public PlayerController[] controllers;
    public Button[] switchButtons;
    public PlayerType[] playerTypes;
    public AIController[] aIControllers;
    public static int finishedPlayers;
    public bool isSwitching;

    private void Awake()
    {
        instance = this;
        currentPlayer = controllers[0];
        currentPlayer.enabled = false;
    }
    private void Start()
    {
        finishedPlayers = 0;
        Application.targetFrameRate = 120;
        InitializeButtons();
    }
    private void InitializeButtons()
    {
        for (int i = 0; i < switchButtons.Length; i++)
        {
            int index = i;
            switchButtons[index].onClick.AddListener(() => SwitchPlayerType(playerTypes[index]));
        }
    }
    private void SwitchPlayerType(PlayerType type)
    {
        if (currentPlayer.type == type || isSwitching)
            return;
        isSwitching = true;
        StartCoroutine(nameof(DeactivateCurrentPlayer),type);
    }
    public void ChangeButtonBG()
    {
        foreach(Button button in switchButtons)
        {
            button.image.sprite = buttonSprite;
            button.transform.localScale = new Vector3(2f, 2f, 2f);
        }
    }
    private IEnumerator DeactivateCurrentPlayer(PlayerType type)
    {
        currentPlayer.PlayDestroyAnimation();
        yield return new WaitForSeconds(0.40f);
        currentPlayer.gameObject.SetActive(false);
        ActivateNewPlayer(type);
    }
    private void ActivateNewPlayer(PlayerType type)
    {
        foreach (var controller in controllers)
        {
            bool isSameType = controller.type == type;
            bool isActive = controller.gameObject.activeInHierarchy;

            if (isSameType && !isActive)
            {
                ActivateController(controller);
            }
        }
    }
    private void ActivateController(PlayerController controller)
    {

        Vector3 castDirection = controller.gameObject.transform.forward; // Use the forward direction or any desired direction
        float castDistance = 3f; // Distance for the cast

        if (Physics.BoxCast(controller.gameObject.transform.position, controller.gameObject.transform.localScale / 2, castDirection, out RaycastHit hit, controller.gameObject.transform.rotation, castDistance))
        {
            if (hit.collider)
            {
                currentPlayer.canMove = false;
                controller.gameObject.transform.position = currentPlayer.transform.position + new Vector3(0f, 0.5f, -0.5f);
            }
        }
        else
        {
            //Debug.Log("Else working");
            controller.gameObject.transform.position = currentPlayer.transform.position;
        }

        currentPlayer = controller;
        isSwitching = false;
        ActionManager.PlayerChanged?.Invoke();
        controller.gameObject.transform.rotation = Quaternion.identity;
        SetLookAtAndFollow(controller);
        controller.gameObject.SetActive(true);
       // Instantiate(FXManager.Instance.changeFX, controller.transform);
        controller.PlayRebornAnimation();
        //StartCoroutine(nameof(CanMove), controller);
    }
    private IEnumerator CanMove(PlayerController controller)
    {
        yield return new WaitForSeconds(0.40f);
        currentPlayer.canMove = true;
    }
    private void SetLookAtAndFollow(PlayerController controller)
    {
        virtualCamera.Follow = controller.gameObject.transform;
        virtualCamera.LookAt = controller.gameObject.transform;
    }
    private void OnEnable()
    {
        ActionManager.LevelComplete += GameCompleted;
    }

    private void OnDisable()
    {
        ActionManager.LevelComplete -= GameCompleted;
    }

    private void GameCompleted()
    {
        StopCamFollow();
    }

    private void StopCamFollow()
    {
        virtualCamera.Follow = null;
        virtualCamera.LookAt = null;
        PlayParticleEffec();
        PlayWinSound();
    }
    private void PlayWinSound()
    {
        SoundManager.instance.PlaySound(SoundManager.Sounds.WinSound);
    }
    private void PlayParticleEffec()
    {
        FXManager.Instance.PlayWinParticleEffect();
    }
    public void EnablePlayerControllers()
    {
        EnableAIcontrollers();
        controllers[0].enabled = true;
        ActionManager.StartGame?.Invoke();
    }
    private void EnableAIcontrollers()
    {
        foreach(var controller in aIControllers)
        {
            controller.enabled = true;
        }
    }
}