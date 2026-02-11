using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine.UI;

/// <summary>
/// 체력바 UI만 씬에 추가하는 에디터 메뉴. 21프레임 애니메이션으로 체력 상태별 프레임 표시.
/// </summary>
public static class AddHealthBarUI
{
    private const int FrameCount = 21;
    private const string AnimFolder = "Assets/Animation";
    private const string ClipPath = "Assets/Animation/HealthBar.anim";
    private const string ControllerPath = "Assets/Animation/HealthBarController.controller";

    [MenuItem("Tools/타로 로그라이크/UI/1. 체력바 추가")]
    public static void Add()
    {
        var canvas = EditorCanvasHelper.GetOrCreateCanvas();
        var root = canvas.transform;

        var healthBar = EditorCanvasHelper.CreateUIPanel(root, "HealthBar", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(240, 32), new Vector2(160, -24));
        var sizeController = healthBar.gameObject.AddComponent<HealthBarSizeController>();
        var soSize = new SerializedObject(sizeController);
        soSize.FindProperty("size").vector2Value = new Vector2(240f, 32f);
        soSize.FindProperty("position").vector2Value = new Vector2(160f, -24f);
        soSize.ApplyModifiedPropertiesWithoutUndo();

        // 체력바0(100%) ~ 체력바20(0%) 21프레임: Assets/Sprite/UI/Healthbar/체력바0.png …
        const string healthBarSpriteFolder = "UI/Healthbar";
        var sprites = new Sprite[FrameCount];
        for (int i = 0; i < FrameCount; i++)
            sprites[i] = EditorCanvasHelper.LoadSprite("체력바" + i + ".png", healthBarSpriteFolder);

        Sprite firstSprite = sprites[0];
        if (firstSprite == null)
        {
            for (int i = 0; i < FrameCount; i++)
            {
                if (sprites[i] != null) { firstSprite = sprites[i]; break; }
            }
        }

        // 배경
        EditorCanvasHelper.CreateUIImage(healthBar, "Background", new Color(0.2f, 0.2f, 0.2f, 0.9f));

        // 체력 UI: Image + 21프레임 애니메이션 (Preserve Aspect로 비율 유지)
        var healthDisplay = EditorCanvasHelper.CreateUIImage(healthBar, "Health", firstSprite != null ? Color.white : new Color(0.25f, 0.85f, 0.3f), firstSprite);
        healthDisplay.type = Image.Type.Simple;
        healthDisplay.preserveAspect = true;

        if (!AssetDatabase.IsValidFolder("Assets/Animation"))
            AssetDatabase.CreateFolder("Assets", "Animation");

        var clip = CreateHealthBarClip(sprites);
        var controller = GetOrCreateHealthBarController(clip);
        var animator = healthDisplay.gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.speed = 0f;

        var healthUI = healthDisplay.gameObject.AddComponent<HealthUI>();
        var soHealth = new SerializedObject(healthUI);
        soHealth.FindProperty("animator").objectReferenceValue = animator;
        soHealth.ApplyModifiedPropertiesWithoutUndo();

        Selection.activeGameObject = healthBar.gameObject;
        Undo.RegisterCreatedObjectUndo(healthBar.gameObject, "Add HealthBar UI");
    }

    private static AnimationClip CreateHealthBarClip(Sprite[] sprites)
    {
        var clip = new AnimationClip();
        clip.frameRate = FrameCount;
        clip.wrapMode = WrapMode.ClampForever;

        var keyframes = new ObjectReferenceKeyframe[FrameCount];
        for (int i = 0; i < FrameCount; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe { time = i / (float)(FrameCount - 1), value = sprites[i] };
        }
        var binding = new EditorCurveBinding
        {
            type = typeof(Image),
            path = "",
            propertyName = "m_Sprite"
        };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
        AssetDatabase.CreateAsset(clip, ClipPath);
        return clip;
    }

    private static RuntimeAnimatorController GetOrCreateHealthBarController(AnimationClip clip)
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller != null)
        {
            var sm = controller.layers[0].stateMachine;
            for (int i = 0; i < sm.states.Length; i++)
            {
                if (sm.states[i].state.name == "HealthBar")
                {
                    sm.states[i].state.motion = clip;
                    EditorUtility.SetDirty(controller);
                    break;
                }
            }
            return controller;
        }
        controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        var stateMachine = controller.layers[0].stateMachine;
        var newState = stateMachine.AddState("HealthBar", stateMachine.entryPosition + new Vector3(200, 0, 0));
        newState.motion = clip;
        stateMachine.AddEntryTransition(newState);
        return controller;
    }
}
