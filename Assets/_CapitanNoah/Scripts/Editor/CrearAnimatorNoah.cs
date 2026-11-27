using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;


public static class CrearAnimatorNoah
{
    private const string Carpeta = "Assets/_CapitanNoah/Animations/Noah/";
    private const string Ruta = Carpeta + "AC_Noah.controller";

    [MenuItem("Capitan Noah/Crear Animator de Noah")]
    private static void Crear()
    {
        AnimationClip idle = Cargar("Idle_Battle");
        AnimationClip caminar = Cargar("WalkForwardBattle");
        AnimationClip correr = Cargar("RunForwardBattle");
        AnimationClip ataque1 = Cargar("Attack01");
        AnimationClip ataque2 = Cargar("Attack02");
        AnimationClip defender = Cargar("Defend");
        AnimationClip golpe = Cargar("GetHit");
        AnimationClip morir = Cargar("Die");

        if (idle == null || caminar == null || correr == null || ataque1 == null ||
            ataque2 == null || defender == null || golpe == null || morir == null)
        {
            Debug.LogError("CrearAnimatorNoah: falta algún clip en " + Carpeta + " (revisa la consola).");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(Ruta) != null)
        {
            bool reemplazar = EditorUtility.DisplayDialog("AC_Noah ya existe",
                "¿Quieres reemplazar el Animator Controller existente?", "Reemplazar", "Cancelar");
            if (!reemplazar) return;
            AssetDatabase.DeleteAsset(Ruta);
        }

        AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(Ruta);
        ac.AddParameter("Velocidad", AnimatorControllerParameterType.Float);
        ac.AddParameter("Ataque1", AnimatorControllerParameterType.Trigger);
        ac.AddParameter("Ataque2", AnimatorControllerParameterType.Trigger);
        ac.AddParameter("Defendiendo", AnimatorControllerParameterType.Bool);
        ac.AddParameter("Golpe", AnimatorControllerParameterType.Trigger);
        ac.AddParameter("Muerto", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = ac.layers[0].stateMachine;

        // Locomoción: Blend Tree 1D (0 quieto, 1 caminar, 2 correr).
        AnimatorState locomocion = ac.CreateBlendTreeInController("Locomocion", out BlendTree arbol, 0);
        arbol.blendType = BlendTreeType.Simple1D;
        arbol.blendParameter = "Velocidad";
        arbol.useAutomaticThresholds = false;
        arbol.AddChild(idle, 0f);
        arbol.AddChild(caminar, 1f);
        arbol.AddChild(correr, 2f);
        sm.defaultState = locomocion;

        AnimatorState sAtaque1 = CrearEstado(sm, "Ataque1", ataque1, new Vector3(500, 0, 0));
        AnimatorState sAtaque2 = CrearEstado(sm, "Ataque2", ataque2, new Vector3(500, 80, 0));
        AnimatorState sDefender = CrearEstado(sm, "Defender", defender, new Vector3(250, 200, 0));
        AnimatorState sGolpe = CrearEstado(sm, "Golpe", golpe, new Vector3(500, 160, 0));
        AnimatorState sMorir = CrearEstado(sm, "Morir", morir, new Vector3(500, 260, 0));

        // Ataques y golpe: desde cualquier estado (si no está muerto), vuelven solos a Locomoción.
        DesdeCualquiera(sm, sAtaque1, "Ataque1");
        DesdeCualquiera(sm, sAtaque2, "Ataque2");
        DesdeCualquiera(sm, sGolpe, "Golpe");
        VolverAlTerminar(sAtaque1, locomocion);
        VolverAlTerminar(sAtaque2, locomocion);
        VolverAlTerminar(sGolpe, locomocion);

        // Defender: mientras Defendiendo sea true.
        AnimatorStateTransition aDefender = locomocion.AddTransition(sDefender);
        aDefender.hasExitTime = false;
        aDefender.duration = 0.1f;
        aDefender.AddCondition(AnimatorConditionMode.If, 0f, "Defendiendo");

        AnimatorStateTransition salirDefender = sDefender.AddTransition(locomocion);
        salirDefender.hasExitTime = false;
        salirDefender.duration = 0.1f;
        salirDefender.AddCondition(AnimatorConditionMode.IfNot, 0f, "Defendiendo");

        // Morir: desde cualquier estado, sin salida.
        AnimatorStateTransition aMorir = sm.AddAnyStateTransition(sMorir);
        aMorir.hasExitTime = false;
        aMorir.duration = 0.1f;
        aMorir.canTransitionToSelf = false;
        aMorir.AddCondition(AnimatorConditionMode.If, 0f, "Muerto");

        EditorUtility.SetDirty(ac);
        AssetDatabase.SaveAssets();
        Selection.activeObject = ac;
        EditorGUIUtility.PingObject(ac);
        Debug.Log("CrearAnimatorNoah: AC_Noah creado en " + Ruta);
    }

    private static AnimationClip Cargar(string nombre)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Carpeta + nombre + ".anim");
        if (clip == null) Debug.LogError("CrearAnimatorNoah: no se encontró " + Carpeta + nombre + ".anim");
        return clip;
    }

    private static AnimatorState CrearEstado(AnimatorStateMachine sm, string nombre, Motion motion, Vector3 posicion)
    {
        AnimatorState estado = sm.AddState(nombre, posicion);
        estado.motion = motion;
        return estado;
    }

    private static void DesdeCualquiera(AnimatorStateMachine sm, AnimatorState destino, string trigger)
    {
        AnimatorStateTransition t = sm.AddAnyStateTransition(destino);
        t.hasExitTime = false;
        t.duration = 0.1f;
        t.canTransitionToSelf = false;
        t.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        t.AddCondition(AnimatorConditionMode.IfNot, 0f, "Muerto");
    }

    private static void VolverAlTerminar(AnimatorState desde, AnimatorState hacia)
    {
        AnimatorStateTransition t = desde.AddTransition(hacia);
        t.hasExitTime = true;
        t.exitTime = 0.9f;
        t.duration = 0.15f;
    }
}
