using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameSceneManager : SingletonMono<GameSceneManager>
{
    private AsyncOperation asyncOperation;
    private Animator animator;
    private UnityEvent OnDisplayPanelOver;
    [HideInInspector] public UnityEvent OnHidePanelOver;
    public bool IsLoadingScene { get; private set; }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        animator = GetComponent<Animator>();
        IsLoadingScene = false;
        OnHidePanelOver = new UnityEvent();
        OnDisplayPanelOver = new UnityEvent();
        OnDisplayPanelOver.AddListener(OnLoadSceneAnimationOver);
    }
    public void LoadScene(string sceneName)
    {
        if (!IsLoadingScene)
        {
            asyncOperation = SceneManager.LoadSceneAsync(sceneName);
            asyncOperation.allowSceneActivation = false;
            animator.Play("DisplayPanel");
            IsLoadingScene = true;
            Time.timeScale = 0;
        }
    }
    public void OnMovement(InputAction.CallbackContext context)
    {
        Debug.Log(context.ReadValue<Vector2>());
    }
    private void OnLoadSceneAnimationOver()
    {
        StartCoroutine(CheckAsyncOperation());
    }
    IEnumerator CheckAsyncOperation()
    {
        asyncOperation.allowSceneActivation = true;
        while (asyncOperation.progress < 1.0f)
        {
            yield return null;
        }
        animator.Play("HidePanel");
    }
    public void DisplayPanelOver()
    {
        OnDisplayPanelOver?.Invoke();
    }
    public void HidePanelOver()
    {
        Time.timeScale = 1;
        IsLoadingScene = false;
        OnHidePanelOver?.Invoke();
        OnHidePanelOver.RemoveAllListeners();
    }
}