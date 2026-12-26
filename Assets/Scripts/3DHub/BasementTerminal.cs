using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections;

public sealed class BasementTerminal : MonoBehaviour
{
    const string Selection = "CharacterSelectScene";
    public Transform downKey, seat;
    public Renderer display;
    public GameObject standby;
    public Light deskGlow;
    Camera eyes, feed;
    RenderTexture picture;
    Material screen;
    EventSystem selectionInput;
    FlashlightCursor overlay;
    AudioListener selectionAudio;
    Vector3 originalPosition;
    int originalMask;
    Scene menu;
    bool downstairs, seated, prompt;

    public void BeginPreview(Camera detective)
    {
        eyes = detective;
        // The hub has no interactive UI. Leave just one listener and input system active.
        var events = EventSystem.current;
        if (events) events.gameObject.SetActive(false);
        var listener = eyes.GetComponent<AudioListener>();
        if (listener) listener.enabled = false;
        SceneManager.sceneLoaded += Connect;
        SceneManager.LoadSceneAsync(Selection,LoadSceneMode.Additive);
    }

    void Connect(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != Selection) return;
        SceneManager.sceneLoaded -= Connect;
        menu = scene;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.TryGetComponent<Camera>(out var cam)) feed = cam;
            if (root.TryGetComponent<EventSystem>(out var es)) selectionInput = es;
            var cursor = root.GetComponentInChildren<FlashlightCursor>(true);
            if (cursor) overlay = cursor;
        }
        if (selectionInput) selectionInput.enabled = false;
        if (overlay) overlay.gameObject.SetActive(false);
        selectionAudio = feed.GetComponent<AudioListener>();
        if (selectionAudio) selectionAudio.enabled = false;
        eyes.GetComponent<AudioListener>().enabled = true;
        originalPosition = feed.transform.position;
        originalMask = feed.cullingMask;
        // Isolate the screen-space camera canvas from the physical hub.
        feed.transform.position += Vector3.right * 2000;
        feed.cullingMask = 1 << LayerMask.NameToLayer("UI");
        picture = new RenderTexture(640,360,24) { name="B1 selection feed", filterMode=FilterMode.Bilinear };
        feed.targetTexture = picture;
        screen = display.material;
        screen.SetTexture("_BaseMap",picture);
        standby.SetActive(false);
        display.enabled = true;
    }

    public void Arrive()
    {
        downstairs = true;
        deskGlow.enabled = true;
    }

    void Update()
    {
        if (!downstairs || seated || !feed) return;
        Vector3 delta = display.transform.position - eyes.transform.position;
        prompt = Cursor.lockState == CursorLockMode.Locked && delta.sqrMagnitude < 3.24f &&
                 Vector3.Dot(eyes.transform.forward,delta.normalized) > .73f &&
                 Vector3.Dot(display.transform.forward,delta)>0;
        if (prompt && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            StartCoroutine(Sit());
    }

    void OnGUI()
    {
        if (prompt) WardLift.Keycap(eyes,display.transform.position);
    }

    IEnumerator Sit()
    {
        seated = true;
        prompt = false;
        var detective = eyes.GetComponentInParent<DetectiveFirstPersonController>();
        detective.enabled = false;
        detective.GetComponent<CharacterController>().enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        var head = eyes.transform;
        var from = head.position;
        var look = head.rotation;
        Vector3 focus = display.transform.position;
        Vector3 seatedEye = seat.position + Vector3.up*1.14f;
        Vector3 close = focus - display.transform.forward*.38f;
        eyes.nearClipPlane = .03f;
        float fov = eyes.fieldOfView;
        float endFov = 2*Mathf.Atan(display.transform.lossyScale.y/.76f)*Mathf.Rad2Deg;
        for (float t=0;t<1;t+=Time.deltaTime/1.95f)
        {
            float sit = Mathf.SmoothStep(0,1,t/.6f);
            float zoom = Mathf.SmoothStep(0,1,(t-.6f)/.4f);
            Vector3 eye = Vector3.Lerp(Vector3.Lerp(from,seatedEye,sit),close,zoom);
            detective.transform.position = Vector3.Lerp(from-Vector3.up*1.6f,seat.position,sit);
            detective.transform.rotation = seat.rotation;
            head.SetPositionAndRotation(eye,Quaternion.Slerp(look,Quaternion.LookRotation(focus-eye),sit));
            eyes.fieldOfView = Mathf.Lerp(fov,endFov,zoom);
            yield return null;
        }
        SceneManager.SetActiveScene(menu);
        feed.targetTexture = null;
        feed.transform.position = originalPosition;
        feed.cullingMask = originalMask;
        if (overlay) overlay.gameObject.SetActive(true);
        if (selectionInput) selectionInput.enabled = true;
        eyes.GetComponent<AudioListener>().enabled = false;
        if (selectionAudio) selectionAudio.enabled = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        var hub = gameObject.scene;
        SceneManager.UnloadSceneAsync(hub);
        foreach (var root in hub.GetRootGameObjects()) root.SetActive(false);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= Connect;
        if (picture) { picture.Release(); Destroy(picture); }
        if (screen) Destroy(screen);
    }
}
