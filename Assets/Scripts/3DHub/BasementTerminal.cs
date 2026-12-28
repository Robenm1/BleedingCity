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
    Scene menu;
    bool downstairs, seated, prompt;

    CassetteLibrary library;
    CharacterSelectUIManager deck;
    bool ready;

    Material crt;
    GameObject idle;
    void InstallGlass(Canvas canvas)
    {
        RectTransform Layer(string label,Transform parent)
        {
            var rect=new GameObject(label,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.gameObject.layer=canvas.gameObject.layer;
            rect.SetParent(parent,false);
            rect.anchorMin=Vector2.zero;
            rect.anchorMax=Vector2.one;
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            return rect;
        }
        var boot=Layer("Terminal standby",canvas.transform);
        idle=boot.gameObject;
        var bg=idle.AddComponent<UnityEngine.UI.Image>();
        bg.raycastTarget=false;
        bg.color=new Color(.025f,.14f,.125f);
        var text=Layer("Insert tape",boot).gameObject.AddComponent<UnityEngine.UI.Text>();
        text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.raycastTarget=false;
        text.alignment=TextAnchor.MiddleCenter;
        text.fontStyle=FontStyle.Bold;
        text.fontSize=94;
        text.color=new Color(.47f,1,.75f);
        text.text="WARD   07\n<size=54>SELECT A CASSETTE   _</size>";
        var glass=Layer("CRT glass",canvas.transform).gameObject.AddComponent<UnityEngine.UI.RawImage>();
        glass.raycastTarget=false;
        crt=new Material(Resources.Load<Shader>("Ward07CRT"));
        glass.material=crt;
    }

    void ApplyCassette(CharacterData choice)
    {
        ready=false;
        if(!deck)return;
        foreach(var button in deck.characterButtons)
            if(button)button.gameObject.SetActive(false);
        if(choice){
            deck.ApplyHubCharacter(choice);
            deck.flowRef.OnSelectCharacter(choice);
            ready=deck.currentSelection==choice;
        }
        standby.SetActive(false);
        idle.SetActive(!ready);
        display.enabled=true;
    }

    public void BeginPreview(Camera detective)
    {
        eyes = detective;
        library=FindFirstObjectByType<CassetteLibrary>();
        library.Changed+=ApplyCassette;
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
            foreach(var button in root.GetComponentsInChildren<UnityEngine.UI.Button>(true))
                if(button.name=="BackButton")back=button;
            if(!deck)deck=root.GetComponentInChildren<CharacterSelectUIManager>(true);
            if (root.TryGetComponent<Camera>(out var cam)) feed = cam;
            if (root.TryGetComponent<EventSystem>(out var es)) selectionInput = es;
            var cursor = root.GetComponentInChildren<FlashlightCursor>(true);
            if (cursor) overlay = cursor;
        }
        if(back)back.onClick.AddListener(Back);
        if (selectionInput) selectionInput.enabled = false;
        if (overlay) overlay.gameObject.SetActive(false);
        selectionAudio = feed.GetComponent<AudioListener>();
        if (selectionAudio) selectionAudio.enabled = false;
        eyes.GetComponent<AudioListener>().enabled = true;
        // Isolate the screen-space camera canvas from the physical hub.
        feed.transform.position += Vector3.right * 2000;
        feed.cullingMask = 1 << LayerMask.NameToLayer("UI");
        picture = new RenderTexture(640,360,24) { name="B1 selection feed", filterMode=FilterMode.Bilinear };
        feed.targetTexture = picture;
        screen = display.material;
        screen.SetTexture("_BaseMap",picture);
        screen.SetColor("_BaseColor",new Color(1.38f,1.54f,1.39f,1f));
        InstallGlass(back.GetComponentInParent<Canvas>().rootCanvas);
        ApplyCassette(library.Choice);
    }

    public void Arrive()
    {
        downstairs = true;
        deskGlow.enabled = true;
    }

    void Update()
    {
        if(fullscreen && Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Back();
        if (!downstairs || seated || !feed) return;
        Vector3 delta = display.transform.position - eyes.transform.position;
        prompt = Cursor.lockState == CursorLockMode.Locked && delta.sqrMagnitude < 3.24f &&
                 Vector3.Dot(eyes.transform.forward,delta.normalized) > .73f &&
                 Vector3.Dot(display.transform.forward,delta)>0;
        if (ready && prompt && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            StartCoroutine(Sit());
    }

    void OnGUI()
    {
        if(!prompt)return;
        if(ready) WardLift.Keycap(eyes,display.transform.position);
        else GUI.Box(new Rect(Screen.width*.5f-170,Screen.height*.7f,340,36),
            "Select a character at the cassette shelf first");
    }

    bool fullscreen;
    UnityEngine.UI.Button back;
    readonly System.Collections.Generic.List<Behaviour> paused = new();

    void PauseHubDisplay()
    {
        foreach(var root in gameObject.scene.GetRootGameObjects())
        {
            foreach(var cam in root.GetComponentsInChildren<Camera>())
                if(cam.enabled) paused.Add(cam);
            foreach(var canvas in root.GetComponentsInChildren<Canvas>())
                if(canvas.enabled && canvas.renderMode==RenderMode.ScreenSpaceOverlay) paused.Add(canvas);
        }
        foreach(var component in paused) component.enabled=false;
    }

    void Back()
    {
        if(!fullscreen)return;
        fullscreen=false;
        if(selectionInput){
            selectionInput.SetSelectedGameObject(null);
            selectionInput.enabled=false;
        }
        if(overlay)overlay.gameObject.SetActive(false);
        if(selectionAudio)selectionAudio.enabled=false;
        eyes.GetComponent<AudioListener>().enabled=true;
        Cursor.lockState=CursorLockMode.Locked;
        Cursor.visible=false;
        SceneManager.SetActiveScene(gameObject.scene);
        feed.targetTexture=picture;
        feed.ResetAspect();
        foreach(var component in paused) if(component) component.enabled=true;
        paused.Clear();
    }

    IEnumerator Sit()
    {
        if(seated)yield break;
        seated=true;
        prompt=false;
        var detective=eyes.GetComponentInParent<DetectiveFirstPersonController>();
        var capsule=detective.GetComponent<CharacterController>();
        detective.enabled=false;
        capsule.enabled=false;
        Cursor.lockState=CursorLockMode.Locked;
        Cursor.visible=false;
        var body=detective.transform;
        var head=eyes.transform;
        var standing=body.position;
        var yaw=body.rotation;
        var from=head.position;
        var look=head.rotation;
        var focus=display.transform.position;
        var seatedEye=seat.position+Vector3.up*1.14f;
        var close=focus-display.transform.forward*.38f;
        float near=eyes.nearClipPlane;
        eyes.nearClipPlane=.03f;
        float fov=eyes.fieldOfView;
        float endFov=2*Mathf.Atan(display.transform.lossyScale.y/.76f)*Mathf.Rad2Deg;

        // Sample the same path in both directions, including both endpoints.
        void Pose(float t)
        {
            float sit=Mathf.SmoothStep(0,1,t/.6f);
            float zoom=Mathf.SmoothStep(0,1,(t-.6f)/.4f);
            Vector3 eye=Vector3.Lerp(Vector3.Lerp(from,seatedEye,sit),close,zoom);
            body.SetPositionAndRotation(Vector3.Lerp(standing,seat.position,sit),
                Quaternion.Slerp(yaw,seat.rotation,sit));
            head.SetPositionAndRotation(eye,Quaternion.Slerp(look,Quaternion.LookRotation(focus-eye),sit));
            eyes.fieldOfView=Mathf.Lerp(fov,endFov,zoom);
        }
        const float duration=1.95f;
        for(float t=0;t<1;t+=Time.unscaledDeltaTime/duration){
            Pose(t);
            yield return null;
        }
        Pose(1);
        PauseHubDisplay();
        SceneManager.SetActiveScene(menu);
        feed.targetTexture=null;
        feed.ResetAspect();
        if(overlay)overlay.gameObject.SetActive(true);
        if(selectionInput)selectionInput.enabled=true;
        eyes.GetComponent<AudioListener>().enabled=false;
        if(selectionAudio)selectionAudio.enabled=true;
        Cursor.lockState=CursorLockMode.None;
        Cursor.visible=true;
        fullscreen=true;
        while(fullscreen)yield return null;

        for(float t=1;t>0;t-=Time.unscaledDeltaTime/duration){
            Pose(t);
            yield return null;
        }
        Pose(0);
        eyes.nearClipPlane=near;
        capsule.enabled=true;
        detective.enabled=true;
        seated=false;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= Connect;
        if(back)back.onClick.RemoveListener(Back);
        if(library)library.Changed-=ApplyCassette;
        if (picture) { picture.Release(); Destroy(picture); }
        if (screen) Destroy(screen);
        if(crt)Destroy(crt);
    }
}
