using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MysteryIsland
{
    /// <summary>
    /// One-click Mixamo import. Put your Mixamo FBX files in Assets/Mixamo, then run
    /// Mystery Island > 2 - Setup Mixamo Character. It sets the rig to Humanoid, builds an Animator Controller
    /// (Idle / Walk / Run blend tree + Jump) and saves Assets/MysteryIsland/Resources/Character/Player.prefab,
    /// which the game automatically uses instead of the built-in placeholder hero.
    /// </summary>
    public static class MixamoSetup
    {
        const string Folder = "Assets/Art/Mixamo";
        const string OutDir = "Assets/Resources/Character";

        static bool IsClip(string n)
        {
            n = n.ToLower();
            string[] keys = { "idle", "walk", "run", "jump", "sprint", "fall", "land", "stand", "breath", "wave", "dance", "talk" };
            return keys.Any(k => n.Contains(k));
        }

        [MenuItem("Mystery Island/2 - Setup Mixamo Character")]
        public static void Run()
        {
            if (!Directory.Exists(Folder))
            {
                Directory.CreateDirectory(Folder);
                AssetDatabase.Refresh();
                EditorUtility.DisplayDialog("Mixamo", "Created the folder " + Folder + ".\nPut your Mixamo .fbx files there (one character + Idle, Walking, Running, Jump) and run this command again.\nSee README.md for the exact download steps.", "OK");
                return;
            }
            string[] fbx = Directory.GetFiles(Folder, "*.fbx", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).ToArray();
            if (fbx.Length == 0) { EditorUtility.DisplayDialog("Mixamo", "No .fbx files found in " + Folder + ".", "OK"); return; }

            string charPath = fbx.FirstOrDefault(p => !IsClip(Path.GetFileNameWithoutExtension(p)));
            if (charPath == null) charPath = fbx[0];

            // 1) character avatar
            SetHumanoid(charPath, null, false);
            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(charPath).OfType<Avatar>().FirstOrDefault();

            // 2) animation files: copy avatar, loop flags
            foreach (string p in fbx)
            {
                if (p == charPath) continue;
                string n = Path.GetFileNameWithoutExtension(p).ToLower();
                SetHumanoid(p, avatar, !n.Contains("jump") && !n.Contains("land"));
            }

            AnimationClip idle = FindClip(fbx, charPath, "idle", "stand", "breath");
            AnimationClip walk = FindClip(fbx, charPath, "walk");
            AnimationClip run = FindClip(fbx, charPath, "run", "sprint");
            AnimationClip jump = FindClip(fbx, charPath, "jump", "fall");
            if (idle == null) idle = FindAnyClip(charPath);
            if (idle == null) { EditorUtility.DisplayDialog("Mixamo", "No animation clips found. Download Idle / Walking / Running / Jump from Mixamo as FBX.", "OK"); return; }
            if (walk == null) walk = idle;
            if (run == null) run = walk;

            Directory.CreateDirectory(OutDir);
            string ctrlPath = OutDir + "/PlayerAnimator.controller";
            if (File.Exists(ctrlPath)) AssetDatabase.DeleteAsset(ctrlPath);
            AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;

            BlendTree tree;
            AnimatorState loco = ctrl.CreateBlendTreeInController("Locomotion", out tree);
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, 3.2f);
            tree.AddChild(run, 8f);
            sm.defaultState = loco;

            if (jump != null)
            {
                AnimatorState air = sm.AddState("Air");
                air.motion = jump;
                AnimatorStateTransition toAir = sm.AddAnyStateTransition(air);
                toAir.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
                toAir.hasExitTime = false; toAir.duration = 0.1f; toAir.canTransitionToSelf = false;
                AnimatorStateTransition back = air.AddTransition(loco);
                back.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
                back.hasExitTime = false; back.duration = 0.15f;
            }

            // 3) prefab
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(charPath);
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
            Animator an = inst.GetComponent<Animator>();
            if (an == null) an = inst.AddComponent<Animator>();
            an.runtimeAnimatorController = ctrl;
            an.applyRootMotion = false;
            if (avatar != null) an.avatar = avatar;
            FixMaterials(inst);
            string prefabPath = OutDir + "/Player.prefab";
            PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
            Object.DestroyImmediate(inst);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Mixamo", "Done! The game will now use your Mixamo character:\n" + prefabPath +
                "\n\nIdle: " + idle.name + "\nWalk: " + walk.name + "\nRun: " + run.name + "\nJump: " + (jump != null ? jump.name : "(none)"), "Great");
        }

        static void SetHumanoid(string path, Avatar source, bool loop)
        {
            ModelImporter mi = AssetImporter.GetAtPath(path) as ModelImporter;
            if (mi == null) return;
            mi.animationType = ModelImporterAnimationType.Human;
            if (source != null) { mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = source; }
            else mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.SaveAndReimport();
            if (source == null) return;
            mi = AssetImporter.GetAtPath(path) as ModelImporter;
            ModelImporterClipAnimation[] clips = mi.defaultClipAnimations;
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i].loopTime = loop;
                clips[i].lockRootRotation = true;
                clips[i].lockRootHeightY = true;
                clips[i].lockRootPositionXZ = true;
            }
            mi.clipAnimations = clips;
            mi.SaveAndReimport();
        }

        static AnimationClip FindClip(string[] files, string skip, params string[] keys)
        {
            foreach (string f in files)
            {
                string n = Path.GetFileNameWithoutExtension(f).ToLower();
                if (!keys.Any(k => n.Contains(k))) continue;
                AnimationClip c = AssetDatabase.LoadAllAssetsAtPath(f).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
                if (c != null) return c;
            }
            return null;
        }

        static AnimationClip FindAnyClip(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
        }

        static void FixMaterials(GameObject inst)
        {
            string matDir = OutDir + "/Materials";
            Directory.CreateDirectory(matDir);
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null || UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null) sh = Shader.Find("Standard");
            int idx = 0;
            foreach (Renderer r in inst.GetComponentsInChildren<Renderer>())
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material old = mats[i];
                    Material m = new Material(sh);
                    if (old != null)
                    {
                        Texture tex = old.HasProperty("_MainTex") ? old.GetTexture("_MainTex") : old.mainTexture;
                        if (tex != null) m.mainTexture = tex;
                        m.color = old.HasProperty("_Color") ? old.color : Color.white;
                        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", m.color);
                        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.2f);
                    }
                    string p = matDir + "/CharMat" + (idx++) + ".mat";
                    AssetDatabase.CreateAsset(m, p);
                    mats[i] = m;
                }
                r.sharedMaterials = mats;
            }
        }
    }
}
